using Audio;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_DragAndDropWindow : XUiController
{
	public XUiC_ItemStack ItemStackControl;

	[PublicizedFrom(EAccessModifier.Private)]
	public AudioClip placeSound;

	public Vector2i PositionOffset = new Vector2i(0, 0);

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ItemStackGrid grid = ItemStackGrid.Create(new Vector2i(1, 1), XUiC_ItemStack.StackLocationTypes.None, _hasLocks: false, _hasPreferences: false, null);

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack lastItemStack = new ItemStack(new ItemValue(0), 0);

	public bool InMenu;

	public XUiC_ItemStack.StackLocationTypes PickUpType;

	public EntityPlayerLocal entityPlayer
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return xui?.playerUI?.entityPlayer;
		}
	}

	public ItemStack CurrentStack => grid[0].Clone();

	public ItemStack LastStack => lastItemStack;

	[PublicizedFrom(EAccessModifier.Internal)]
	public void DropCurrentItem()
	{
		xui.PlayerInventory.DropItem(CurrentStack);
		SetCurrentStack(ItemStack.Empty);
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public void DropCurrentItem(int _count)
	{
		if (_count < CurrentStack.count)
		{
			ItemStack currentStack = CurrentStack;
			currentStack.count = _count;
			grid.ChangeCount(0, -_count);
			xui.PlayerInventory.DropItem(currentStack);
		}
		else
		{
			DropCurrentItem();
		}
	}

	public bool IsEmpty()
	{
		return grid[0].IsEmpty();
	}

	public void SetCurrentStack(ItemStack stack, bool playPickupSound = true)
	{
		lastItemStack = CurrentStack;
		grid.SetItem(0, stack);
		if (!IsEmpty() & playPickupSound)
		{
			ItemStackControl.PlayPickupSound();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void onStackChanged(int _index)
	{
		ItemStackControl.ItemStack = CurrentStack;
		if (entityPlayer != null)
		{
			entityPlayer.DragAndDropItem = CurrentStack;
			RefreshBindings();
		}
	}

	public override void Init()
	{
		base.Init();
		ItemStackControl = GetChildByType<XUiC_ItemStack>();
		ItemStackControl.IsDragAndDrop = true;
		ItemStackControl.ItemStack = ItemStack.Empty;
		grid.SlotChanged += onStackChanged;
		xui.DragAndDropWindow = this;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		grid.SlotChanged -= onStackChanged;
		xui.DragAndDropWindow = null;
	}

	public override void Update(float _dt)
	{
		if (!InMenu)
		{
			PlaceItemBackInInventory();
		}
		if (!IsEmpty())
		{
			ViewComponent.Position = xui.GetMouseXUiPosition() + PositionOffset;
		}
		RefreshBindings();
		base.Update(_dt);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (entityPlayer != null)
		{
			ItemStack dragAndDropItem = entityPlayer.DragAndDropItem;
			if (dragAndDropItem != null && !dragAndDropItem.IsEmpty())
			{
				SetCurrentStack(entityPlayer.DragAndDropItem);
				PlaceItemBackInInventory();
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		PlaceItemBackInInventory();
	}

	public void PlaceItemBackInInventory()
	{
		if (!IsEmpty())
		{
			if (xui.PlayerInventory.AddItem(CurrentStack))
			{
				Manager.PlayXUiSound(placeSound, 0.75f);
				SetCurrentStack(ItemStack.Empty);
			}
			else
			{
				xui.PlayerInventory.DropItem(CurrentStack);
				SetCurrentStack(ItemStack.Empty);
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "hasItemStack")
		{
			_value = (!IsEmpty()).ToString();
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}

	public override bool ParseAttribute(string _name, string _value)
	{
		if (!(_name == "position_offset"))
		{
			if (_name == "place_sound")
			{
				xui.LoadData(_value, [PublicizedFrom(EAccessModifier.Private)] (AudioClip _o) =>
				{
					placeSound = _o;
				});
				return true;
			}
			return base.ParseAttribute(_name, _value);
		}
		PositionOffset = StringParsers.ParseVector2i(_value);
		return true;
	}
}
