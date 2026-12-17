using UnityEngine.Scripting;

[Preserve]
public class NetPackageSignDelete : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId signId;

	public NetPackageSignDelete Setup(GlobalSignId _signId)
	{
		signId = _signId;
		return this;
	}

	public override void read(PooledBinaryReader _br)
	{
		signId = GlobalSignId.FromStream(_br);
	}

	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		signId.ToStream(_bw);
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!signId.IsValid)
		{
			Log.Warning($"[NetPackageSignDelete] Received invalid sign id '{signId}'; ignoring.");
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (signId.libraryId == "[D]")
			{
				Log.Warning($"[NetPackageSignDelete] Client '{Sender.playerName}' ({Sender.InternalId}) requested deletion of sign '{signId}' from the default library; ignoring.");
				return;
			}
			if (SignDataManager.localLibraryIds.Contains(signId.libraryId))
			{
				Log.Warning($"[NetPackageSignDelete] Client '{Sender.playerName}' ({Sender.InternalId}) requested deletion of sign '{signId}' from a local library; ignoring.");
				return;
			}
			if (SignDataManager.IsPlayerLibraryId(signId.libraryId))
			{
				if (signId.libraryId != Sender.InternalId?.CombinedString)
				{
					Log.Warning($"[NetPackageSignDelete] Client '{Sender.playerName}' ({Sender.InternalId}) requested deletion of sign '{signId}', which they don't own; ignoring.");
					return;
				}
			}
			else if (!PrefabEditModeManager.Instance.IsActive())
			{
				Log.Warning($"[NetPackageSignDelete] Client '{Sender.playerName}' ({Sender.InternalId}) requested deletion of sign '{signId}' from prefab library whilst not in prefab editor; ignoring.");
				return;
			}
		}
		SignDataManager.Instance.ProcessSignDeleteReceived(signId);
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(this, _onlyClientsAttachedToAnEntity: false, -1, Sender.entityId);
		}
	}
}
