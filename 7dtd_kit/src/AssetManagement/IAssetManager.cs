using UnityEngine;

namespace AssetManagement;

public interface IAssetManager
{
	int ActiveAssetCount { get; }

	AssetHandle<T> AcquireAsset<T>(string uri, bool ignoreDlcEntitlements = false) where T : Object;

	AssetHandle<T> AcquireAssetAsync<T>(string uri, bool ignoreDlcEntitlements = false) where T : Object;

	void Cleanup();
}
