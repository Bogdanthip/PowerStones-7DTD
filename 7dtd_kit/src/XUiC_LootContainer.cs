using UnityEngine.Scripting;

[Preserve]
public class XUiC_LootContainer : XUiC_ItemStackGrid, ITileEntityChangedListener
{
	[PublicizedFrom(EAccessModifier.Private)]
	public TEFeatureStorage localTileEntity;

	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Grid grid;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public Vector2i GridCellSize
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] _stackList)
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetStacks(ItemStack[] _stackList)
	{
	}

	public void SetSlots(TEFeatureStorage _lootContainer)
	{
		localTileEntity = _lootContainer;
		XUiC_ItemInfoWindow childByType = xui.GetChildByType<XUiC_ItemInfoWindow>();
		grid.Columns = _lootContainer.ItemGrid.ContainerSize.x;
		grid.Rows = _lootContainer.ItemGrid.ContainerSize.y;
		int length = localTileEntity.ItemGrid.Length;
		for (int i = 0; i < itemControllers.Length; i++)
		{
			XUiC_ItemStack xUiC_ItemStack = itemControllers[i];
			xUiC_ItemStack.InfoWindow = childByType;
			xUiC_ItemStack.SlotNumber = i;
			xUiC_ItemStack.SlotChangedEvent -= HandleLootSlotChangedEvent;
			xUiC_ItemStack.InfoWindow = childByType;
			xUiC_ItemStack.StackLocation = XUiC_ItemStack.StackLocationTypes.LootContainer;
			if (i < length)
			{
				xUiC_ItemStack.ForceSetItemStack(localTileEntity.ItemGrid[i].Clone());
				xUiC_ItemStack.SlotChangedEvent += HandleLootSlotChangedEvent;
			}
			else
			{
				xUiC_ItemStack.ItemStack = ItemStack.Empty;
			}
		}
		windowGroup.Controller.SetAllChildrenDirty();
	}

	public override void Init()
	{
		base.Init();
		GridCellSize = new Vector2i(grid.CellWidth, grid.CellHeight);
	}

	public void HandleLootSlotChangedEvent(int _slotNumber, ItemStack _stack)
	{
		localTileEntity.UpdateSlot(_slotNumber, _stack);
		localTileEntity.SetModified();
		updateSearch();
	}

	public void OnTileEntityChanged(ITileEntity _te)
	{
		ItemStackGrid itemGrid = localTileEntity.ItemGrid;
		for (int i = 0; i < itemGrid.Length; i++)
		{
			XUiC_ItemStack obj = itemControllers[i];
			obj.SlotChangedEvent -= HandleLootSlotChangedEvent;
			obj.ItemStack = itemGrid[i];
			obj.SlotChangedEvent += HandleLootSlotChangedEvent;
		}
		updateSearch();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (!localTileEntity.listeners.Contains(this))
		{
			localTileEntity.listeners.Add(this);
		}
		xui.LootContainer = localTileEntity;
		localTileEntity.Destroyed += LocalTileEntity_Destroyed;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void LocalTileEntity_Destroyed(ITileEntity _te)
	{
		if (GameManager.Instance != null)
		{
			if (_te == localTileEntity)
			{
				xui.playerUI.windowManager.Close(XUiC_LootWindowGroup.ID);
			}
			else
			{
				_te.Destroyed -= LocalTileEntity_Destroyed;
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		xui.LootContainer = null;
		if (localTileEntity != null)
		{
			localTileEntity.Destroyed -= LocalTileEntity_Destroyed;
			if (localTileEntity.listeners.Contains(this))
			{
				localTileEntity.listeners.Remove(this);
			}
			QuestEventManager.Current.ClosedContainer(localTileEntity.ToWorldPos(), localTileEntity);
			localTileEntity = null;
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void dropItemToGrid(ItemStack _dropStack)
	{
		base.dropItemToGrid(_dropStack);
		if (XUiM_LootContainer.AddItem(_dropStack, xui))
		{
			_dropStack.count = 0;
		}
	}
}
