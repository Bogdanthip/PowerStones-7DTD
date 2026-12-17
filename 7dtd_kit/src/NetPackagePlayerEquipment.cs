using System.IO;
using UnityEngine.Scripting;

[Preserve]
public class NetPackagePlayerEquipment : NetPackageEntityTargeted
{
	public MemoryStream equipmentData;

	public NetPackagePlayerEquipment Setup(EntityAlive _entity)
	{
		Setup(_entity.entityId);
		equipmentData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
		{
			_entity.equipment.Write(pbw, (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer) ? StreamModeWrite.ToServer : StreamModeWrite.ToClient);
		});
		return this;
	}

	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		equipmentData = StreamUtils.ReadBlob(_reader);
	}

	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		StreamUtils.WriteBlob(_writer, equipmentData);
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive ea = _world.GetEntity(entityId) as EntityAlive;
		if (!ea)
		{
			Log.Out("Discarding " + GetType().Name + " for entity Id=" + entityId);
		}
		else if (ValidEntityIdForSender(entityId, _allowAttachedToEntity: true))
		{
			StreamUtils.FromBlob(equipmentData, [PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryReader pbr) =>
			{
				ea.equipment.ReadInto(pbr, (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer) ? StreamModeRead.FromServer : StreamModeRead.FromClient);
			});
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackagePlayerEquipment>().Setup(ea), _onlyClientsAttachedToAnEntity: false, -1, Sender.entityId);
			}
		}
	}
}
