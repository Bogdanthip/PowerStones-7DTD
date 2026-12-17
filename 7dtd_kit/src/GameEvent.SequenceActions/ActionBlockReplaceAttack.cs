using System.Collections.Generic;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions;

[Preserve]
public class ActionBlockReplaceAttack : ActionBlockReplace
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public List<Vector3i> blocksAdded = new List<Vector3i>();

	[PublicizedFrom(EAccessModifier.Protected)]
	public float timeAlive = -1f;

	[PublicizedFrom(EAccessModifier.Protected)]
	public string removeSound = "";

	[PublicizedFrom(EAccessModifier.Protected)]
	public bool refundOnRemove;

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropTimeAlive = "time_alive";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropRemoveSound = "remove_sound";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropRefundOnRemove = "refund_on_remove";

	[PublicizedFrom(EAccessModifier.Protected)]
	public override BlockChangeInfo UpdateBlock(World world, Vector3i currentPos, BlockValue blockValue)
	{
		if (blockTo == null)
		{
			return null;
		}
		if (emptyOnly && !blockValue.isair)
		{
			return null;
		}
		if (!blockValue.Block.blockMaterial.CanDestroy)
		{
			return null;
		}
		BlockValue blockValue2 = Block.GetBlockValue(blockTo[random.RandomRange(0, blockTo.Length)]);
		if (blockValue.type != blockValue2.type)
		{
			if (!blockValue2.isair)
			{
				if (blocksAdded == null)
				{
					blocksAdded = new List<Vector3i>();
				}
				blocksAdded.Add(currentPos);
			}
			return new BlockChangeInfo(currentPos, blockValue2, _updateLight: true);
		}
		return null;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ChangesComplete()
	{
		base.ChangesComplete();
		if (blocksAdded == null)
		{
			return;
		}
		GameEventManager.SpawnedBlocksEntry spawnedBlocksEntry = GameEventManager.Current.RegisterSpawnedBlocks(blocksAdded, Owner.Target, Owner.Requester, Owner, timeAlive, removeSound, (Owner.Target != null) ? Owner.Target.position : Owner.TargetPosition, refundOnRemove);
		if (Owner.Requester != null)
		{
			if (Owner.Requester is EntityPlayerLocal)
			{
				GameEventManager.Current.HandleGameBlocksAdded(Owner.Name, spawnedBlocksEntry.BlockGroupID, blocksAdded, Owner.Tag);
			}
			else
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageGameEventResponse>().Setup(NetPackageGameEventResponse.ResponseTypes.BlocksAdded, Owner.Name, spawnedBlocksEntry.BlockGroupID, blocksAdded, Owner.Tag), _onlyClientsAttachedToAnEntity: false, Owner.Requester.entityId);
			}
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseFloat(PropTimeAlive, ref timeAlive);
		properties.ParseString(PropRemoveSound, ref removeSound);
		properties.ParseBool(PropRefundOnRemove, ref refundOnRemove);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override BaseAction CloneChildSettings()
	{
		return new ActionBlockReplaceAttack
		{
			blockTo = blockTo,
			emptyOnly = emptyOnly,
			timeAlive = timeAlive,
			removeSound = removeSound,
			refundOnRemove = refundOnRemove
		};
	}
}
