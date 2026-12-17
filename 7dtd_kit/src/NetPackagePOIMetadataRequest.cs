using UnityEngine.Scripting;

[Preserve]
public class NetPackagePOIMetadataRequest : NetPackage
{
	public override NetPackageDirection PackageDirection => NetPackageDirection.ToServer;

	public NetPackagePOIMetadataRequest Setup()
	{
		return this;
	}

	public override void read(PooledBinaryReader _br)
	{
	}

	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		GameManager.Instance.GetDynamicPrefabDecorator().SendPOIMetadataToClient(Sender);
	}
}
