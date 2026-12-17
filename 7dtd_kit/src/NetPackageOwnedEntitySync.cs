using UnityEngine.Scripting;

[Preserve]
public class NetPackageOwnedEntitySync : NetPackage
{
	public enum SyncType : byte
	{
		Remove,
		Add
	}

	public int ownerId;

	public int entityId;

	public int entityClassId;

	public SyncType syncType;

	public override NetPackageDirection PackageDirection => NetPackageDirection.ToClient;

	public NetPackageOwnedEntitySync Setup(int _ownerId, int _entityId, int _entityClassId, SyncType _syncType)
	{
		ownerId = _ownerId;
		entityId = _entityId;
		entityClassId = _entityClassId;
		syncType = _syncType;
		return this;
	}

	public override void read(PooledBinaryReader _reader)
	{
		ownerId = _reader.ReadInt32();
		entityId = _reader.ReadInt32();
		entityClassId = _reader.ReadInt32();
		syncType = (SyncType)_reader.ReadByte();
	}

	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(ownerId);
		_writer.Write(entityId);
		_writer.Write(entityClassId);
		_writer.Write((byte)syncType);
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive entityAlive = GameManager.Instance.World.GetEntity(ownerId) as EntityAlive;
		if ((bool)entityAlive)
		{
			switch (syncType)
			{
			case SyncType.Add:
				entityAlive.AddOwnedEntity(new OwnedEntityData(entityId, entityClassId));
				break;
			case SyncType.Remove:
				entityAlive.RemoveOwnedEntity(entityId);
				break;
			}
		}
	}
}
