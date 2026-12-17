using UnityEngine.Scripting;

[Preserve]
public class NetPackageSingleSignData : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public string libraryId;

	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] signBlob;

	public NetPackageSingleSignData Setup(string _libraryId, byte[] _signBlob)
	{
		libraryId = _libraryId;
		signBlob = _signBlob;
		return this;
	}

	public override void read(PooledBinaryReader _br)
	{
		libraryId = _br.ReadString();
		int num = _br.ReadInt32();
		if (num > 0)
		{
			signBlob = new byte[num];
			_br.ReadExact(signBlob);
		}
		else
		{
			signBlob = null;
		}
	}

	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(libraryId);
		int num = ((signBlob != null) ? signBlob.Length : 0);
		_bw.Write(num);
		if (num > 0)
		{
			_bw.Write(signBlob);
		}
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (signBlob == null)
		{
			Log.Warning("[NetPackageSingleSignData] Received an empty sign blob for library '" + libraryId + "'; ignoring.");
			return;
		}
		SignDataManager.Instance.ProcessSignReceived(libraryId, signBlob);
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(this, _onlyClientsAttachedToAnEntity: false, -1, Sender.entityId);
		}
	}
}
