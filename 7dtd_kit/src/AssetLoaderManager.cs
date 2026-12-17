using System.Collections.Generic;
using AssetManagement;

public class AssetLoaderManager
{
	[PublicizedFrom(EAccessModifier.Private)]
	public List<AssetManager> managersToCleanup = new List<AssetManager>();

	[PublicizedFrom(EAccessModifier.Private)]
	public List<AssetManagerLifetimed> managersToUpdate = new List<AssetManagerLifetimed>();

	public void Add(AssetManagerLifetimed manager)
	{
		managersToUpdate.Add(manager);
		managersToCleanup.Add(manager);
	}

	public void Add(AssetManager manager)
	{
		managersToCleanup.Add(manager);
	}

	public void Update()
	{
		foreach (AssetManagerLifetimed item in managersToUpdate)
		{
			item.Update();
		}
	}

	public void Cleanup()
	{
		foreach (AssetManager item in managersToCleanup)
		{
			item.Cleanup();
		}
		managersToCleanup.Clear();
		managersToUpdate.Clear();
	}
}
