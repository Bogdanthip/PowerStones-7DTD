using UnityEngine.Scripting;

[Preserve]
public class XUiC_ItemPartStackGrid : XUiController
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
		XUiController[] childrenByType = GetChildrenByType<XUiC_ItemPartStack>();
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
			XUiC_ItemPartStack xUiC_ItemPartStack = (XUiC_ItemPartStack)itemControllers[i];
			if (i < itemValue.ModificationCount)
			{
				ItemValue modification = itemValue.GetModification(i);
				if (modification != null && modification.ItemClass is ItemClassModifier)
				{
					xUiC_ItemPartStack.SlotType = (modification.ItemClass as ItemClassModifier).Type.ToStringCached().ToLower();
				}
				xUiC_ItemPartStack.SlotChangedEvent -= HandleSlotChangedEvent;
				xUiC_ItemPartStack.ItemValue = ((modification != null) ? modification : ItemValue.None);
				xUiC_ItemPartStack.SlotChangedEvent += HandleSlotChangedEvent;
				xUiC_ItemPartStack.SlotNumber = i;
				xUiC_ItemPartStack.InfoWindow = childByType;
				xUiC_ItemPartStack.StackLocation = StackLocation;
				xUiC_ItemPartStack.ViewComponent.IsVisible = true;
			}
			else
			{
				xUiC_ItemPartStack.ViewComponent.IsVisible = false;
			}
		}
	}

	public void HandleSlotChangedEvent(int slotNumber, ItemStack stack)
	{
		XUiC_ItemPartStack xUiC_ItemPartStack = (XUiC_ItemPartStack)itemControllers[slotNumber];
		ItemValue itemValue = (xUiC_ItemPartStack.ItemStack.IsEmpty() ? ItemValue.None : xUiC_ItemPartStack.ItemStack.itemValue);
		if (itemValue.ItemClass != null && itemValue.ItemClass is ItemClassModifier itemClassModifier)
		{
			if (itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes) && CurrentItem.itemValue.CosmeticModCount > 0)
			{
				CurrentItem.itemValue.SetCosmeticMod(0, itemValue);
			}
			else
			{
				CurrentItem.itemValue.SetModification(slotNumber, itemValue);
			}
		}
		else
		{
			CurrentItem.itemValue.SetModification(slotNumber, itemValue);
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
