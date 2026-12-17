using System;
using UnityEngine.Scripting;

[Preserve]
public class NetPackageConfirmSpawnEntity : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public int createdEntityId;

	[PublicizedFrom(EAccessModifier.Private)]
	public Guid key;

	public override NetPackageDirection PackageDirection => NetPackageDirection.ToClient;

	public NetPackageConfirmSpawnEntity Setup(int _createdEntityId, Guid _key)
	{
		createdEntityId = _createdEntityId;
		key = _key;
		return this;
	}

	public override void read(PooledBinaryReader _reader)
	{
		createdEntityId = (int)_reader.ReadInt64();
		byte[] array = new byte[16];
		_reader.Read(array, 0, 16);
		key = new Guid(array);
	}

	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((long)createdEntityId);
		_writer.Write(key.ToByteArray());
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityPlayerLocal primaryPlayer = _world.GetPrimaryPlayer();
		if (primaryPlayer != null)
		{
			Entity entity = _world.GetEntity(createdEntityId);
			if (entity != null)
			{
				primaryPlayer.HandleRequestedEntitySpawn(key, entity);
			}
		}
	}
}
