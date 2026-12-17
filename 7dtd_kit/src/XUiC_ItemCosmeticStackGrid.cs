using UnityEngine.Scripting;

[Preserve]
public class XUiC_ItemCosmeticStackGrid : XUiController
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public int curPageIdx;

	[PublicizedFrom(EAccessModifier.Protected)]
	public int numPages;

	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController[] itemControllers;

	[PublicizedFrom(EAccessModifier.Protected)]
	public ItemStack[] items;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack currentItem;

	public virtual XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Backpack;
		}
	}

	public ItemStack CurrentItem
	{
		get
		{
			return currentItem;
		}
		set
		{
			currentItem = value;
			SetParts();
		}
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public XUiC_AssembleWindow AssembleWindow { get; set; }

	public override void Init()
	{
		base.Init();
		XUiController[] childrenByType = GetChildrenByType<XUiC_ItemCosmeticStack>();
		itemControllers = childrenByType;
		IsDirty = false;
	}

	public override void Update(float _dt)
	{
		if (!(GameManager.Instance == null) || GameManager.Instance.World != null)
		{
			base.Update(_dt);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void SetParts()
	{
		ItemValue itemValue = currentItem.itemValue;
		XUiC_ItemInfoWindow childByType = xui.GetChildByType<XUiC_ItemInfoWindow>();
		for (int i = 0; i < itemControllers.Length; i++)
		{
			XUiC_ItemCosmeticStack xUiC_ItemCosmeticStack = (XUiC_ItemCosmeticStack)itemControllers[i];
			if (i < itemValue.CosmeticModCount)
			{
				ItemValue cosmeticMod = itemValue.GetCosmeticMod(i);
				if (cosmeticMod != null && cosmeticMod.ItemClass is ItemClassModifier)
				{
					xUiC_ItemCosmeticStack.SlotType = (cosmeticMod.ItemClass as ItemClassModifier).Type.ToStringCached().ToLower();
				}
				xUiC_ItemCosmeticStack.SlotChangedEvent -= HandleSlotChangedEvent;
				xUiC_ItemCosmeticStack.ItemValue = ((cosmeticMod != null) ? cosmeticMod : ItemValue.None);
				xUiC_ItemCosmeticStack.SlotChangedEvent += HandleSlotChangedEvent;
				xUiC_ItemCosmeticStack.SlotNumber = i;
				xUiC_ItemCosmeticStack.InfoWindow = childByType;
				xUiC_ItemCosmeticStack.StackLocation = StackLocation;
				xUiC_ItemCosmeticStack.ViewComponent.IsVisible = true;
			}
			else
			{
				xUiC_ItemCosmeticStack.ViewComponent.IsVisible = false;
			}
		}
	}

	public void HandleSlotChangedEvent(int slotNumber, ItemStack stack)
	{
		XUiC_ItemCosmeticStack xUiC_ItemCosmeticStack = (XUiC_ItemCosmeticStack)itemControllers[slotNumber];
		ItemValue itemValue = (xUiC_ItemCosmeticStack.ItemStack.IsEmpty() ? ItemValue.None : xUiC_ItemCosmeticStack.ItemStack.itemValue);
		if (itemValue.ItemClass != null && itemValue.ItemClass is ItemClassModifier itemClassModifier)
		{
			if (!itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes) && CurrentItem.itemValue.ModificationCount > 0)
			{
				for (int i = 0; i < CurrentItem.itemValue.ModificationCount; i++)
				{
					ItemValue modification = CurrentItem.itemValue.GetModification(i);
					if (modification == null || modification.IsEmpty())
					{
						CurrentItem.itemValue.SetModification(i, itemValue);
						break;
					}
				}
			}
			else
			{
				CurrentItem.itemValue.SetCosmeticMod(slotNumber, itemValue);
			}
		}
		else
		{
			CurrentItem.itemValue.SetCosmeticMod(slotNumber, itemValue);
		}
		AssembleWindow.ItemStack = CurrentItem;
		AssembleWindow.OnChanged();
		xui.AssembleItem.RefreshAssembleItem();
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateBackend(ItemStack[] stackList)
	{
	}

	public override void OnOpen()
	{
		if (ViewComponent != null && !ViewComponent.IsVisible)
		{
			ViewComponent.IsVisible = true;
		}
		IsDirty = true;
	}

	public override void OnClose()
	{
		if (ViewComponent != null && ViewComponent.IsVisible)
		{
			ViewComponent.IsVisible = false;
		}
	}
}
