using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_ItemStackSlot : XUiC_SelectableEntry, IItemStackController
{
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ItemStackSlotGrid grid;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterInt itemcountFormatter = new CachedStringFormatterInt();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Color32 selectColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Color32 highlightColor = new Color32(222, 206, 163, byte.MaxValue);

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Color32 backgroundColor = new Color32(96, 96, 96, byte.MaxValue);

	[PublicizedFrom(EAccessModifier.Private)]
	public const int PickupSnapDistance = 4;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOver;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastClicked;

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 startMousePos;

	public XUiC_ItemStackSlotGrid Grid => grid;

	public ItemStackGrid Source => grid.Source;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int Index
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool PrefixId
	{
		get;
		[PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	public ItemStack ItemStack
	{
		get
		{
			if (Source == null)
			{
				return ItemStack.Empty;
			}
			return Source[Index];
		}
	}

	ItemStack IItemStackController.ItemStack
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ItemStack;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			Source?.SetItem(Index, value);
		}
	}

	public int SlotNumber => Index;

	public XUiC_ItemStack.StackLocationTypes StackLocation
	{
		get
		{
			if (Source == null)
			{
				return XUiC_ItemStack.StackLocationTypes.None;
			}
			return Source.StackLocation;
		}
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ItemInfoWindow InfoWindow { get; set; }

	XUi IItemStackController.xui
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return xui;
		}
	}

	XUiController IItemStackController.Controller
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this;
		}
	}

	[XuiXmlBinding("itemicon")]
	public string ItemIcon => itemIcon(ItemStack);

	[XuiXmlBinding("iconcolor")]
	public Color IconColor => iconColor(ItemStack);

	[XuiXmlBinding("showicon")]
	public bool ShowIcon => itemIcon(ItemStack) != "";

	[XuiXmlBinding("tooltip")]
	public string Tooltip => itemName(ItemStack, PrefixId);

	[XuiXmlBinding("itemcount")]
	public string ItemCount => itemCount(ItemStack, showDurability(ItemStack));

	[XuiXmlBinding("hasdurability")]
	public bool HasDurability => showDurability(ItemStack);

	[XuiXmlBinding("haspermadurability")]
	public bool HasPermaDurability => hasPermaDurability(ItemStack, showDurability(ItemStack));

	[XuiXmlBinding("durabilitycolor")]
	public Color DurabilityColor => durabilityColor(ItemStack);

	[XuiXmlBinding("durabilityfill")]
	public float DurabilityFill => durabilityFill(ItemStack);

	[XuiXmlBinding("removeddurabilityfill")]
	public float RemovedDurabilityFill => removedDurabilityFill(ItemStack);

	[XuiXmlBinding("itemtypeicon")]
	public string ItemTypeIcon => itemTypeIcon(ItemStack, xui.playerUI.entityPlayer);

	[XuiXmlBinding("hasitemtypeicon")]
	public bool HasItemTypeIcon => hasItemTypeIcon(ItemStack);

	[XuiXmlBinding("itemtypeicontint")]
	public Color ItemTypeIconTint => XUiBindingHelper.GetItemTypeIconTintColor(xui, ItemStack);

	[XuiXmlBinding("userlockedslot")]
	public bool UserLockedSlot
	{
		get
		{
			if (Source != null)
			{
				return Source.IsLocked(Index);
			}
			return false;
		}
	}

	[XuiXmlBinding("isfavorite")]
	public bool IsFavorite => false;

	[XuiXmlBinding("isQuickSwap")]
	public bool IsQuickSwap => false;

	[XuiXmlBinding("islocked")]
	public bool IsLocked => false;

	[XuiXmlBinding("ishovered")]
	public bool IsHovered => false;

	[XuiXmlBinding("selectionbordercolor")]
	public Color SelectionBorderColor => borderColor();

	[XuiXmlBinding("backgroundcolor")]
	public Color BackgroundColor => backgroundColor;

	[XuiXmlBinding("locktypeicon")]
	public string LockTypeIcon => "";

	[XuiXmlBinding("isassemblelocked")]
	public bool IsAssembleLocked => false;

	[XuiXmlBinding("stacklockicon")]
	public string StackLockIcon => "";

	[XuiXmlBinding("stacklockcolor")]
	public Color StackLockColor => Color.white;

	public void ForceRefreshItemStack()
	{
		IsDirty = true;
	}

	public void HandleMoveToPreferredLocation()
	{
		grid?.MoveToPreferred(Index);
	}

	public void Bind(XUiC_ItemStackSlotGrid _grid, int _index)
	{
		grid = _grid;
		Index = _index;
		IsDirty = true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 borderColor()
	{
		if (IsSelected)
		{
			return selectColor;
		}
		if (isOver)
		{
			return highlightColor;
		}
		return backgroundColor;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public string itemIcon(ItemStack _stack)
	{
		if (_stack.IsEmpty())
		{
			return "";
		}
		ItemClass itemClassOrMissing = _stack.itemValue.ItemClassOrMissing;
		Block block = (itemClassOrMissing as ItemClassBlock)?.GetBlock();
		if (block == null)
		{
			return _stack.itemValue.GetPropertyOverride(ItemClass.PropCustomIcon, itemClassOrMissing.GetIconName());
		}
		if (!block.SelectAlternates)
		{
			return _stack.itemValue.GetPropertyOverride(ItemClass.PropCustomIcon, itemClassOrMissing.GetIconName());
		}
		return block.GetAltBlockValue(_stack.itemValue.Meta).Block.GetIconName();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public Color iconColor(ItemStack _stack)
	{
		return (_stack.itemValue?.ItemClassOrMissing)?.GetIconTint(_stack.itemValue) ?? new Color(1f, 1f, 1f, 0f);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public string itemName(ItemStack _stack, bool _prefixId)
	{
		if (_stack.IsEmpty())
		{
			return "";
		}
		ItemClass itemClassOrMissing = _stack.itemValue.ItemClassOrMissing;
		string text = itemClassOrMissing.GetLocalizedItemName();
		if (itemClassOrMissing.IsBlock())
		{
			text = Block.list[_stack.itemValue.type].GetLocalizedBlockName(_stack.itemValue);
		}
		if (!_prefixId)
		{
			return text;
		}
		int itemOrBlockId = _stack.itemValue.GetItemOrBlockId();
		return $"{text}\n({itemOrBlockId}) {itemClassOrMissing.Name}";
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool showDurability(ItemStack _stack)
	{
		return _stack?.itemValue?.ItemClass?.ShowQualityBar == true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public string itemCount(ItemStack _stack, bool _showDurability)
	{
		if (_stack.IsEmpty())
		{
			return "";
		}
		if (_showDurability)
		{
			if (_stack.itemValue.Quality <= 0)
			{
				if (!_stack.itemValue.IsMod)
				{
					return "";
				}
				return "*";
			}
			return itemcountFormatter.Format(_stack.itemValue.Quality);
		}
		if (_stack.itemValue.ItemClassOrMissing.MaxCount != 1)
		{
			return itemcountFormatter.Format(_stack.count);
		}
		return "";
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasPermaDurability(ItemStack _stack, bool _showDurability)
	{
		if (!_showDurability || _stack?.itemValue == null || !EntityPlayerLocal.PermaDegrationOn)
		{
			return false;
		}
		return _stack.itemValue.MaxDurabilityModifier < 1f;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public Color durabilityColor(ItemStack _stack)
	{
		return QualityInfo.GetQualityColor(_stack?.itemValue.Quality ?? 0);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public float durabilityFill(ItemStack _stack)
	{
		if (_stack?.itemValue != null)
		{
			return ((_stack.itemValue.MaxUseTimes == 0) ? 1f : ((float)_stack.itemValue.MaxUseTimes - _stack.itemValue.UseTimes)) / (float)_stack.itemValue.MaxUseTimesUI;
		}
		return 0f;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public float removedDurabilityFill(ItemStack _stack)
	{
		if (_stack?.itemValue == null)
		{
			return 1f;
		}
		return _stack.itemValue.MaxDurabilityModifier;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public string itemTypeIcon(ItemStack _stack, EntityPlayerLocal _player)
	{
		if (_stack.IsEmpty())
		{
			return "";
		}
		ItemClass itemClassOrMissing = _stack.itemValue.ItemClassOrMissing;
		if (itemClassOrMissing == null)
		{
			return "";
		}
		if (itemClassOrMissing.IsBlock() && _stack.itemValue.TextureFullArray.IsDefault)
		{
			return Block.list[_stack.itemValue.type].ItemTypeIcon;
		}
		if (itemClassOrMissing.AltItemTypeIcon != null && itemClassOrMissing.Unlocks != "" && XUiM_ItemStack.CheckKnown(_player, itemClassOrMissing, _stack.itemValue))
		{
			return itemClassOrMissing.AltItemTypeIcon;
		}
		return itemClassOrMissing.ItemTypeIcon;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasItemTypeIcon(ItemStack _stack)
	{
		if (_stack.IsEmpty())
		{
			return false;
		}
		ItemClass itemClassOrMissing = _stack.itemValue.ItemClassOrMissing;
		if (itemClassOrMissing == null)
		{
			return false;
		}
		if (!itemClassOrMissing.IsBlock())
		{
			return itemClassOrMissing.ItemTypeIcon != "";
		}
		return Block.list[_stack.itemValue.type].ItemTypeIcon != "";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		isOver = _isOver;
		IsDirty = true;
		base.OnHovered(_isOver);
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (WindowGroup.isShowing && isOver && ViewComponent.UiTransformIsHovered && ViewComponent.EventOnPress)
		{
			CursorControllerAbs cursorController = xui.playerUI.CursorController;
			if (InputUtils.ShiftKeyPressed)
			{
				if (cursorController.GetMouseButtonUp(UICamera.MouseButton.LeftButton))
				{
					grid.MoveToPreferred(Index);
				}
				lastClicked = false;
				handleDirtyUpdateDefault();
				return;
			}
			ItemStack currentStack = xui.DragAndDropWindow.CurrentStack;
			if (cursorController.GetMouseButton(UICamera.MouseButton.LeftButton))
			{
				Vector3 vector = cursorController.GetScreenPosition();
				if (currentStack.IsEmpty() && !ItemStack.IsEmpty())
				{
					if (!lastClicked)
					{
						startMousePos = vector;
					}
					else if ((vector - startMousePos).magnitude > 4f)
					{
						grid.OnCellSelected(Index);
					}
				}
				if (cursorController.GetMouseButtonDown(UICamera.MouseButton.LeftButton))
				{
					lastClicked = true;
				}
			}
			else if (cursorController.GetMouseButtonUp(UICamera.MouseButton.LeftButton))
			{
				if (!currentStack.IsEmpty() && lastClicked)
				{
					grid.OnCellSelected(Index);
				}
				lastClicked = false;
				IsSelected = false;
			}
			else
			{
				lastClicked = false;
			}
		}
		else
		{
			lastClicked = false;
		}
		handleDirtyUpdateDefault();
	}
}
