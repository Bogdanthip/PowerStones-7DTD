using System;
using System.Collections.Generic;
using UnityEngine;

namespace AssetManagement;

public class AssetManagerLifetimed : AssetManager
{
	[PublicizedFrom(EAccessModifier.Private)]
	public struct Entry(string uri, LoadManager.IAssetHandle handle)
	{
		public readonly string Uri = uri;

		public readonly LoadManager.IAssetHandle Handle = handle;

		public int UsageCount = 1;

		public double DereferencedTime = 0.0;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int softMax;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int hardMax;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly double timeout;

	[PublicizedFrom(EAccessModifier.Private)]
	public LinkedList<Entry> assets = new LinkedList<Entry>();

	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, LinkedListNode<Entry>> uriToEntryMap = new Dictionary<string, LinkedListNode<Entry>>();

	public override int ActiveAssetCount => assets.Count;

	public AssetManagerLifetimed(int softMax, double timeout, int hardMax = int.MaxValue)
	{
		if (softMax < 0 || timeout < 0.0 || hardMax < 0)
		{
			throw new ArgumentException(string.Format("Arguments for {0} must be non-negative. {1}: {2}, {3}: {4} {5}: {6}", "AssetManagerLifetimed", "softMax", softMax, "timeout", timeout, "hardMax", hardMax));
		}
		if (softMax > hardMax)
		{
			throw new ArgumentException(string.Format("Invalid asset count limits for {0} {1} must be less than or equal to {2}. {3}: {4}, {5}: {6}", "AssetManagerLifetimed", "softMax", "hardMax", "softMax", softMax, "hardMax", hardMax));
		}
		this.softMax = softMax;
		this.timeout = timeout;
		this.hardMax = hardMax;
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public override AssetHandle<T> TrackAsset<T>(string uri, LoadManager.AssetRequestTask<T> loadTask)
	{
		if (!uriToEntryMap.TryGetValue(uri, out var value))
		{
			Entry value2 = new Entry(uri, loadTask.GetHandle());
			value = assets.AddLast(value2);
			uriToEntryMap.Add(uri, value);
		}
		else
		{
			Entry value3 = value.Value;
			value3.UsageCount++;
			value.Value = value3;
		}
		return new AssetHandle<T>(this, uri, loadTask);
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public override InstanceHandle<T> TrackInstance<T>(string uri, T instance)
	{
		if (!uriToEntryMap.TryGetValue(uri, out var value))
		{
			throw new Exception("Expected uri to be referenced when tracking an instance");
		}
		Entry value2 = value.Value;
		value2.UsageCount++;
		value.Value = value2;
		return new InstanceHandle<T>(this, uri, instance);
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public override void Release(string uri)
	{
		if (uriToEntryMap.TryGetValue(uri, out var value))
		{
			Entry value2 = value.Value;
			value2.UsageCount--;
			if (value2.UsageCount == 0)
			{
				value2.DereferencedTime = Time.timeSinceLevelLoadAsDouble;
				assets.Remove(value);
				assets.AddFirst(value);
			}
			value.Value = value2;
		}
	}

	public void Update()
	{
		if (assets.Count < softMax)
		{
			return;
		}
		while (assets.Count > hardMax)
		{
			Entry value = assets.First.Value;
			if (value.UsageCount != 0)
			{
				break;
			}
			uriToEntryMap.Remove(value.Uri);
			value.Handle.Release();
			assets.RemoveFirst();
		}
		while (assets.Count > softMax)
		{
			Entry value2 = assets.First.Value;
			if (value2.UsageCount == 0 && !(Time.timeSinceLevelLoadAsDouble - value2.DereferencedTime < timeout))
			{
				uriToEntryMap.Remove(value2.Uri);
				value2.Handle.Release();
				assets.RemoveFirst();
				continue;
			}
			break;
		}
	}

	public override void Cleanup()
	{
		foreach (Entry asset in assets)
		{
			asset.Handle.Release();
		}
		assets.Clear();
		uriToEntryMap.Clear();
	}
}
