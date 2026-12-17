using Audio;
using Services.Analytics.Events;
using UnityEngine;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions;

[Preserve]
public class ActionDropHeldItem : ActionBaseItemAction
{
	public string DropSound = "";

	public static string PropDropSound = "drop_sound";

	public override bool CanPerform(Entity target)
	{
		if (target is EntityPlayer entityPlayer)
		{
			if (entityPlayer.inventory.holdingItemStack.IsEmpty())
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public override void OnClientPerform(Entity target)
	{
		EntityAlive entityAlive = target as EntityAlive;
		if (entityAlive != null)
		{
			Inventory inventory = entityAlive.inventory;
			if (inventory.holdingItem != inventory.Hand.BareHandItem)
			{
				Vector3 dropPosition = entityAlive.GetDropPosition();
				ItemValue holdingItemItemValue = inventory.holdingItemItemValue;
				int num = inventory.holdingItemStack.count;
				GameManager.Instance.DropContentInLootContainerServer(entityAlive.entityId, "DroppedLootContainerTwitch", dropPosition, new ItemStack[1] { inventory.holdingItemStack.Clone() });
				entityAlive.AddUIHarvestingItem(new ItemStack(holdingItemItemValue.Clone(), -num));
				Manager.BroadcastPlay(entityAlive, DropSound);
				inventory.ToolBeltChangeType = ToolBeltUsageEventData.ChangeTypes.TwitchAction;
				inventory.DecHoldingItem(num);
				inventory.ToolBeltChangeType = null;
			}
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(PropDropSound, ref DropSound);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override BaseAction CloneChildSettings()
	{
		return new ActionDropHeldItem
		{
			targetGroup = targetGroup,
			DropSound = DropSound
		};
	}
}
