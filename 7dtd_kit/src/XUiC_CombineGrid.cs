using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_CombineGrid : XUiC_ItemStackGrid
{
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_RequiredItemStack merge1;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_RequiredItemStack merge2;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnCombine;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack result = ItemStack.Empty;

	[PublicizedFrom(EAccessModifier.Private)]
	public float experienceFromLastResult;

	[PublicizedFrom(EAccessModifier.Private)]
	public TEFeatureCombine te;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemDisplayEntry itemDisplayEntry;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterXuiRgbaColor iconTintColorFormatter = new CachedStringFormatterXuiRgbaColor();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterXuiRgbaColor durabilityColorFormatter = new CachedStringFormatterXuiRgbaColor();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterXuiRgbaColor itemStackColorFormatter = new CachedStringFormatterXuiRgbaColor();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterXuiRgbaColor iconTypeIconTintFormatter = new CachedStringFormatterXuiRgbaColor();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterFloat removedDurabilityFillFormatter = new CachedStringFormatterFloat();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterFloat durabilityFillFormatter = new CachedStringFormatterFloat();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterInt durabilityTextFormatter = new CachedStringFormatterInt();

	public override void Init()
	{
		base.Init();
		if (itemControllers.Length == 2)
		{
			merge1 = (XUiC_RequiredItemStack)itemControllers[0];
			merge2 = (XUiC_RequiredItemStack)itemControllers[1];
			XUiC_RequiredItemStack xUiC_RequiredItemStack = merge1;
			XUiC_ItemStack.StackLocationTypes stackLocation = (merge2.StackLocation = XUiC_ItemStack.StackLocationTypes.Merge);
			xUiC_RequiredItemStack.StackLocation = stackLocation;
			merge1.RequiredType = (merge2.RequiredType = XUiC_RequiredItemStack.RequiredTypes.HasQualityNoParts);
			merge1.SlotChangedEvent += Merge_SlotChangedEvent;
			merge2.SlotChangedEvent += Merge_SlotChangedEvent;
			merge1.FailedSwap += Merge_FailedSwap;
			merge2.FailedSwap += Merge_FailedSwap;
		}
		btnCombine = GetChildById("btnCombine").GetChildByType<XUiC_SimpleButton>();
		btnCombine.Enabled = false;
		btnCombine.OnPressed += BtnCombine_OnPressed;
	}

	public void SetTileEntity(TEFeatureCombine _te)
	{
		te = _te;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Merge_FailedSwap(ItemStack stack)
	{
		ItemValue itemValue = stack.itemValue;
		if (!itemValue.HasQuality || itemValue.ItemClass.HasSubItems)
		{
			GameManager.ShowTooltip(xui.playerUI.entityPlayer, Localization.Get("ttCombineInvalidItem"));
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCombine_OnPressed(XUiController _sender, int _mouseButton)
	{
		EntityPlayer entityPlayer = xui.playerUI.entityPlayer;
		if (!xui.PlayerInventory.AddItem(result))
		{
			GameManager.ShowTooltip(xui.playerUI.entityPlayer, string.Format(Localization.Get("xuiInventoryFullForPickup"), 0), string.Empty, "ui_denied");
			return;
		}
		ItemActionEntryScrap.HandleRemoveAmmo(merge1.ItemStack, xui);
		ItemActionEntryScrap.HandleRemoveAmmo(merge2.ItemStack, xui);
		entityPlayer.Progression.AddLevelExp((int)experienceFromLastResult);
		merge1.ItemStack = ItemStack.Empty;
		merge2.ItemStack = ItemStack.Empty;
		SetResult(ItemStack.Empty);
		te?.HandlePlayComplete();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Merge_SlotChangedEvent(int slotNumber, ItemStack stack)
	{
		btnCombine.Enabled = false;
		if (merge1.ItemStack.IsEmpty() || merge2.ItemStack.IsEmpty() || merge1.ItemStack.itemValue.type != merge2.ItemStack.itemValue.type)
		{
			SetResult(ItemStack.Empty);
			return;
		}
		ItemValue itemValue = merge1.ItemStack.itemValue;
		ItemValue itemValue2 = merge2.ItemStack.itemValue;
		if ((itemValue.HasMods() && itemValue2.HasMods()) || (itemValue.HasCosmetics() && itemValue2.HasCosmetics()))
		{
			GameManager.ShowTooltip(xui.playerUI.entityPlayer, string.Format(Localization.Get("ttCombineRemoveMods"), 0), string.Empty, "ui_denied");
			SetResult(ItemStack.Empty);
			return;
		}
		bool flag = true;
		if (!itemValue.EqualsForMerging(itemValue2))
		{
			ItemStack itemStack = merge1.ItemStack.Clone();
			itemStack.itemValue.MergeBest(merge2.ItemStack.itemValue);
			if ((itemStack.itemValue.Quality > itemValue.Quality || !itemStack.itemValue.EqualsForMerging(itemValue)) && (itemStack.itemValue.Quality > itemValue2.Quality || !itemStack.itemValue.EqualsForMerging(itemValue2)))
			{
				itemStack.itemValue.Meta = 0;
				SetResult(itemStack);
				flag = false;
			}
		}
		if (flag)
		{
			GameManager.ShowTooltip(xui.playerUI.entityPlayer, string.Format(Localization.Get("ttCombineSameItem"), 0), string.Empty, "ui_denied");
			SetResult(ItemStack.Empty);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (ViewComponent != null && !ViewComponent.IsVisible)
		{
			ViewComponent.OnOpen();
			ViewComponent.IsVisible = true;
		}
		XUiC_ItemInfoWindow childByType = xui.GetChildByType<XUiC_ItemInfoWindow>();
		merge1.InfoWindow = childByType;
		merge2.InfoWindow = childByType;
		IsDirty = true;
		merge1.ItemStack = ItemStack.Empty;
		merge2.ItemStack = ItemStack.Empty;
		SetResult(ItemStack.Empty);
		xui.CurrentCombineGrid = this;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (ViewComponent != null && ViewComponent.IsVisible)
		{
			ViewComponent.OnClose();
			ViewComponent.IsVisible = false;
		}
		IsDirty = true;
		AddBackItem(merge1.ItemStack);
		AddBackItem(merge2.ItemStack);
		xui.CurrentCombineGrid = null;
	}

	public bool HasEmptySlot()
	{
		if (!merge1.ItemStack.IsEmpty())
		{
			return merge2.ItemStack.IsEmpty();
		}
		return true;
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public bool TryAddItemToSlot(ItemClass itemClass, ItemStack itemStack)
	{
		if (merge1.ItemStack.IsEmpty())
		{
			if (itemClass.HasQuality && !itemClass.HasSubItems)
			{
				merge1.ItemStack = itemStack;
				return true;
			}
		}
		else if (merge2.ItemStack.IsEmpty() && itemClass.HasQuality && !itemClass.HasSubItems)
		{
			merge2.ItemStack = itemStack;
			return true;
		}
		return false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void SetResult(ItemStack newResult)
	{
		result = newResult;
		btnCombine.Enabled = !result.IsEmpty();
		ItemClass itemClass = result.itemValue?.ItemClass;
		if (itemClass != null)
		{
			itemDisplayEntry = UIDisplayInfoManager.Current.GetDisplayStatsForTag(itemClass.DisplayType);
		}
		RefreshBindings();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void AddBackItem(ItemStack stack)
	{
		if (!stack.IsEmpty() && !xui.PlayerInventory.AddItem(stack))
		{
			EntityPlayer entityPlayer = xui.playerUI.entityPlayer;
			GameManager.Instance.ItemDropServer(stack, entityPlayer.GetPosition(), Vector3.zero);
			entityPlayer.PlayOneShot("itemdropped");
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		ItemClass resultItemClass = result.itemValue?.ItemClass;
		(string, bool) tuple;
		switch (bindingName)
		{
		case "itemicon":
			tuple = (GetItemIconValue(), true);
			break;
		case "itemicontint":
			tuple = (GetItemIconTintValue(), true);
			break;
		case "itemtypeicon":
			tuple = (XUiBindingHelper.GetItemTypeIconValue(xui, result), true);
			break;
		case "hasitemtypeicon":
			tuple = (XUiBindingHelper.GetHasItemTypeIconValue(result), true);
			break;
		case "itemtypeicontint":
			tuple = (XUiBindingHelper.GetItemTypeIconTintValue(xui, result, iconTypeIconTintFormatter), true);
			break;
		case "hasdurability":
			tuple = (GetHasDurabilityValue(), true);
			break;
		case "removeddurabilityfill":
			tuple = (GetRemovedDurabilityFillValue(), true);
			break;
		case "durabilitycolor":
			tuple = (GetDurabilityColorValue(), true);
			break;
		case "durabilityfill":
			tuple = (GetDurabilityFillValue(), true);
			break;
		case "durabilityjustify":
			tuple = (GetDurabilityJustifyValue(), true);
			break;
		case "durabilitytext":
			tuple = (GetDurabilityTextValue(), true);
			break;
		default:
			if (bindingName.StartsWith("itemstackname"))
			{
				tuple = (GetItemStackNameValue((int)char.GetNumericValue(bindingName[bindingName.Length - 1])), true);
				break;
			}
			if (bindingName.StartsWith("itemstackcolor"))
			{
				tuple = (GetItemStackColorValue((int)char.GetNumericValue(bindingName[bindingName.Length - 1])), true);
				break;
			}
			if (bindingName.StartsWith("itemstattitle"))
			{
				tuple = (GetItemStatTitleValue((int)char.GetNumericValue(bindingName[bindingName.Length - 1])), true);
				break;
			}
			if (bindingName.StartsWith("itemstat"))
			{
				tuple = (GetItemStatValue((int)char.GetNumericValue(bindingName[bindingName.Length - 1])), true);
				break;
			}
			goto case null;
		case null:
			tuple = (value, base.GetBindingValueInternal(ref value, bindingName));
			break;
		}
		(string, bool) tuple2 = tuple;
		(value, _) = tuple2;
		return tuple2.Item2;
		[PublicizedFrom(EAccessModifier.Private)]
		string GetDurabilityColorValue()
		{
			Color32 v = Color.white;
			if (!result.IsEmpty())
			{
				v = QualityInfo.GetTierColor(result.itemValue.Quality);
			}
			return durabilityColorFormatter.Format(v);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetDurabilityFillValue()
		{
			if (result.itemValue == null)
			{
				return "0.0";
			}
			if (result.itemValue.MaxUseTimes == 0)
			{
				return "1";
			}
			return durabilityFillFormatter.Format(((float)result.itemValue.MaxUseTimes - result.itemValue.UseTimes) / (float)result.itemValue.MaxUseTimesUI);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetDurabilityJustifyValue()
		{
			if (resultItemClass == null || resultItemClass.ShowQualityBar)
			{
				return "center";
			}
			return "right";
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetDurabilityTextValue()
		{
			if (resultItemClass == null)
			{
				return string.Empty;
			}
			if (resultItemClass.ShowQualityBar)
			{
				if (result.itemValue.Quality <= 0)
				{
					return "-";
				}
				return durabilityTextFormatter.Format(result.itemValue.Quality);
			}
			if (resultItemClass.MaxCount == 1)
			{
				return string.Empty;
			}
			return durabilityTextFormatter.Format(result.count);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetHasDurabilityValue()
		{
			return (resultItemClass != null && resultItemClass.ShowQualityBar).ToString();
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetItemIconTintValue()
		{
			Color32 v = Color.white;
			if (resultItemClass != null)
			{
				v = resultItemClass.GetIconTint(result.itemValue);
			}
			return iconTintColorFormatter.Format(v);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetItemIconValue()
		{
			if (resultItemClass != null)
			{
				return result.itemValue?.GetPropertyOverride("CustomIcon", resultItemClass.GetIconName());
			}
			return string.Empty;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetItemStackColorValue(int itemIndex)
		{
			XUiC_RequiredItemStack xUiC_RequiredItemStack = ((itemIndex == 1) ? merge1 : merge2);
			Color color = ((xUiC_RequiredItemStack == null || xUiC_RequiredItemStack.ItemStack.IsEmpty()) ? Color.black : Color.white);
			return itemStackColorFormatter.Format(color);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetItemStackNameValue(int itemIndex)
		{
			ItemClass itemClass = ((itemIndex == 1) ? merge1 : merge2)?.ItemStack.itemValue.ItemClass;
			if (itemClass == null)
			{
				return Localization.Get("xuiCombineGridSelectItem");
			}
			return itemClass.GetLocalizedItemName();
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetItemStatTitleValue(int index)
		{
			if (resultItemClass == null || itemDisplayEntry == null || itemDisplayEntry.DisplayStats.Count <= index)
			{
				return string.Empty;
			}
			DisplayInfoEntry displayInfoEntry = itemDisplayEntry.DisplayStats[index];
			string text = displayInfoEntry.TitleOverride ?? UIDisplayInfoManager.Current.GetLocalizedName(displayInfoEntry.StatType);
			if (result.itemValue.GetStatPercent(displayInfoEntry.StatType, _onlyBoosted: true) != 1f)
			{
				text = "[FFAF0B]" + text;
			}
			return text;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetItemStatValue(int index)
		{
			if (resultItemClass == null || itemDisplayEntry == null || itemDisplayEntry.DisplayStats.Count <= index)
			{
				return string.Empty;
			}
			DisplayInfoEntry infoEntry = itemDisplayEntry.DisplayStats[index];
			return XUiM_ItemStack.GetStatItemValueTextWithCompareInfo(result.itemValue, ItemStack.Empty.itemValue, xui.playerUI.entityPlayer, infoEntry);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		string GetRemovedDurabilityFillValue()
		{
			if (result.IsEmpty())
			{
				return "1";
			}
			return removedDurabilityFillFormatter.Format(result.itemValue.MaxDurabilityModifier);
		}
	}
}
