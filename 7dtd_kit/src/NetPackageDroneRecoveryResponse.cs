using UnityEngine.Scripting;

[Preserve]
public class NetPackageDroneRecoveryResponse : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public int playerId;

	[PublicizedFrom(EAccessModifier.Private)]
	public int droneId;

	public override NetPackageDirection PackageDirection => NetPackageDirection.ToClient;

	public NetPackageDroneRecoveryResponse Setup(int _playerId, int _droneId)
	{
		playerId = _playerId;
		droneId = _droneId;
		return this;
	}

	public override void read(PooledBinaryReader _reader)
	{
		playerId = _reader.ReadInt32();
		droneId = _reader.ReadInt32();
	}

	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(playerId);
		_writer.Write(droneId);
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null || droneId == -1)
		{
			return;
		}
		EntityPlayer entityPlayer = _world.GetEntity(playerId) as EntityPlayer;
		if ((bool)entityPlayer)
		{
			EntityDrone entityDrone = _world.GetEntity(droneId) as EntityDrone;
			if ((bool)entityDrone)
			{
				entityPlayer.AddOwnedEntity(entityDrone);
			}
		}
	}
}
