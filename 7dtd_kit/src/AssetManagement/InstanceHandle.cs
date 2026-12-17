using UnityEngine;

namespace AssetManagement;

public struct InstanceHandle<T> where T : Object
{
	public readonly string Uri;

	public readonly T Instance;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly AssetManager manager;

	public InstanceHandle(T instance)
	{
		Uri = null;
		Instance = instance;
		manager = null;
	}

	public InstanceHandle(AssetManager manager, string uri, T instance)
	{
		Uri = uri;
		Instance = instance;
		this.manager = manager;
	}

	public InstanceHandle<T> Clone()
	{
		T instance = Object.Instantiate(Instance);
		if (manager == null)
		{
			return new InstanceHandle<T>(instance);
		}
		return manager.TrackInstance(Uri, instance);
	}

	public void Destroy()
	{
		if ((bool)Instance)
		{
			Object.Destroy(Instance);
		}
		manager?.Release(Uri);
	}

	public void Release()
	{
		manager?.Release(Uri);
	}
}
