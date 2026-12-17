using UnityEngine.Scripting;

[Preserve]
public class NetPackageDroneRecoveryRequest : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public int playerId;

	[PublicizedFrom(EAccessModifier.Private)]
	public string actionId;

	public override NetPackageDirection PackageDirection => NetPackageDirection.ToServer;

	public NetPackageDroneRecoveryRequest Setup(int _playerId, string _actionId)
	{
		playerId = _playerId;
		actionId = _actionId;
		return this;
	}

	public override void read(PooledBinaryReader _reader)
	{
		playerId = _reader.ReadInt32();
		actionId = _reader.ReadString();
	}

	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(playerId);
		_writer.Write(actionId);
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world != null)
		{
			EntityPlayer entityPlayer = GameManager.Instance.World.GetEntity(playerId) as EntityPlayer;
			EntityDrone entityDrone = null;
			if ((bool)entityPlayer)
			{
				entityDrone = DroneManager.Instance.RecoverDroneForPlayer(entityPlayer);
			}
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageDroneRecoveryResponse>().Setup(playerId, entityDrone ? entityDrone.entityId : (-1)));
		}
	}
}
