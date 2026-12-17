using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions;

[Preserve]
public class ActionBaseItemAction : ActionBaseClientAction
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum ItemLocations
	{
		Toolbelt,
		Backpack,
		Equipment,
		BiomeBadge,
		Held
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public enum CountTypes
	{
		Items,
		Slots
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public List<ItemLocations> itemLocations = new List<ItemLocations>();

	[PublicizedFrom(EAccessModifier.Protected)]
	public string itemTags = "";

	[PublicizedFrom(EAccessModifier.Protected)]
	public FastTags<TagGroup.Global> fastItemTags = FastTags<TagGroup.Global>.none;

	[PublicizedFrom(EAccessModifier.Protected)]
	public CountTypes countType;

	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isFinished;

	[PublicizedFrom(EAccessModifier.Protected)]
	public int count = -1;

	[PublicizedFrom(EAccessModifier.Protected)]
	public string countText = "";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropItemLocation = "items_location";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropItemTag = "items_tags";

	public static string PropFullCount = "count";

	public static string PropCountType = "count_type";

	public override void OnClientPerform(Entity target)
	{
		if (!(target is EntityPlayer entityPlayer))
		{
			return;
		}
		OnClientActionStarted(entityPlayer);
		count = GameEventManager.GetIntValue(entityPlayer, countText, -1);
		bool flag = false;
		FastTags<TagGroup.Global>.Parse(itemTags);
		if (itemLocations.Contains(ItemLocations.Toolbelt) && !isFinished)
		{
			for (int i = 0; i < entityPlayer.inventory.Length; i++)
			{
				ItemStack stack = entityPlayer.inventory.GetItem(i).Clone();
				if (HandleItemStackChange(ref stack, entityPlayer))
				{
					entityPlayer.inventory.SetItem(i, stack);
					flag = true;
				}
				if (isFinished)
				{
					break;
				}
			}
			if (flag)
			{
				entityPlayer.bPlayerStatsChanged = true;
			}
		}
		flag = false;
		if (itemLocations.Contains(ItemLocations.Equipment) || (itemLocations.Contains(ItemLocations.BiomeBadge) && !isFinished))
		{
			int slotCount = entityPlayer.equipment.GetSlotCount();
			for (int j = 0; j < slotCount; j++)
			{
				if ((((EquipmentSlots)j).SlotType() == EquipmentSlotType.BiomeGear && !itemLocations.Contains(ItemLocations.BiomeBadge)) || (((EquipmentSlots)j).SlotType() == EquipmentSlotType.Armor && !itemLocations.Contains(ItemLocations.Equipment)))
				{
					continue;
				}
				if (CheckEquipmentReplace(entityPlayer.equipment, j))
				{
					ItemValue itemValue = entityPlayer.equipment.GetSlotItem(j);
					if (HandleItemValueChange(ref itemValue, entityPlayer))
					{
						entityPlayer.equipment.SetSlotItem(j, itemValue);
						flag = true;
					}
				}
				if (isFinished)
				{
					break;
				}
			}
			if (flag)
			{
				entityPlayer.bPlayerStatsChanged = true;
			}
		}
		flag = false;
		if (itemLocations.Contains(ItemLocations.Backpack) && !isFinished)
		{
			for (int k = 0; k < entityPlayer.bag.SlotCount; k++)
			{
				ItemStack stack2 = entityPlayer.bag.ItemGrid[k].Clone();
				if (HandleItemStackChange(ref stack2, entityPlayer))
				{
					entityPlayer.bag.ItemGrid[k] = stack2;
					flag = true;
				}
				if (isFinished)
				{
					break;
				}
			}
			if (flag)
			{
				entityPlayer.bPlayerStatsChanged = true;
			}
		}
		if (itemLocations.Contains(ItemLocations.Backpack) && !isFinished)
		{
			XUiC_DragAndDropWindow dragAndDropWindow = LocalPlayerUI.GetUIForPrimaryPlayer().xui.DragAndDropWindow;
			if (!dragAndDropWindow.CurrentStack.IsEmpty())
			{
				ItemStack stack3 = dragAndDropWindow.CurrentStack;
				if (HandleItemStackChange(ref stack3, entityPlayer))
				{
					entityPlayer.bPlayerStatsChanged = true;
				}
			}
		}
		if (!itemLocations.Contains(ItemLocations.Toolbelt) && itemLocations.Contains(ItemLocations.Held) && !isFinished)
		{
			Inventory inventory = entityPlayer.inventory;
			if (inventory.holdingItem != inventory.Hand.BareHandItem)
			{
				ItemStack stack4 = inventory.holdingItemStack;
				if (HandleItemStackChange(ref stack4, entityPlayer))
				{
					inventory.SetItem(inventory.holdingItemIdx, stack4);
					entityPlayer.bPlayerStatsChanged = true;
				}
			}
		}
		OnClientActionEnded(entityPlayer);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool CheckEquipmentReplace(Equipment equipment, int slot)
	{
		return true;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnClientActionStarted(EntityPlayer player)
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnClientActionEnded(EntityPlayer player)
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool HandleItemStackChange(ref ItemStack stack, EntityPlayer player)
	{
		return false;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool HandleItemValueChange(ref ItemValue itemValue, EntityPlayer player)
	{
		return false;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public void AddStack(EntityPlayerLocal player, ItemStack stack)
	{
		if (!LocalPlayerUI.GetUIForPlayer(player).xui.PlayerInventory.AddItem(stack))
		{
			GameManager.Instance.ItemDropServer(stack, player.GetPosition(), Vector3.zero);
		}
	}

	public override BaseAction Clone()
	{
		ActionBaseItemAction actionBaseItemAction = (ActionBaseItemAction)base.Clone();
		actionBaseItemAction.countText = countText;
		actionBaseItemAction.countType = countType;
		actionBaseItemAction.itemTags = itemTags;
		actionBaseItemAction.fastItemTags = fastItemTags;
		actionBaseItemAction.itemLocations = new List<ItemLocations>(itemLocations);
		return actionBaseItemAction;
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		ItemLocations result = ItemLocations.Toolbelt;
		if (properties.Values.ContainsKey(PropItemLocation))
		{
			string[] array = properties.Values[PropItemLocation].Split(',');
			itemLocations.Clear();
			for (int i = 0; i < array.Length; i++)
			{
				if (Enum.TryParse<ItemLocations>(array[i], ignoreCase: true, out result))
				{
					itemLocations.Add(result);
				}
			}
		}
		properties.ParseString(PropItemTag, ref itemTags);
		fastItemTags = FastTags<TagGroup.Global>.Parse(itemTags);
		properties.ParseString(PropFullCount, ref countText);
		properties.ParseEnum(PropCountType, ref countType);
	}
}
