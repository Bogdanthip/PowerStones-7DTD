using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions;

[Preserve]
public class ActionRemoveVehicles : ActionRemoveEntities
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum ReturnVehicleTypes
	{
		None,
		Vehicle,
		Parts
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public bool returnItems = true;

	[PublicizedFrom(EAccessModifier.Protected)]
	public bool returnFuel;

	[PublicizedFrom(EAccessModifier.Protected)]
	public ReturnVehicleTypes includeVehicle;

	public static string PropReturnItems = "return_items";

	public static string PropReturnFuel = "return_fuel";

	public static string PropIncludeVehicle = "return_vehicle_type";

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleRemoveData(GameEventManager gm, Entity ent)
	{
		if (ent is EntityVehicle)
		{
			EntityVehicle entityVehicle = ent as EntityVehicle;
			for (int i = 0; i < entityVehicle.GetAttachMaxCount(); i++)
			{
				EntityPlayer entityPlayer = entityVehicle.GetAttached(i) as EntityPlayer;
				if (entityPlayer != null)
				{
					if (entityPlayer.isEntityRemote)
					{
						SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageCloseAllWindows>().Setup(entityPlayer.entityId), _onlyClientsAttachedToAnEntity: false, entityPlayer.entityId);
					}
					else
					{
						(entityPlayer as EntityPlayerLocal).PlayerUI.windowManager.CloseAllOpenModalWindows();
					}
					entityPlayer.SendDetach();
				}
			}
			List<ItemStack> list = new List<ItemStack>();
			switch (includeVehicle)
			{
			case ReturnVehicleTypes.Vehicle:
				list.Add(new ItemStack(entityVehicle.GetVehicle().GetUpdatedItemValue(), 1));
				break;
			case ReturnVehicleTypes.Parts:
			{
				ItemStack[] items = entityVehicle.GetVehicle().GetItems();
				for (int j = 0; j < items[0].itemValue.CosmeticModCount; j++)
				{
					ItemValue cosmeticMod = items[0].itemValue.GetCosmeticMod(j);
					if (cosmeticMod != null && !cosmeticMod.IsEmpty())
					{
						list.Add(new ItemStack(cosmeticMod.Clone(), 1));
					}
				}
				for (int k = 0; k < items[0].itemValue.ModificationCount; k++)
				{
					ItemValue modification = items[0].itemValue.GetModification(k);
					if (modification != null && !modification.IsEmpty())
					{
						list.Add(new ItemStack(modification.Clone(), 1));
					}
				}
				if (entityVehicle.GetVehicle().RecipeName == null)
				{
					break;
				}
				Recipe recipe = CraftingManager.GetRecipe(entityVehicle.GetVehicle().RecipeName);
				if (recipe == null)
				{
					break;
				}
				for (int l = 0; l < recipe.ingredients.Count; l++)
				{
					ItemStack itemStack = recipe.ingredients[l].Clone();
					if (itemStack.itemValue.HasQuality)
					{
						itemStack.itemValue.Quality = 1;
					}
					list.Add(itemStack);
				}
				break;
			}
			}
			if (returnFuel)
			{
				int fuelCount = entityVehicle.GetFuelCount();
				if (fuelCount > 0)
				{
					list.Add(new ItemStack(ItemClass.GetItem(entityVehicle.vehicle.GetFuelItem()), fuelCount));
				}
			}
			if (returnItems)
			{
				for (int m = 0; m < entityVehicle.inventory.Length; m++)
				{
					ItemStack item = entityVehicle.inventory.GetItem(m);
					if (!item.IsEmpty())
					{
						list.Add(item.Clone());
					}
				}
				for (int n = 0; n < entityVehicle.bag.SlotCount; n++)
				{
					ItemStack itemStack2 = entityVehicle.bag.ItemGrid[n];
					if (!itemStack2.IsEmpty())
					{
						list.Add(itemStack2.Clone());
					}
				}
			}
			if (list.Count > 0)
			{
				EntityLootContainer entityLootContainer = EntityFactory.CreateEntity("DroppedLootContainerTwitch".GetHashCode(), ent.position, Vector3.zero) as EntityLootContainer;
				if (entityLootContainer != null)
				{
					entityLootContainer.SetContent(ItemStack.Clone(list));
				}
				GameManager.Instance.World.SpawnEntityInWorld(entityLootContainer);
			}
		}
		else
		{
			if (!(ent is EntityTurret))
			{
				return;
			}
			EntityTurret entityTurret = ent as EntityTurret;
			for (int num = 0; num < entityTurret.GetAttachMaxCount(); num++)
			{
				EntityPlayer entityPlayer2 = entityTurret.GetAttached(num) as EntityPlayer;
				if (entityPlayer2 != null)
				{
					if (entityPlayer2.isEntityRemote)
					{
						SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageCloseAllWindows>().Setup(entityPlayer2.entityId), _onlyClientsAttachedToAnEntity: false, entityPlayer2.entityId);
					}
					else
					{
						(entityPlayer2 as EntityPlayerLocal).PlayerUI.windowManager.CloseAllOpenModalWindows();
					}
					entityPlayer2.SendDetach();
				}
			}
			if (!returnItems)
			{
				return;
			}
			List<ItemStack> list2 = new List<ItemStack>();
			for (int num2 = 0; num2 < entityTurret.inventory.Length; num2++)
			{
				ItemStack item2 = entityTurret.inventory.GetItem(num2);
				if (!item2.IsEmpty())
				{
					list2.Add(item2.Clone());
				}
			}
			for (int num3 = 0; num3 < entityTurret.bag.SlotCount; num3++)
			{
				ItemStack itemStack3 = entityTurret.bag.ItemGrid[num3];
				if (!itemStack3.IsEmpty())
				{
					list2.Add(itemStack3.Clone());
				}
			}
			if (includeVehicle == ReturnVehicleTypes.Vehicle)
			{
				list2.Add(new ItemStack(entityTurret.OriginalItemValue, 1));
			}
			if (list2.Count > 0)
			{
				EntityLootContainer entityLootContainer2 = EntityFactory.CreateEntity("DroppedLootContainerTwitch".GetHashCode(), ent.position, Vector3.zero) as EntityLootContainer;
				if (entityLootContainer2 != null)
				{
					entityLootContainer2.SetContent(ItemStack.Clone(list2));
				}
				GameManager.Instance.World.SpawnEntityInWorld(entityLootContainer2);
			}
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseBool(PropReturnItems, ref returnItems);
		properties.ParseBool(PropReturnFuel, ref returnFuel);
		properties.ParseEnum(PropIncludeVehicle, ref includeVehicle);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override BaseAction CloneChildSettings()
	{
		return new ActionRemoveVehicles
		{
			targetGroup = targetGroup,
			returnItems = returnItems,
			includeVehicle = includeVehicle,
			returnFuel = returnFuel
		};
	}
}
