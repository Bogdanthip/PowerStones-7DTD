using System;
using UnityEngine;

namespace AssetManagement;

public class AssetHandle<T> where T : UnityEngine.Object
{
	public readonly string Uri;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly AssetManager manager;

	[PublicizedFrom(EAccessModifier.Private)]
	public LoadManager.AssetRequestTask<T> loadHandle;

	public T Asset
	{
		get
		{
			LoadManager.AssetRequestTask<T> assetRequestTask = loadHandle;
			if (assetRequestTask == null)
			{
				return null;
			}
			return assetRequestTask.Asset;
		}
	}

	public bool IsValid()
	{
		return loadHandle != null;
	}

	public bool IsComplete()
	{
		return loadHandle?.IsDone ?? true;
	}

	public AssetHandle(AssetManager manager, string uri, LoadManager.AssetRequestTask<T> loadHandle)
	{
		this.manager = manager;
		Uri = uri;
		this.loadHandle = loadHandle;
	}

	public void WaitForComplete()
	{
		if (IsValid())
		{
			loadHandle.WaitForComplete();
		}
	}

	public InstanceHandle<T> CreateInstance()
	{
		if (!IsValid())
		{
			throw new Exception("Cannot create instance for " + Uri + ", load operation is not valid");
		}
		if (!loadHandle.IsDone)
		{
			throw new Exception("Cannot create instance for " + Uri + ", load operation still in progress");
		}
		return manager.TrackInstance(Uri, UnityEngine.Object.Instantiate(Asset));
	}

	public void Release()
	{
		if (loadHandle == null)
		{
			Log.Error("Trying to release an invalid AssetHandle for " + Uri);
			return;
		}
		manager.Release(Uri);
		loadHandle.Release();
		loadHandle = null;
	}
}
