using UnityEngine.Scripting;

[Preserve]
public class NetPackageLockTarget : NetPackage, IMemoryPoolableObject
{
	[PublicizedFrom(EAccessModifier.Private)]
	public PooledExpandableMemoryStream payload;

	public NetPackageLockTarget Setup(PooledExpandableMemoryStream _payload)
	{
		payload = MemoryPools.poolMemoryStream.AllocSync(_bReset: true);
		_payload.WriteTo(payload);
		return this;
	}

	public override void read(PooledBinaryReader _br)
	{
		payload = MemoryPools.poolMemoryStream.AllocSync(_bReset: true);
		int length = _br.ReadInt32();
		StreamUtils.StreamCopy(_br.BaseStream, payload, length);
	}

	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write((int)payload.Length);
		payload.WriteTo(_bw.BaseStream);
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		using PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(_bReset: false);
		lock (payload)
		{
			pooledBinaryReader.SetBaseStream(payload);
			payload.Position = 0L;
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				LockManager.Instance.ProcessRequest(pooledBinaryReader, Sender.entityId);
			}
			else
			{
				LockManager.Instance.ProcessResponse(pooledBinaryReader);
			}
		}
	}

	public void Reset()
	{
		if (payload != null)
		{
			MemoryPools.poolMemoryStream.FreeSync(payload);
			payload = null;
		}
	}

	public void Cleanup()
	{
		Reset();
	}
}
