using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class XUiBindingHelper
{
	public const string BoostedItemTypeIcon = "star";

	public const string ModdedItemTypeIcon = "modded";

	public const string CombinedItemTypeIcon = "add";

	public static readonly Color32 StatBoostedColor = new Color32(byte.MaxValue, 175, 11, byte.MaxValue);

	public static readonly Color32 CombinedIconColor = new Color(0f, 194f, 153f, 255f);

	public static string GetItemTypeIconValue(XUi xui, ItemStack itemStack)
	{
		ItemClass itemClass = itemStack.itemValue?.ItemClass;
		if (itemStack.IsEmpty() || itemClass == null)
		{
			return string.Empty;
		}
		if (itemClass.IsBlock() && itemStack.itemValue.TextureFullArray.IsDefault)
		{
			return Block.list[itemStack.itemValue.type].ItemTypeIcon;
		}
		if (itemStack.itemValue.HasMods())
		{
			return "modded";
		}
		if (itemStack.itemValue.WasCombined)
		{
			return "add";
		}
		if (itemStack.itemValue.HasAnyBoostedStats())
		{
			return "star";
		}
		if (itemClass.AltItemTypeIcon != null && !string.IsNullOrEmpty(itemClass.Unlocks) && XUiM_ItemStack.CheckKnown(xui.playerUI.entityPlayer, itemClass, itemStack.itemValue))
		{
			return itemClass.AltItemTypeIcon;
		}
		return itemClass.ItemTypeIcon;
	}

	public static string GetHasItemTypeIconValue(ItemStack itemStack)
	{
		return GetHasItemTypeIconValueInternal(itemStack).ToString();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool GetHasItemTypeIconValueInternal(ItemStack itemStack)
	{
		ItemClass itemClass = itemStack.itemValue?.ItemClass;
		if (itemStack.IsEmpty() || itemClass == null)
		{
			return false;
		}
		ItemValue itemValue = itemStack.itemValue;
		if (itemClass.IsBlock())
		{
			return !string.IsNullOrEmpty(Block.list[itemValue.type].ItemTypeIcon);
		}
		if (itemValue.HasAnyBoostedStats() || itemValue.HasMods() || itemValue.WasCombined)
		{
			return true;
		}
		return !string.IsNullOrEmpty(itemClass.ItemTypeIcon);
	}

	public static string GetItemTypeIconTintValue(XUi xui, ItemStack itemStack, CachedStringFormatterXuiRgbaColor colorFormatter)
	{
		return colorFormatter.Format(GetItemTypeIconTintColor(xui, itemStack));
	}

	public static Color32 GetItemTypeIconTintColor(XUi xui, ItemStack itemStack)
	{
		Color32 result = Color.white;
		ItemClass itemClass = itemStack.itemValue.ItemClass;
		if (!itemStack.IsEmpty() && itemClass != null && !string.IsNullOrEmpty(itemClass.Unlocks) && XUiM_ItemStack.CheckKnown(xui.playerUI.entityPlayer, itemClass, itemStack.itemValue))
		{
			result = itemClass.AltItemTypeIconColor;
		}
		else if (itemStack.itemValue.HasAnyBoostedStats())
		{
			result = StatBoostedColor;
		}
		else if (itemStack.itemValue.WasCombined)
		{
			result = CombinedIconColor;
		}
		else if (itemStack.itemValue.HasMods())
		{
			result = Color.white;
		}
		return result;
	}
}
