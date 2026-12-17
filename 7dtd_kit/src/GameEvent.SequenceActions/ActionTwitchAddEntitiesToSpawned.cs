using Twitch;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions;

[Preserve]
public class ActionTwitchAddEntitiesToSpawned : ActionBaseTargetAction
{
	public override ActionCompleteStates PerformTargetAction(Entity target)
	{
		if (Owner.Target is EntityPlayer { TwitchEnabled: false })
		{
			return ActionCompleteStates.Complete;
		}
		if (target is EntityAlive entityAlive)
		{
			if (target is EntityPlayer)
			{
				return ActionCompleteStates.Complete;
			}
			if (!TwitchManager.Current.LiveListContains(entityAlive.entityId))
			{
				entityAlive.SetSpawnByData(Owner.Target.entityId, Owner.ExtraData);
				GameEventManager.Current.RegisterSpawnedEntity(entityAlive, target, Owner.Requester, Owner);
				if (Owner.Requester != null)
				{
					if (Owner.Requester is EntityPlayerLocal)
					{
						GameEventManager.Current.HandleGameEntitySpawned(Owner.Name, entityAlive.entityId, Owner.Tag);
					}
					else
					{
						SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageGameEventResponse>().Setup(Owner.Name, Owner.Target.entityId, Owner.ExtraData, Owner.Tag, NetPackageGameEventResponse.ResponseTypes.TwitchSetOwner, entityAlive.entityId), _onlyClientsAttachedToAnEntity: false, Owner.Requester.entityId);
					}
				}
			}
		}
		return ActionCompleteStates.Complete;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override BaseAction CloneChildSettings()
	{
		return new ActionTwitchAddEntitiesToSpawned
		{
			targetGroup = targetGroup
		};
	}
}
