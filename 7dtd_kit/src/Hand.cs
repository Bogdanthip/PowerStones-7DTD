using System;
using System.Collections;
using Audio;
using UnityEngine;

public sealed class Hand
{
	public enum HoldingMode
	{
		Current,
		Bare,
		Transient
	}

	public static readonly FastTags<TagGroup.Global> IgnoreWhenHeld = FastTags<TagGroup.Global>.Parse("clothing,armor");

	[PublicizedFrom(EAccessModifier.Private)]
	public const float cHolsterTime = 0.2f;

	[PublicizedFrom(EAccessModifier.Private)]
	public const float cQuickSwapSettleTime = 0.3f;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly EntityAlive entity;

	[PublicizedFrom(EAccessModifier.Private)]
	public Inventory toolbelt;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemInventoryData[] slotDatas;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemInventoryData bareHandData;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemInventoryData transientData;

	[PublicizedFrom(EAccessModifier.Private)]
	public HoldingMode mode;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue previousHeldItemValue;

	[PublicizedFrom(EAccessModifier.Private)]
	public int previousHeldItemSlotIdx = -1;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue quickSwapItemValue;

	[PublicizedFrom(EAccessModifier.Private)]
	public int quickSwapSlotIdx = -1;

	public bool WaitForSecondaryRelease;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool isSwitching;

	[PublicizedFrom(EAccessModifier.Private)]
	public Coroutine switchingCoroutine;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemInventoryData equipped;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemInventoryData holstering;

	public ItemInventoryData Held
	{
		get
		{
			ItemInventoryData itemInventoryData = bareHandData;
			if (mode == HoldingMode.Transient && transientData.HasItem)
			{
				itemInventoryData = transientData;
			}
			else if (mode == HoldingMode.Current && toolbelt != null)
			{
				ItemInventoryData itemInventoryData2 = slotDatas[toolbelt.SelectedSlot];
				if (itemInventoryData2.item != null)
				{
					itemInventoryData = itemInventoryData2;
				}
			}
			itemInventoryData.EnsureActionData();
			return itemInventoryData;
		}
	}

	public ItemClass Item => Held.item;

	public ItemValue ItemValue => Held.itemValue;

	public ItemStack Stack => Held.itemStack;

	public int Count => Held.itemStack.count;

	public bool IsBusy
	{
		get
		{
			if (!isSwitching && mode != HoldingMode.Transient)
			{
				if (Item != null)
				{
					return Item.IsActionRunning(Held);
				}
				return false;
			}
			return true;
		}
	}

	public bool IsSwitching => isSwitching;

	public bool IsHolstered => mode == HoldingMode.Bare;

	public ItemValue BareHandItemValue => bareHandData.itemValue;

	public ItemClass BareHandItem => bareHandData.item;

	public int DataSlotNoBarehandFallback => Held.slotIdx;

	public Transform ModelTransform
	{
		get
		{
			if (equipped != null)
			{
				return equipped.model;
			}
			if (holstering != null)
			{
				return holstering.model;
			}
			return null;
		}
	}

	public Hand(EntityAlive _entity)
	{
		entity = _entity;
		bareHandData = ItemInventoryData.Create(_entity, null, -1);
		transientData = ItemInventoryData.Create(_entity, null, -1);
	}

	public void BindToolbelt(Inventory _toolbelt)
	{
		if (slotDatas == null)
		{
			_toolbelt.ItemGrid.SlotChanged += OnSlotChanged;
			slotDatas = new ItemInventoryData[_toolbelt.Length];
			for (int i = 0; i < slotDatas.Length; i++)
			{
				slotDatas[i] = ItemInventoryData.Create(entity, null, i);
			}
		}
		toolbelt = _toolbelt;
		for (int j = 0; j < slotDatas.Length; j++)
		{
			slotDatas[j].SetStack(toolbelt.ItemGrid[j]);
			slotDatas[j].Rebuild();
		}
	}

	public void Cleanup()
	{
		if (switchingCoroutine != null)
		{
			GameManager.Instance.StopCoroutine(switchingCoroutine);
			switchingCoroutine = null;
		}
		if (toolbelt != null)
		{
			toolbelt.ItemGrid.SlotChanged -= OnSlotChanged;
		}
		int num = 0;
		while (slotDatas != null && num < slotDatas.Length)
		{
			slotDatas[num].Teardown();
			num++;
		}
		bareHandData.Teardown();
		transientData.Teardown();
		holstering = null;
		mode = HoldingMode.Current;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnSlotChanged(int _idx)
	{
		slotDatas[_idx].Rebuild();
		Reconcile();
	}

	public ItemInventoryData GetSlotData(int _idx)
	{
		if (slotDatas[_idx].item == null)
		{
			return null;
		}
		return slotDatas[_idx];
	}

	public void SelectSlot(int _slot, bool _applyHolsterTime)
	{
		ItemInventoryData itemInventoryData = slotDatas[_slot];
		ItemClass item = Item;
		if (entity != null && entity.emodel != null && entity.emodel.avatarController != null)
		{
			entity.emodel.avatarController.TriggerEvent(AvatarController.itemHasChangedTriggerHash);
		}
		for (int i = 0; i < item.Actions.Length; i++)
		{
			if (item.Actions[i] is ItemActionAttack)
			{
				Manager.BroadcastStop(entity.entityId, item.Actions[i].GetSoundStart());
			}
		}
		if (equipped == itemInventoryData)
		{
			item.OnHoldingReset(itemInventoryData);
		}
		toolbelt.SetSelectedSlot(_slot);
		SelectHoldingMode(HoldingMode.Current, _applyHolsterTime ? 0.2f : 0f);
	}

	public void SelectHoldingMode(HoldingMode _mode, float _holsterTime = 0f)
	{
		ItemClass outgoing = equipped?.PhysicalItemValue?.ItemClass ?? Item;
		isSwitching = true;
		CancelAnimatorActions();
		mode = _mode;
		ItemInventoryData held = Held;
		if (equipped != null && (equipped != held || held.NeedsRebuild))
		{
			Unequip();
		}
		if (mode != HoldingMode.Transient && (transientData.HasItem || transientData.NeedsRebuild))
		{
			transientData.SetStack(null);
			transientData.Rebuild();
		}
		held.Rebuild();
		if (entity.isEntityRemote)
		{
			CompleteTransition();
			return;
		}
		if (switchingCoroutine != null)
		{
			GameManager.Instance.StopCoroutine(switchingCoroutine);
		}
		switchingCoroutine = GameManager.Instance.StartCoroutine(TransitionRoutine(outgoing, _holsterTime));
	}

	public void SetBareHandItem(ItemValue _itemValue)
	{
		bareHandData.SetStack(new ItemStack(_itemValue, 0));
		bareHandData.Rebuild();
		if (equipped == bareHandData)
		{
			Reconcile();
		}
	}

	public bool UsingBareHand()
	{
		return Held == bareHandData;
	}

	public IEnumerator SimulateActionExecution(int _actionIdx, ItemStackGrid _sourceGrid, int _sourceIdx)
	{
		while (mode == HoldingMode.Transient)
		{
			yield return null;
		}
		ItemStack itemStack = _sourceGrid[_sourceIdx];
		if (Item == null || itemStack.IsEmpty())
		{
			yield break;
		}
		transientData.SetStack(itemStack);
		SelectHoldingMode(HoldingMode.Transient, 0.2f);
		Action<int> onSourceSlotChanged = [PublicizedFrom(EAccessModifier.Internal)] (int _changedIdx) =>
		{
			if (_changedIdx == _sourceIdx)
			{
				Reconcile();
			}
		};
		_sourceGrid.SlotChanged += onSourceSlotChanged;
		try
		{
			yield return new WaitForSeconds(0.2f);
			while (isSwitching)
			{
				yield return new WaitForSeconds(0.1f);
			}
			if (!IsHoldingTransient())
			{
				yield break;
			}
			Execute(_actionIdx, _bReleased: false);
			yield return new WaitForSeconds(0.1f);
			if (!IsHoldingTransient())
			{
				yield break;
			}
			Execute(_actionIdx, _bReleased: true);
			if (!IsHoldingTransient())
			{
				yield break;
			}
			ItemClass item = transientData.item;
			if (item != null && item.Actions.Length > _actionIdx && item.Actions[_actionIdx] != null)
			{
				item.Actions[_actionIdx].OnHoldingUpdate(transientData.actionData[_actionIdx]);
				while (IsActionRunning())
				{
					yield return new WaitForSeconds(0.1f);
				}
				if (!IsHoldingTransient())
				{
					yield break;
				}
			}
			while (isSwitching)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		finally
		{
			Hand hand = this;
			_sourceGrid.SlotChanged -= onSourceSlotChanged;
			if (IsHoldingTransient())
			{
				hand.SelectHoldingMode(HoldingMode.Current, 0.2f);
			}
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		bool IsHoldingTransient()
		{
			return mode == HoldingMode.Transient;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator TransitionRoutine(ItemClass _outgoing, float waitTime)
	{
		EntityPlayerLocal epl = entity as EntityPlayerLocal;
		if (epl != null)
		{
			while (epl.emodel.avatarController.IsAnimationPlayerFPRevivePlaying())
			{
				yield return new WaitForSeconds(0.1f);
			}
			epl.HolsterWeapon(holster: true);
			entity.StopOneShot(_outgoing.SoundUnholster);
			entity.PlayOneShot(_outgoing.SoundHolster);
			if (waitTime > 0f)
			{
				if (waitTime < 0.15f)
				{
					waitTime = 0.15f;
				}
				yield return new WaitForSeconds(waitTime);
			}
			CompleteTransition();
			entity.StopOneShot(_outgoing.SoundHolster);
			entity.PlayOneShot(Item.SoundUnholster);
			if ((bool)entity.emodel && (bool)entity.emodel.avatarController)
			{
				entity.emodel.avatarController.TriggerEvent(AvatarController.itemHasChangedTriggerHash);
			}
			epl.HolsterWeapon(holster: false);
			if (epl.bFirstPersonView)
			{
				epl.ShowHoldingItemLayer(show: true);
			}
			entity.ShowHoldingItem(_show: true);
		}
		else
		{
			CompleteTransition();
		}
		yield return new WaitForSeconds(Mathf.Max(waitTime, 0.3f));
		if (mode == HoldingMode.Current && !UsingBareHand() && !Stack.IsEmpty() && previousHeldItemSlotIdx != Held.slotIdx)
		{
			quickSwapItemValue = previousHeldItemValue;
			quickSwapSlotIdx = previousHeldItemSlotIdx;
			previousHeldItemValue = ItemValue;
			previousHeldItemSlotIdx = Held.slotIdx;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void CompleteTransition()
	{
		isSwitching = false;
		if (holstering != null)
		{
			holstering.UnseatModel();
			holstering = null;
		}
		Reconcile();
		entity.MinEventContext.Self = entity;
		entity.MinEventContext.ItemValue = ItemValue;
		CancelAnimatorActions();
	}

	public int GetBestQuickSwapSlot()
	{
		if (quickSwapSlotIdx == -1 || quickSwapItemValue == null || toolbelt.GetStackAt(quickSwapSlotIdx).itemValue.ItemClass == null)
		{
			return -1;
		}
		if (toolbelt.GetStackAt(quickSwapSlotIdx).itemValue.GetItemId() == quickSwapItemValue.GetItemId())
		{
			return quickSwapSlotIdx;
		}
		for (int i = 0; i < toolbelt.Length; i++)
		{
			if (toolbelt.GetStackAt(i).itemValue.GetItemId() == quickSwapItemValue.GetItemId())
			{
				return i;
			}
		}
		return -1;
	}

	public void Reconcile()
	{
		if (isSwitching)
		{
			return;
		}
		ItemInventoryData held = Held;
		if (equipped != null && (equipped != held || held.NeedsRebuild))
		{
			Unequip();
		}
		held.Rebuild();
		if (equipped == null)
		{
			Equip(held);
			return;
		}
		Transform model = equipped.model;
		if (model != null && model.parent != entity.emodel?.avatarController?.GetRightHandTransform())
		{
			equipped.SeatModel();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Equip(ItemInventoryData _held)
	{
		ItemValue itemValue = _held.itemValue;
		equipped = _held;
		_held.OnEquipped();
		Transform model = _held.model;
		entity.bPlayerStatsChanged = !entity.isEntityRemote;
		QuestEventManager.Current.HeldItem(itemValue);
		_held.item.StartHolding(_held, model);
		entity.MinEventContext.ItemValue = itemValue;
		entity.MinEventContext.Transform = model;
		_held.SeatModel();
		FireActivationEvents();
		itemValue.FireEvent(MinEventTypes.onSelfHoldingItemCreated, entity.MinEventContext);
		if (!_held.item.ItemTags.Test_AnySet(IgnoreWhenHeld))
		{
			itemValue.FireEvent(MinEventTypes.onSelfEquipStart, entity.MinEventContext);
		}
		entity.OnHoldingItemChanged();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Unequip()
	{
		ItemInventoryData itemInventoryData = equipped;
		ItemValue physicalItemValue = itemInventoryData.PhysicalItemValue;
		ItemClass itemClass = physicalItemValue.ItemClass;
		equipped = null;
		itemInventoryData.OnUnequipped();
		Transform model = itemInventoryData.model;
		entity.bPlayerStatsChanged = !entity.isEntityRemote;
		entity.MinEventContext.ItemValue = physicalItemValue;
		entity.MinEventContext.Transform = model;
		if (!itemClass.ItemTags.Test_AnySet(IgnoreWhenHeld))
		{
			physicalItemValue.FireEvent(MinEventTypes.onSelfEquipStop, entity.MinEventContext);
		}
		itemClass.StopHolding(itemInventoryData, model);
		if (isSwitching)
		{
			holstering = itemInventoryData;
		}
		else
		{
			itemInventoryData.UnseatModel();
		}
		CancelAnimatorActions();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void FireActivationEvents()
	{
		if (ItemValue == null || ItemValue.IsEmpty())
		{
			return;
		}
		entity.IsEquipping = true;
		if (ItemValue.ItemClass == null)
		{
			Log.Out("[{0}] Cannot find item class for held item id '{1}'", "Hand", ItemValue.type);
		}
		else if (!ItemValue.ItemClass.ItemTags.Test_AnySet(IgnoreWhenHeld))
		{
			entity.MinEventContext.ItemValue = ItemValue;
			if (ItemValue.ItemClass.HasTrigger(MinEventTypes.onSelfItemActivate))
			{
				ItemValue.FireEvent(ItemValue.Activated ? MinEventTypes.onSelfItemActivate : MinEventTypes.onSelfItemDeactivate, entity.MinEventContext);
			}
			if (ItemValue.ModificationCount > 0)
			{
				ItemValue itemValue = entity.MinEventContext.ItemValue;
				for (int i = 0; i < ItemValue.ModificationCount; i++)
				{
					ItemValue modification = ItemValue.GetModification(i);
					if (modification != null && modification.ItemClass != null)
					{
						entity.MinEventContext.ItemValue = modification;
						if (modification.ItemClass.HasTrigger(MinEventTypes.onSelfItemActivate))
						{
							modification.FireEvent(modification.Activated ? MinEventTypes.onSelfItemActivate : MinEventTypes.onSelfItemDeactivate, entity.MinEventContext);
						}
					}
				}
				entity.MinEventContext.ItemValue = itemValue;
			}
		}
		toolbelt?.CallOnToolbeltChangedInternal();
		entity.IsEquipping = false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void CancelAnimatorActions()
	{
		if (entity != null && entity.emodel != null && entity.emodel.avatarController != null)
		{
			entity.emodel.avatarController.CancelEvent("WeaponFire");
			entity.emodel.avatarController.CancelEvent("PowerAttack");
			entity.emodel.avatarController.CancelEvent("UseItem");
			entity.emodel.avatarController.CancelEvent("ItemUse");
			entity.emodel.avatarController.UpdateBool("Reload", _value: false);
		}
	}

	public void OnUpdate()
	{
		if (!isSwitching && !entity.IsDead() && entity.IsSpawned())
		{
			Item.OnHoldingUpdate(Held);
			ItemValue itemValue = Held.itemValue;
			entity.MinEventContext.ItemValue = itemValue;
			itemValue.FireEvent(MinEventTypes.onSelfEquipUpdate, entity.MinEventContext);
		}
		if (entity is EntityPlayer && (bool)entity.emodel && (bool)entity.emodel.avatarController)
		{
			entity.emodel.avatarController.CancelEvent(AvatarController.itemHasChangedTriggerHash);
		}
	}

	public void Execute(int _actionIdx, bool _bReleased, PlayerActionsLocal _playerActions = null)
	{
		if (isSwitching)
		{
			return;
		}
		if (WaitForSecondaryRelease && _actionIdx == 1)
		{
			if (!_bReleased)
			{
				return;
			}
			WaitForSecondaryRelease = false;
		}
		Item.ExecuteAction(_actionIdx, Held, _bReleased, _playerActions);
	}

	public void ReleaseAll(PlayerActionsLocal _playerActions = null)
	{
		ItemClass item = Item;
		for (int i = 0; i < item.Actions.Length; i++)
		{
			Execute(i, _bReleased: true, _playerActions);
		}
	}

	public bool IsActionRunning()
	{
		return Item.IsActionRunning(Held);
	}

	public bool IsHUDDisabled()
	{
		return Item.IsHUDDisabled(Held);
	}

	public string CanInteract()
	{
		return Item.CanInteract(Held);
	}

	public void Interact()
	{
		Item.Interact(Held);
	}
}
