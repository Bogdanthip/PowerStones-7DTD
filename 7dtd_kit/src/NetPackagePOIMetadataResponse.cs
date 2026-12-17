using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class NetPackagePOIMetadataResponse : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public List<PrefabInstance.POIMetadata> metadatas;

	public override NetPackageDirection PackageDirection => NetPackageDirection.ToClient;

	public override bool Compress => true;

	public NetPackagePOIMetadataResponse Setup(List<PrefabInstance> _pois)
	{
		metadatas = new List<PrefabInstance.POIMetadata>(_pois.Count);
		for (int i = 0; i < _pois.Count; i++)
		{
			PrefabInstance prefabInstance = _pois[i];
			if (prefabInstance != null && prefabInstance.prefab != null)
			{
				PrefabInstance.POIMetadata pOIMetadata = prefabInstance.GetPOIMetadata();
				metadatas.Add(pOIMetadata);
			}
		}
		return this;
	}

	public override void read(PooledBinaryReader _br)
	{
		int num = _br.ReadInt32();
		metadatas = new List<PrefabInstance.POIMetadata>(num);
		for (int i = 0; i < num; i++)
		{
			metadatas.Add(new PrefabInstance.POIMetadata(_br));
		}
	}

	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		int count = metadatas.Count;
		_bw.Write(count);
		for (int i = 0; i < count; i++)
		{
			metadatas[i].Write(_bw);
		}
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		GameManager.Instance.GetDynamicPrefabDecorator().ProcessPOIMetadataReceived(metadatas);
	}
}
