using UnityEngine.Scripting;

[Preserve]
public class NetPackageRequestToSpawnEntity : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityCreationData ecd;

	public override NetPackageDirection PackageDirection => NetPackageDirection.ToServer;

	public NetPackageRequestToSpawnEntity Setup(EntityCreationData _es)
	{
		ecd = _es;
		return this;
	}

	public override void read(PooledBinaryReader _reader)
	{
		ecd = new EntityCreationData();
		ecd.read(_reader, StreamModeRead.FromClient);
	}

	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		ecd.write(_writer, StreamModeWrite.ToServer);
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		_world?.GetGameManager().RequestToSpawnEntityServer(ecd);
	}
}
