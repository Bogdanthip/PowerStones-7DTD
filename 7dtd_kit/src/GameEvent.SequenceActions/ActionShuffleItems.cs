using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions;

[Preserve]
public class ActionShuffleItems : ActionBaseClientAction
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum ItemLocations
	{
		Toolbelt,
		Backpack
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public List<ItemLocations> itemLocations = new List<ItemLocations>();

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropItemLocation = "items_location";

	public override void OnClientPerform(Entity target)
	{
		if (target is EntityPlayer player)
		{
			GameManager.Instance.StartCoroutine(handleShuffle(player));
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator handleShuffle(EntityPlayer player)
	{
		while (player.inventory.IsHandBusy())
		{
			yield return new WaitForSeconds(0.25f);
		}
		List<ItemStack> list = new List<ItemStack>();
		if (itemLocations.Contains(ItemLocations.Toolbelt))
		{
			for (int i = 0; i < player.inventory.Length; i++)
			{
				list.Add(player.inventory.GetItem(i).Clone());
			}
		}
		if (itemLocations.Contains(ItemLocations.Backpack))
		{
			for (int j = 0; j < player.bag.SlotCount; j++)
			{
				list.Add(player.bag.ItemGrid[j].Clone());
			}
		}
		GameRandom random = GameEventManager.Current.Random;
		for (int k = 0; k < list.Count * 2; k++)
		{
			int num = random.RandomRange(list.Count);
			int num2 = random.RandomRange(list.Count);
			ItemStack value = list[num];
			list[num] = list[num2];
			list[num2] = value;
		}
		int num3 = 0;
		if (itemLocations.Contains(ItemLocations.Toolbelt))
		{
			Inventory inventory = player.inventory;
			for (int l = 0; l < inventory.Length; l++)
			{
				inventory.SetItem(l, list[num3++]);
			}
			player.bPlayerStatsChanged = true;
		}
		if (itemLocations.Contains(ItemLocations.Backpack))
		{
			for (int m = 0; m < player.bag.SlotCount; m++)
			{
				player.bag.ItemGrid[m] = list[num3++];
			}
			player.bPlayerStatsChanged = true;
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		ItemLocations result = ItemLocations.Toolbelt;
		if (!properties.Values.ContainsKey(PropItemLocation))
		{
			return;
		}
		string[] array = properties.Values[PropItemLocation].Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (Enum.TryParse<ItemLocations>(array[i], ignoreCase: true, out result))
			{
				itemLocations.Add(result);
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override BaseAction CloneChildSettings()
	{
		return new ActionShuffleItems
		{
			itemLocations = itemLocations,
			targetGroup = targetGroup
		};
	}
}
