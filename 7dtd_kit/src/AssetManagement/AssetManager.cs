using UnityEngine;

namespace AssetManagement;

public abstract class AssetManager : IAssetManager
{
	public abstract int ActiveAssetCount { get; }

	public AssetHandle<T> AcquireAsset<T>(string uri, bool ignoreDlcEntitlements = false) where T : Object
	{
		LoadManager.AssetRequestTask<T> assetRequestTask = LoadManager.LoadAsset<T>(uri, null, null, _deferLoading: false, _loadSync: true, ignoreDlcEntitlements);
		if (assetRequestTask.Asset == null)
		{
			return new AssetHandle<T>(this, uri, null);
		}
		return TrackAsset(uri, assetRequestTask);
	}

	public AssetHandle<T> AcquireAssetAsync<T>(string uri, bool ignoreDlcEntitlements = false) where T : Object
	{
		LoadManager.AssetRequestTask<T> assetRequestTask = LoadManager.LoadAsset<T>(uri, null, null, _deferLoading: false, _loadSync: false, ignoreDlcEntitlements);
		if (assetRequestTask.IsDone && assetRequestTask.Asset == null)
		{
			return new AssetHandle<T>(this, uri, null);
		}
		return TrackAsset(uri, assetRequestTask);
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public abstract AssetHandle<T> TrackAsset<T>(string uri, LoadManager.AssetRequestTask<T> loadTask) where T : Object;

	[PublicizedFrom(EAccessModifier.Internal)]
	public abstract InstanceHandle<T> TrackInstance<T>(string uri, T instance) where T : Object;

	[PublicizedFrom(EAccessModifier.Internal)]
	public abstract void Release(string uri);

	public abstract void Cleanup();

	[PublicizedFrom(EAccessModifier.Protected)]
	public AssetManager()
	{
	}
}
