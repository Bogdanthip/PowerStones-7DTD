using System;
using System.Buffers.Binary;
using System.IO;
using Force.Crc32;

public static class SignStoreIO
{
	public const int cHeaderSize = 32;

	public const string cBackupExt = ".bak";

	public static void BeginImage(PooledExpandableMemoryStream image)
	{
		image.SetLength(0L);
		image.Position = 0L;
		Span<byte> span = stackalloc byte[32];
		span.Clear();
		image.Write(span);
	}

	public static void FinalizeImage(PooledExpandableMemoryStream image, uint magic, int version, int recordCount, byte flags = 0)
	{
		long num = image.Length - 32;
		if (num > int.MaxValue)
		{
			throw new InvalidDataException($"Store payload of {num} bytes exceeds the container's int32 limit.");
		}
		int num2 = (int)num;
		uint value = ((num2 > 0) ? Crc32Algorithm.Append(0u, image.GetBuffer(), 32, num2) : 0u);
		Span<byte> span = stackalloc byte[32];
		span.Clear();
		BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(0, 4), magic);
		BinaryPrimitives.WriteInt32LittleEndian(span.Slice(4, 4), version);
		BinaryPrimitives.WriteInt32LittleEndian(span.Slice(8, 4), recordCount);
		BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(12, 4), value);
		BinaryPrimitives.WriteInt32LittleEndian(span.Slice(16, 4), num2);
		span[20] = flags;
		image.Position = 0L;
		image.Write(span);
		image.Position = 0L;
	}

	public static void WriteWithBackup(string path, PooledExpandableMemoryStream image)
	{
		image.Position = 0L;
		StreamUtils.WriteStreamToFile(image, path);
		if (SdFile.Exists(path) && GameIO.FileSize(path) > 0)
		{
			SdFile.Copy(path, path + ".bak", overwrite: true);
		}
	}

	public static bool TryReadAllBytes(string logTag, string path, out byte[] image)
	{
		image = null;
		if (!SdFile.Exists(path))
		{
			return false;
		}
		try
		{
			using Stream stream = SdFile.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			long length = stream.Length;
			if (length < 32)
			{
				Log.Warning($"{logTag} Ignoring '{path}': file length {length} is less than required header size {32}.");
				return false;
			}
			byte[] array = new byte[length];
			int i;
			int num;
			for (i = 0; i < array.Length; i += num)
			{
				num = stream.Read(array, i, array.Length - i);
				if (num <= 0)
				{
					break;
				}
			}
			if (i != array.Length)
			{
				Log.Warning($"{logTag} Ignoring '{path}': read {i} of {array.Length} bytes.");
				return false;
			}
			image = array;
			return true;
		}
		catch (Exception ex)
		{
			Log.Warning(logTag + " Ignoring '" + path + "': " + ex.Message);
			return false;
		}
	}

	public static bool TryValidateHeader(string logTag, string path, byte[] image, uint magic, int minReadableVersion, int currentVersion, out int version, out int recordCount, out byte flags)
	{
		version = 0;
		recordCount = 0;
		flags = 0;
		ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>(image, 0, 32);
		if (BinaryPrimitives.ReadUInt32LittleEndian(readOnlySpan.Slice(0, 4)) != magic)
		{
			Log.Warning(logTag + " Ignoring '" + path + "': invalid magic bytes.");
			return false;
		}
		version = BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(4, 4));
		if (version < minReadableVersion || version > currentVersion)
		{
			Log.Warning($"{logTag} Ignoring '{path}': container version {version} is not readable by this build " + $"(writes {currentVersion}, reads {minReadableVersion} and above).");
			return false;
		}
		recordCount = BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(8, 4));
		uint num = BinaryPrimitives.ReadUInt32LittleEndian(readOnlySpan.Slice(12, 4));
		int num2 = BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(16, 4));
		flags = readOnlySpan[20];
		if (recordCount < 0 || num2 < 0 || 32L + (long)num2 != image.Length)
		{
			Log.Warning($"{logTag} Ignoring '{path}': Size mismatch. Header records {num2} payload bytes for " + $"{recordCount} record(s), file holds {image.Length - 32}.");
			return false;
		}
		if (((num2 > 0) ? Crc32Algorithm.Append(0u, image, 32, num2) : 0) != num)
		{
			Log.Warning(logTag + " Ignoring '" + path + "': Checksum mismatch, likely an interrupted write.");
			return false;
		}
		return true;
	}
}
