using UnityEngine.Scripting;

[Preserve]
public class XUiC_ItemPartStack : XUiC_BasePartStack
{
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue itemValue;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	[PublicizedFrom(EAccessModifier.Private)]
	public string lblStackMissing;

	public ItemValue ItemValue
	{
		get
		{
			return itemValue;
		}
		set
		{
			itemValue = value;
			ItemStack = new ItemStack(value, 1);
		}
	}

	public ItemClass ExpectedItemClass
	{
		get
		{
			return expectedItemClass;
		}
		set
		{
			expectedItemClass = value;
			SetEmptySpriteName();
		}
	}

	public override void Init()
	{
		base.Init();
		lblStackMissing = Localization.Get("lblPartStackMissing");
	}

	public override string GetAtlas()
	{
		if (ItemStack.IsEmpty())
		{
			return "ItemIconAtlasGreyscale";
		}
		return "ItemIconAtlas";
	}

	public override string GetPartName()
	{
		if (itemClass == null && expectedItemClass == null)
		{
			return "";
		}
		if (itemClass == null)
		{
			return string.Format(lblStackMissing, expectedItemClass.GetLocalizedItemName());
		}
		return itemClass.GetLocalizedItemName();
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetEmptySpriteName()
	{
		if (expectedItemClass != null && expectedItemClass.Id != 0)
		{
			emptySpriteName = expectedItemClass.GetIconName();
		}
		else
		{
			emptySpriteName = "";
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool CanSwap(ItemStack stack)
	{
		if (!(stack.itemValue.ItemClass is ItemClassModifier itemClassModifier))
		{
			return false;
		}
		ItemValue itemValue = xui.AssembleItem.CurrentItem.itemValue;
		ItemClass itemClass = itemValue.ItemClass;
		if (itemClass.HasAnyTags(itemClassModifier.DisallowedTags))
		{
			return false;
		}
		if (!itemClass.HasAnyTags(itemClassModifier.InstallableTags))
		{
			return false;
		}
		if (itemClassModifier.HasAnyTags(EntityDrone.StorageModifierTags))
		{
			return true;
		}
		if (itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes) && itemValue.CosmeticModCount > 0)
		{
			for (int i = 0; i < itemValue.CosmeticModCount; i++)
			{
				if (itemValue.GetCosmeticMod(i) == null || itemValue.GetCosmeticMod(i).IsEmpty())
				{
					return true;
				}
			}
			return false;
		}
		bool flag = itemClassModifier.InstallableTags.IsEmpty || itemClass.HasAnyTags(itemClassModifier.InstallableTags);
		int num = 0;
		_ = ItemClass;
		for (int j = 0; j < itemValue.ModificationCount; j++)
		{
			if (itemValue.GetModification(j).ItemClass != null && itemValue.GetModification(j).ItemClass is ItemClassModifier itemClassModifier2 && !itemValue.GetModification(j).Equals(this.itemValue) && itemClassModifier.ModifierTags.Test_AnySet(itemClassModifier2.ModifierTags))
			{
				num++;
			}
		}
		if (num >= stack.itemValue.ItemClass.MaxModsAllowed)
		{
			return false;
		}
		if (flag)
		{
			if (this.itemValue != null && this.itemValue.type != 0)
			{
				return (this.itemValue.ItemClass as ItemClassModifier).Type == ItemClassModifier.ModifierTypes.Attachment;
			}
			return true;
		}
		return false;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool CanRemove()
	{
		bool flag = true;
		if (itemClass is ItemClassModifier itemClassModifier)
		{
			flag = flag && itemClassModifier.Type == ItemClassModifier.ModifierTypes.Attachment;
			if (itemClassModifier.ModifierTags.Test_AnySet(EntityVehicle.StorageModifierTags) && WindowGroup.Controller is XUiC_VehicleWindowGroup xUiC_VehicleWindowGroup)
			{
				flag = flag && xUiC_VehicleWindowGroup.CurrentVehicleEntity.CanRemoveInventoryMod();
			}
		}
		return flag;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SwapItem()
	{
		ItemClassModifier itemClassModifier = xui.DragAndDropWindow.CurrentStack.itemValue.ItemClass as ItemClassModifier;
		base.SwapItem();
		if (itemClassModifier != null && itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes))
		{
			xui.DragAndDropWindow.SetCurrentStack(ItemStack.Empty);
			xui.DragAndDropWindow.PickUpType = StackLocation;
		}
	}
}
