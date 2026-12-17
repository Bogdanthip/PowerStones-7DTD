using System;
using System.Collections.Generic;
using System.IO;

public class DeletedSignStore
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const uint kMagic = 1313297220u;

	[PublicizedFrom(EAccessModifier.Private)]
	public const byte kFlagOverflowed = 1;

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cLogTag = "[DeletedSignStore]";

	public const int CurrentVersion = 1;

	public const int MinReadableVersion = 1;

	public const int cMaxDeletedSigns = 10000;

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cFileName = "deletedSigns.dat";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cBackupExt = ".bak";

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly HashSet<GlobalSignId> deletedSignIds = new HashSet<GlobalSignId>();

	[PublicizedFrom(EAccessModifier.Private)]
	public bool overflowed;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool dirty;

	[PublicizedFrom(EAccessModifier.Private)]
	public ThreadManager.TaskInfo writeTask;

	public bool Overflowed => overflowed;

	public int Count => deletedSignIds.Count;

	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetStorePath()
	{
		return GameIO.GetSaveGameDir() + "/deletedSigns.dat";
	}

	public bool IsDeleted(GlobalSignId signId)
	{
		if (overflowed)
		{
			return SignDataManager.IsPlayerLibraryId(signId.libraryId);
		}
		return deletedSignIds.Contains(signId);
	}

	public void Add(GlobalSignId signId)
	{
		if (!overflowed && deletedSignIds.Add(signId))
		{
			dirty = true;
			if (deletedSignIds.Count >= 10000)
			{
				overflowed = true;
				deletedSignIds.Clear();
				Log.Warning($"[DeletedSignStore] Reached the cap of {10000} deleted sign records. From now on any missing player-made " + "signs will be treated as deliberately deleted and silently replaced with the default sign instead of logging an error.");
			}
		}
	}

	public void Remove(GlobalSignId signId)
	{
		if (deletedSignIds.Remove(signId))
		{
			dirty = true;
		}
	}

	public void PruneExistingSigns(SignDataManager manager)
	{
		List<GlobalSignId> list = null;
		foreach (GlobalSignId deletedSignId in deletedSignIds)
		{
			if (manager.TryGetSignData(deletedSignId, out var _))
			{
				if (list == null)
				{
					list = new List<GlobalSignId>();
				}
				list.Add(deletedSignId);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (GlobalSignId item in list)
		{
			deletedSignIds.Remove(item);
			dirty = true;
			Log.Warning($"[DeletedSignStore] Dropped a stale deletion record for sign '{item}'; the sign exists.");
		}
	}

	public void Load()
	{
		deletedSignIds.Clear();
		overflowed = false;
		dirty = false;
		string storePath = GetStorePath();
		if (TryReadFile(storePath))
		{
			return;
		}
		string text = storePath + ".bak";
		if (SdFile.Exists(text))
		{
			Log.Warning("[DeletedSignStore] Could not use '" + storePath + "'; falling back to backup '" + text + "'.");
			if (TryReadFile(text))
			{
				dirty = true;
			}
		}
	}

	public void Update()
	{
		CheckCompletedWrite();
		if (dirty && writeTask == null)
		{
			BeginWrite(waitForCompletion: false);
		}
	}

	public void Flush()
	{
		if (writeTask != null)
		{
			writeTask.WaitForEnd();
			ThreadManager.ReleaseTaskInfo(writeTask);
			writeTask = null;
		}
		if (dirty)
		{
			BeginWrite(waitForCompletion: true);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void CheckCompletedWrite()
	{
		if (writeTask != null && (writeTask.evStopped == null || writeTask.evStopped.WaitOne(0)))
		{
			ThreadManager.ReleaseTaskInfo(writeTask);
			writeTask = null;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BeginWrite(bool waitForCompletion)
	{
		dirty = false;
		PooledExpandableMemoryStream pooledExpandableMemoryStream = MemoryPools.poolMemoryStream.AllocSync(_bReset: true);
		try
		{
			BuildImage(pooledExpandableMemoryStream);
		}
		catch (Exception arg)
		{
			Log.Error($"[DeletedSignStore] Failed to build store image: {arg}");
			MemoryPools.poolMemoryStream.FreeSync(pooledExpandableMemoryStream);
			return;
		}
		if (waitForCompletion)
		{
			WriteImage(pooledExpandableMemoryStream);
			return;
		}
		writeTask = ThreadManager.AddSingleTask([PublicizedFrom(EAccessModifier.Internal)] (ThreadManager.TaskInfo _taskInfo) =>
		{
			WriteImage((PooledExpandableMemoryStream)_taskInfo.parameter);
		}, pooledExpandableMemoryStream);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BuildImage(PooledExpandableMemoryStream image)
	{
		SignStoreIO.BeginImage(image);
		using (PooledBinaryWriter pooledBinaryWriter = MemoryPools.poolBinaryWriter.AllocSync(_bReset: false))
		{
			pooledBinaryWriter.SetBaseStream(image);
			foreach (GlobalSignId deletedSignId in deletedSignIds)
			{
				deletedSignId.ToStream(pooledBinaryWriter);
			}
		}
		SignStoreIO.FinalizeImage(image, 1313297220u, 1, deletedSignIds.Count, (byte)(overflowed ? 1 : 0));
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void WriteImage(PooledExpandableMemoryStream image)
	{
		try
		{
			SignStoreIO.WriteWithBackup(GetStorePath(), image);
		}
		catch (Exception arg)
		{
			Log.Error($"[DeletedSignStore] Failed to write store: {arg}");
		}
		finally
		{
			MemoryPools.poolMemoryStream.FreeSync(image);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryReadFile(string path)
	{
		if (!SignStoreIO.TryReadAllBytes("[DeletedSignStore]", path, out var image))
		{
			return false;
		}
		if (!TryParseImage(path, image))
		{
			deletedSignIds.Clear();
			overflowed = false;
			return false;
		}
		return true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryParseImage(string path, byte[] image)
	{
		if (!SignStoreIO.TryValidateHeader("[DeletedSignStore]", path, image, 1313297220u, 1, 1, out var _, out var recordCount, out var flags))
		{
			return false;
		}
		try
		{
			using PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(_bReset: false);
			using MemoryStream memoryStream = new MemoryStream(image);
			memoryStream.Position = 32L;
			pooledBinaryReader.SetBaseStream(memoryStream);
			for (int i = 0; i < recordCount; i++)
			{
				deletedSignIds.Add(GlobalSignId.FromStream(pooledBinaryReader));
			}
			if (memoryStream.Position != image.Length)
			{
				Log.Warning(string.Format("{0} Ignoring '{1}': {2} trailing byte(s) after {3} record(s).", "[DeletedSignStore]", path, image.Length - memoryStream.Position, recordCount));
				return false;
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[DeletedSignStore] Ignoring '" + path + "': " + ex.Message);
			return false;
		}
		overflowed = (flags & 1) != 0;
		if (overflowed && deletedSignIds.Count > 0)
		{
			Log.Warning("[DeletedSignStore] Unexpected case whilst parsing '" + path + "': overflowed flag has been set but the store still contains entries. Clearing entries now.");
			deletedSignIds.Clear();
		}
		return true;
	}
}
