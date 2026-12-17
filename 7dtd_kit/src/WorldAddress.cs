using System;

public readonly struct WorldAddress(WorldAddress.WorldObjectType _type, Vector3i _pos, string _featureName, int _entityId)
{
	public enum WorldObjectType : byte
	{
		None,
		TileEntity,
		TEFeature,
		Entity
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly WorldObjectType type = _type;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Vector3i pos = _pos;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string featureName = _featureName;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int entityId = _entityId;

	public static WorldAddress Create(IHasWorldAddress _target)
	{
		return _target?.GetAddress() ?? default(WorldAddress);
	}

	public static WorldAddress CreateForTileEntity(Vector3i _pos)
	{
		return new WorldAddress(WorldObjectType.TileEntity, _pos, null, -1);
	}

	public static WorldAddress CreateForTEFeature(Vector3i _pos, string _featureName)
	{
		return new WorldAddress(WorldObjectType.TEFeature, _pos, _featureName ?? string.Empty, -1);
	}

	public static WorldAddress CreateForEntity(int _entityId)
	{
		return new WorldAddress(WorldObjectType.Entity, Vector3i.zero, null, _entityId);
	}

	public T Resolve<T>() where T : class, IHasWorldAddress
	{
		object obj = null;
		switch (type)
		{
		case WorldObjectType.TEFeature:
			if (!(GameManager.Instance.World.GetTileEntity(pos) is TileEntityComposite tileEntityComposite))
			{
				Log.Warning(string.Format("[{0}] {1} not found (pos={2}, name='{3}').", "WorldAddress", "TileEntityComposite", pos, featureName));
				return null;
			}
			obj = tileEntityComposite.GetFeature(featureName.AsMemory());
			if (obj == null)
			{
				Log.Warning(string.Format("[{0}] Feature '{1}' not found on parent (pos={2}).", "WorldAddress", featureName, pos));
			}
			break;
		case WorldObjectType.TileEntity:
			obj = GameManager.Instance.World.GetTileEntity(pos);
			if (obj == null)
			{
				Log.Warning(string.Format("[{0}] {1} not found (pos={2}).", "WorldAddress", "TileEntity", pos));
			}
			break;
		case WorldObjectType.Entity:
			obj = ((entityId != -1) ? GameManager.Instance.World.GetEntity(entityId) : null);
			if (obj == null)
			{
				Log.Warning(string.Format("[{0}] {1} not found (id={2}).", "WorldAddress", "Entity", entityId));
			}
			break;
		}
		if (obj is T result)
		{
			return result;
		}
		Log.Warning("[WorldAddress] could not resolve world object to type " + typeof(T).Name + ".");
		return null;
	}

	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write((byte)type);
		switch (type)
		{
		case WorldObjectType.TEFeature:
			StreamUtils.Write(_bw, pos);
			_bw.Write(featureName ?? string.Empty);
			break;
		case WorldObjectType.TileEntity:
			StreamUtils.Write(_bw, pos);
			break;
		case WorldObjectType.Entity:
			_bw.Write(entityId);
			break;
		}
	}

	public static WorldAddress Read(PooledBinaryReader _br)
	{
		WorldObjectType worldObjectType = (WorldObjectType)_br.ReadByte();
		switch (worldObjectType)
		{
		case WorldObjectType.None:
			return default;
		case WorldObjectType.TEFeature:
		{
			Vector3i vector3i = StreamUtils.ReadVector3i(_br);
			return new WorldAddress(worldObjectType, vector3i, _br.ReadString(), -1);
		}
		case WorldObjectType.TileEntity:
			return new WorldAddress(worldObjectType, StreamUtils.ReadVector3i(_br), null, -1);
		case WorldObjectType.Entity:
			return new WorldAddress(worldObjectType, Vector3i.zero, null, _br.ReadInt32());
		default:
			Log.Warning(string.Format("[{0}] Unsupported type {1}.", "WorldAddress", worldObjectType));
			return default;
		}
	}
}
