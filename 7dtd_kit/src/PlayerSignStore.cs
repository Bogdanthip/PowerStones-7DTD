using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;

public static class PlayerSignStore
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const uint kMagic = 1313297232u;

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cLogTag = "[PlayerSignStore]";

	public const int CurrentVersion = 3;

	public const int MinReadableVersion = 3;

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cStoreExt = ".signs";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cBackupExt = ".bak";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cLoadFailedExt = ".loadFailed";

	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetStoreDir()
	{
		return GameIO.GetPlayerDataDir();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetStorePath(string libraryId)
	{
		return GetStoreDir() + "/" + libraryId + ".signs";
	}

	public static void BuildImage(IList<byte[]> signBlobs, PooledExpandableMemoryStream image)
	{
		SignStoreIO.BeginImage(image);
		Span<byte> span = stackalloc byte[4];
		for (int i = 0; i < signBlobs.Count; i++)
		{
			byte[] array = signBlobs[i];
			BinaryPrimitives.WriteInt32LittleEndian(span, array.Length);
			image.Write(span);
			image.Write(array, 0, array.Length);
		}
		SignStoreIO.FinalizeImage(image, 1313297232u, 3, signBlobs.Count, 0);
	}

	public static void Write(string libraryId, PooledExpandableMemoryStream image)
	{
		string storeDir = GetStoreDir();
		if (!SdDirectory.Exists(storeDir))
		{
			SdDirectory.CreateDirectory(storeDir);
		}
		SignStoreIO.WriteWithBackup(GetStorePath(libraryId), image);
	}

	public static bool TryLoad(string libraryId, List<byte[]> signBlobs, out int version)
	{
		string storePath = GetStorePath(libraryId);
		if (TryReadFile(storePath, out var signBlobs2, out version))
		{
			signBlobs.AddRange(signBlobs2);
			return true;
		}
		string text = storePath + ".bak";
		if (SdFile.Exists(text))
		{
			Log.Warning("[PlayerSignStore] Could not use '" + storePath + "'; falling back to backup '" + text + "'.");
			if (TryReadFile(text, out signBlobs2, out version))
			{
				signBlobs.AddRange(signBlobs2);
				return true;
			}
		}
		version = 0;
		return false;
	}

	public static void PreserveUnreadable(string libraryId)
	{
		string storePath = GetStorePath(libraryId);
		PreserveFile(storePath);
		PreserveFile(storePath + ".bak");
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void PreserveFile(string path)
	{
		string text = path + ".loadFailed";
		try
		{
			if (SdFile.Exists(path) && !SdFile.Exists(text))
			{
				SdFile.Copy(path, text, overwrite: false);
				Log.Warning("[PlayerSignStore] Preserved unreadable store as '" + text + "'.");
			}
		}
		catch (Exception arg)
		{
			Log.Error($"[PlayerSignStore] Failed to preserve '{path}' as '{text}': {arg}");
		}
	}

	public static void GetStoredLibraryIds(HashSet<string> results)
	{
		string dir = GetStoreDir();
		if (SdDirectory.Exists(dir))
		{
			AddMatching(".signs");
			AddMatching(".signs.bak");
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		void AddMatching(string suffix)
		{
			string[] files = SdDirectory.GetFiles(dir, "*" + suffix);
			for (int i = 0; i < files.Length; i++)
			{
				string fileName = Path.GetFileName(files[i]);
				if (fileName.Length > suffix.Length && fileName.EndsWith(suffix, StringComparison.Ordinal))
				{
					results.Add(fileName.Substring(0, fileName.Length - suffix.Length));
				}
			}
		}
	}

	public static void DeleteAll(string libraryId)
	{
		string storePath = GetStorePath(libraryId);
		DeleteIfPresent(storePath);
		DeleteIfPresent(storePath + ".bak");
		[PublicizedFrom(EAccessModifier.Internal)]
		static void DeleteIfPresent(string filePath)
		{
			if (SdFile.Exists(filePath))
			{
				SdFile.Delete(filePath);
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool TryReadFile(string path, out List<byte[]> signBlobs, out int version)
	{
		signBlobs = null;
		version = 0;
		if (!SignStoreIO.TryReadAllBytes("[PlayerSignStore]", path, out var image))
		{
			return false;
		}
		if (!TryParseImage(path, image, out signBlobs, out version))
		{
			PreserveFile(path);
			return false;
		}
		return true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool TryParseImage(string path, byte[] image, out List<byte[]> signBlobs, out int version)
	{
		signBlobs = null;
		if (!SignStoreIO.TryValidateHeader("[PlayerSignStore]", path, image, 1313297232u, 3, 3, out version, out var recordCount, out var _))
		{
			return false;
		}
		List<byte[]> list = new List<byte[]>(recordCount);
		int num = 32;
		for (int i = 0; i < recordCount; i++)
		{
			if (num + 4 > image.Length)
			{
				Log.Warning(string.Format("{0} Ignoring '{1}': Ran out of payload reading length of sign {2} of {3}.", "[PlayerSignStore]", path, i, recordCount));
				return false;
			}
			int num2 = BinaryPrimitives.ReadInt32LittleEndian(new ReadOnlySpan<byte>(image, num, 4));
			num += 4;
			if (num2 < 0 || num + num2 > image.Length)
			{
				Log.Warning(string.Format("{0} Ignoring '{1}': sign {2} of {3} declares {4} bytes with {5} remaining.", "[PlayerSignStore]", path, i, recordCount, num2, image.Length - num));
				return false;
			}
			byte[] array = new byte[num2];
			Buffer.BlockCopy(image, num, array, 0, num2);
			num += num2;
			list.Add(array);
		}
		if (num != image.Length)
		{
			Log.Warning(string.Format("{0} Ignoring '{1}': {2} trailing byte(s) after {3} sign(s).", "[PlayerSignStore]", path, image.Length - num, recordCount));
			return false;
		}
		signBlobs = list;
		return true;
	}
}
