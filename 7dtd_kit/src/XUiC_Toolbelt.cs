using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_Toolbelt : XUiC_ItemStackGrid
{
	public static string ID = "";

	[PublicizedFrom(EAccessModifier.Private)]
	public int currentHoldingIndex;

	[PublicizedFrom(EAccessModifier.Private)]
	public int lastActionSlot;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastActionRunning;

	[PublicizedFrom(EAccessModifier.Protected)]
	public float updateTime;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int CurrentPage
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.ToolBelt;
		}
	}

	public override void Init()
	{
		base.Init();
		ID = WindowGroup.Id;
		XUiController childById = GetChildById("btnToolbeltPrev");
		if (childById != null)
		{
			childById.OnPress += BtnToolbeltPrev_OnPress;
		}
		XUiController childById2 = GetChildById("btnToolbeltNext");
		if (childById2 != null)
		{
			childById2.OnPress += BtnToolbeltNext_OnPress;
		}
	}

	public override ItemStack[] GetSlots()
	{
		ItemStack[] toolbeltItemStacks = xui.PlayerInventory.GetToolbeltItemStacks();
		int num = itemControllers?.Length ?? toolbeltItemStacks.Length;
		int num2 = CurrentPage * num;
		ItemStack[] array = new ItemStack[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = ((num2 + i < toolbeltItemStacks.Length) ? toolbeltItemStacks[num2 + i] : ItemStack.Empty.Clone());
		}
		return array;
	}

	public override void Update(float _dt)
	{
		if (!XUi.IsGameRunning())
		{
			return;
		}
		Inventory toolbelt = xui.PlayerInventory.Toolbelt;
		if (currentHoldingIndex != toolbelt.GetFocusedItemIdx() && itemControllers.Length != 0)
		{
			if (TryAbsoluteToView(currentHoldingIndex, out var viewIdx))
			{
				itemControllers[viewIdx].IsHolding = false;
			}
			currentHoldingIndex = toolbelt.GetFocusedItemIdx();
			GoToPage(currentHoldingIndex / itemControllers.Length);
			if (TryAbsoluteToView(currentHoldingIndex, out var viewIdx2))
			{
				itemControllers[viewIdx2].IsHolding = true;
			}
		}
		if (Time.time > updateTime)
		{
			updateTime = Time.time + 0.5f;
			bool flag = toolbelt.IsHoldingItemActionRunning();
			if (lastActionRunning != flag)
			{
				currentHoldingIndex = toolbelt.holdingItemIdx;
				int holdingItemDataSlotNoBarehandFallback = toolbelt.holdingItemDataSlotNoBarehandFallback;
				if (holdingItemDataSlotNoBarehandFallback >= 0)
				{
					int viewIdx4;
					if (flag)
					{
						lastActionSlot = holdingItemDataSlotNoBarehandFallback;
						if (TryAbsoluteToView(holdingItemDataSlotNoBarehandFallback, out var viewIdx3))
						{
							itemControllers[viewIdx3].HiddenLock = true;
						}
					}
					else if (TryAbsoluteToView(lastActionSlot, out viewIdx4))
					{
						itemControllers[viewIdx4].HiddenLock = false;
					}
				}
				lastActionRunning = flag;
			}
			if (!GameManager.Instance.bCursorVisible)
			{
				ClearHoveredItems();
			}
		}
		UpdateQuickSwap();
		if (IsDirty)
		{
			RefreshBindings();
			IsDirty = false;
		}
		base.Update(_dt);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
		ItemStack[] toolbeltItemStacks = xui.PlayerInventory.GetToolbeltItemStacks();
		int num = CurrentPage * stackList.Length;
		for (int i = 0; i < stackList.Length && num + i < toolbeltItemStacks.Length; i++)
		{
			toolbeltItemStacks[num + i] = stackList[i];
		}
		xui.PlayerInventory.SetToolbeltItemStacks(toolbeltItemStacks);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetStacks(ItemStack[] stackList)
	{
		base.SetStacks(stackList);
		if (itemControllers != null)
		{
			int num = CurrentPage * itemControllers.Length;
			for (int i = 0; i < itemControllers.Length; i++)
			{
				itemControllers[i].SlotNumber = num + i;
			}
		}
	}

	public bool AddItemToCurrentPage(ItemStack itemStack)
	{
		int num = itemControllers?.Length ?? 0;
		if (num <= 0)
		{
			return false;
		}
		int _slot;
		return xui.PlayerInventory.Toolbelt.AddItem(itemStack, CurrentPage * num, num, out _slot);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryAbsoluteToView(int absIdx, out int viewIdx)
	{
		if (itemControllers == null || itemControllers.Length == 0)
		{
			viewIdx = -1;
			return false;
		}
		int num = CurrentPage * itemControllers.Length;
		viewIdx = absIdx - num;
		if (viewIdx >= 0)
		{
			return viewIdx < itemControllers.Length;
		}
		return false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryViewToAbsolute(int viewIdx, int page, out int absIdx)
	{
		if (itemControllers == null || viewIdx < 0 || viewIdx >= itemControllers.Length)
		{
			absIdx = -1;
			return false;
		}
		int num = page * itemControllers.Length;
		absIdx = viewIdx + num;
		return absIdx >= 0;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateQuickSwap()
	{
		int quickSwapSlot = xui.PlayerInventory.QuickSwapSlot;
		int num = CurrentPage * itemControllers.Length;
		for (int i = 0; i < itemControllers.Length; i++)
		{
			itemControllers[i].isQuickSwap = num + i == quickSwapSlot;
		}
	}

	public void GoToPage(int newPage, bool persistFocus = false)
	{
		if (newPage != CurrentPage && newPage >= 0 && newPage < ToolbeltConfig.CurrentConfig.PageCount)
		{
			if (TryAbsoluteToView(currentHoldingIndex, out var viewIdx))
			{
				itemControllers[viewIdx].IsHolding = false;
			}
			if (persistFocus && TryViewToAbsolute(viewIdx, newPage, out var absIdx))
			{
				currentHoldingIndex = absIdx;
				xui.PlayerInventory.Toolbelt.SetFocusedItemIdx(currentHoldingIndex);
				xui.PlayerInventory.Toolbelt.SetHoldingItemIdx(currentHoldingIndex);
			}
			CurrentPage = newPage;
			PlayerInventory_OnToolbeltItemsChanged();
			IsDirty = true;
			if (TryAbsoluteToView(currentHoldingIndex, out var viewIdx2))
			{
				itemControllers[viewIdx2].IsHolding = true;
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnToolbeltPrev_OnPress(XUiController _sender, int _mouseButton)
	{
		PrevPage();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnToolbeltNext_OnPress(XUiController _sender, int _mouseButton)
	{
		NextPage();
	}

	public void PrevPage()
	{
		if (ToolbeltConfig.CurrentConfig.PageCount > 0)
		{
			int newPage = (CurrentPage - 1 + ToolbeltConfig.CurrentConfig.PageCount) % ToolbeltConfig.CurrentConfig.PageCount;
			GoToPage(newPage, persistFocus: true);
		}
	}

	public void NextPage()
	{
		if (ToolbeltConfig.CurrentConfig.PageCount > 0)
		{
			int newPage = (CurrentPage + 1) % ToolbeltConfig.CurrentConfig.PageCount;
			GoToPage(newPage, persistFocus: true);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		xui.PlayerInventory.OnToolbeltItemsChanged += PlayerInventory_OnToolbeltItemsChanged;
		PlayerInventory_OnToolbeltItemsChanged();
		currentHoldingIndex = xui.PlayerInventory.Toolbelt.holdingItemIdx;
		if (TryAbsoluteToView(currentHoldingIndex, out var viewIdx))
		{
			itemControllers[viewIdx].IsHolding = true;
		}
		xui.playerUI.windowManager.Open(xui.DragAndDropWindow.WindowGroup, _bModal: false);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void PlayerInventory_OnToolbeltItemsChanged()
	{
		SetStacks(GetSlots());
		IsDirty = true;
	}

	public override void OnClose()
	{
		base.OnClose();
		xui.PlayerInventory.OnToolbeltItemsChanged -= PlayerInventory_OnToolbeltItemsChanged;
		xui.playerUI.windowManager.Close(xui.DragAndDropWindow?.WindowGroup);
		if (TryAbsoluteToView(currentHoldingIndex, out var viewIdx))
		{
			itemControllers[viewIdx].IsHolding = false;
		}
	}

	public int ResolveShortcutSlot(int key, bool shiftPressed)
	{
		if (key < 0)
		{
			return key;
		}
		int num = key;
		if (shiftPressed && ToolbeltConfig.CurrentConfig.BarsPerPage > 1)
		{
			num += ToolbeltConfig.CurrentConfig.SlotsPerBar;
		}
		return num + CurrentPage * ToolbeltConfig.CurrentConfig.BarsPerPage * ToolbeltConfig.CurrentConfig.SlotsPerBar;
	}

	public int WrapFocusWithinPage(int currentFocus, int direction)
	{
		int num = itemControllers?.Length ?? 0;
		if (num <= 0)
		{
			return currentFocus;
		}
		int num2 = CurrentPage * num;
		int num3 = num2 + num;
		int num4 = currentFocus + direction;
		if (num4 < num2)
		{
			num4 = num3 - 1;
		}
		else if (num4 >= num3)
		{
			num4 = num2;
		}
		return num4;
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public bool TryGetSlotControl(int slotIdx, out XUiC_ItemStack itemStack)
	{
		if (TryAbsoluteToView(slotIdx, out var viewIdx))
		{
			itemStack = itemControllers[viewIdx];
			return true;
		}
		itemStack = null;
		return false;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		switch (_bindingName)
		{
		case "beltslots":
			_value = ToolbeltConfig.CurrentConfig.SlotsPerBar.ToString();
			return true;
		case "beltCount":
			_value = ToolbeltConfig.CurrentConfig.BarsPerPage.ToString();
			return true;
		case "toolbeltpage":
			_value = CurrentPage + 1 + "/" + ToolbeltConfig.CurrentConfig.PageCount;
			return true;
		case "showpager":
			_value = (ToolbeltConfig.CurrentConfig.PageCount > 1).ToString();
			return true;
		default:
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
	}
}
