using GUI_2;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_Backpack : XUiC_ItemStackGrid
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool wasHoldingItem;

	[PublicizedFrom(EAccessModifier.Private)]
	public int maxSlotCount;

	[PublicizedFrom(EAccessModifier.Private)]
	public int backpackSlots;

	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Backpack;
		}
	}

	[XuiXmlBinding("container_slots")]
	public int BackpackSlots
	{
		get
		{
			return backpackSlots;
		}
		set
		{
			if (backpackSlots != value)
			{
				backpackSlots = value;
				RefreshBackpackSlots();
			}
		}
	}

	public void RefreshBackpackSlots()
	{
		SetStacks(GetSlots());
		IsDirty = true;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public void PlayerInventory_OnBackpackItemsChanged()
	{
		RefreshBackpackSlots();
		updateSearch();
	}

	public override ItemStack[] GetSlots()
	{
		return xui.PlayerInventory.GetBackpackItemStacks();
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override ItemStack[] getUISlots()
	{
		ItemStack[] array = new ItemStack[BackpackSlots];
		for (int i = 0; i < BackpackSlots; i++)
		{
			array[i] = ((i < itemControllers.Length) ? itemControllers[i].ItemStack.Clone() : ItemStack.Empty);
		}
		return array;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
		xui.PlayerInventory.SetBackpackItemStacks(stackList);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		wasHoldingItem = !xui.DragAndDropWindow.CurrentStack.IsEmpty();
		UpdateCallouts(wasHoldingItem);
		xui.CalloutWindow.EnableCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu);
		if (EffectManager.GetValue(PassiveEffects.ShuffledBackpack, null, 0f, xui.playerUI.entityPlayer) > 0f)
		{
			ItemStack[] slots = GetSlots();
			GameRandom rand = xui.playerUI.entityPlayer.rand;
			for (int i = 0; i < slots.Length * 2; i++)
			{
				int num = rand.RandomRange(slots.Length);
				int num2 = rand.RandomRange(slots.Length);
				if (!itemControllers[num].StackLock && !itemControllers[num2].StackLock)
				{
					ItemStack itemStack = slots[num];
					slots[num] = slots[num2];
					slots[num2] = itemStack;
				}
			}
			SetStacks(slots);
		}
		else
		{
			SetStacks(GetSlots());
		}
		xui.PlayerInventory.OnBackpackItemsChanged += PlayerInventory_OnBackpackItemsChanged;
	}

	public override void OnClose()
	{
		base.OnClose();
		xui.CalloutWindow.DisableCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu);
		xui.PlayerInventory.OnBackpackItemsChanged -= PlayerInventory_OnBackpackItemsChanged;
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		xui.playerUI.entityPlayer.AimingGun = false;
		if (ViewComponent.IsVisible)
		{
			bool flag = !xui.DragAndDropWindow.CurrentStack.IsEmpty();
			if (flag != wasHoldingItem)
			{
				wasHoldingItem = flag;
				UpdateCallouts(flag);
			}
		}
		if (maxSlotCount != xui.playerUI.entityPlayer.CarryCapacity)
		{
			RefreshBackpackSlots();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateCallouts(bool _holdingItem)
	{
		string action = string.Format(Localization.Get("igcoItemActions"), InControlExtensions.GetBlankDPadSourceString());
		XUiC_GamepadCalloutWindow calloutWindow = xui.CalloutWindow;
		if (calloutWindow != null)
		{
			calloutWindow.ClearCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu);
			if (!_holdingItem)
			{
				calloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonNorth, "igcoInspect", XUiC_GamepadCalloutWindow.CalloutType.Menu);
				calloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonNorth, action, XUiC_GamepadCalloutWindow.CalloutType.Menu);
				calloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonSouth, "igcoSelect", XUiC_GamepadCalloutWindow.CalloutType.Menu);
			}
			calloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonEast, "igcoExit", XUiC_GamepadCalloutWindow.CalloutType.Menu);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetStacks(ItemStack[] stackList)
	{
		if (stackList != null)
		{
			maxSlotCount = xui.playerUI.entityPlayer.CarryCapacity;
			BackpackSlots = xui.PlayerInventory.Backpack.SlotCount;
			if (BackpackSlots > itemControllers.Length)
			{
				Log.Warning($"[XUi] Current backpack size ({BackpackSlots}) exceeds backpack window's stack slot count ({itemControllers.Length})");
			}
			XUiC_ItemInfoWindow childByType = xui.GetChildByType<XUiC_ItemInfoWindow>();
			for (int i = 0; i < itemControllers.Length; i++)
			{
				XUiC_ItemStack obj = itemControllers[i];
				obj.SlotChangedEvent -= handleSlotChangedDelegate;
				obj.ItemStack = ((i < stackList.Length) ? stackList[i].Clone() : ItemStack.Empty);
				obj.SlotChangedEvent += handleSlotChangedDelegate;
				obj.SlotNumber = i;
				obj.InfoWindow = childByType;
				obj.StackLocation = StackLocation;
				obj.AttributeLock = i >= maxSlotCount;
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void dropItemToGrid(ItemStack _dropStack)
	{
		base.dropItemToGrid(_dropStack);
		if (xui.PlayerInventory.AddItemToBackpack(_dropStack))
		{
			_dropStack.count = 0;
		}
	}
}
