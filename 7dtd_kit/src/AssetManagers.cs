using AssetManagement;

public static class AssetManagers
{
	public static IAssetManager Items;

	public static void Initialize(AssetLoaderManager managerOfManagers)
	{
		AssetManagerLifetimed assetManagerLifetimed = new AssetManagerLifetimed(0, 5.0);
		managerOfManagers.Add(assetManagerLifetimed);
		Items = assetManagerLifetimed;
	}
}
