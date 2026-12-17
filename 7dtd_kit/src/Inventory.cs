using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BhvrAnalyticsServices.Interfaces;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine;

public sealed class Inventory : InventoryBase
{
	public const byte Version = 1;

	public EntityAlive entity;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int[] preferredItemTypes;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool isReading;

	public ToolBeltUsageEventData.ChangeTypes? ToolBeltChangeType;

	public bool SuppressToolBeltUsageLog;

	public ItemValue ToolBeltPreviousItem;

	[PublicizedFrom(EAccessModifier.Private)]
	public List<ItemValue> activatables = new List<ItemValue>();

	public int Length => ItemGrid.Length;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int SlotCount { get; }

	[field: PublicizedFrom(EAccessModifier.Private)]
	public ItemStackGrid ItemGrid { get; }

	public Hand Hand => entity.Hand;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int SelectedSlot
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int FocusedSlot
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	public ItemValue holdingItemItemValue => Hand.ItemValue;

	public ItemStack holdingItemStack => Hand.Stack;

	public ItemClass holdingItem => Hand.Item;

	public int holdingCount => Hand.Count;

	public ItemInventoryData holdingItemData => Hand.Held;

	public int holdingItemIdx => SelectedSlot;

	public int holdingItemDataSlotNoBarehandFallback => Hand.DataSlotNoBarehandFallback;

	public ItemStack this[int _idx]
	{
		get
		{
			return GetStackAt(_idx);
		}
		set
		{
			SetStackAt(_idx, value);
		}
	}

	public event XUiEvent_ToolbeltItemsChangedInternal OnToolbeltItemsChangedInternal;

	public Inventory(EntityAlive _entity, int _slotCount)
	{
		entity = _entity;
		SlotCount = _slotCount;
		ItemGrid = ItemStackGrid.Create(new Vector2i(SlotCount, 1), XUiC_ItemStack.StackLocationTypes.ToolBelt, _hasLocks: false, _hasPreferences: false, _entity);
		preferredItemTypes = new int[_slotCount];
		Hand.BindToolbelt(this);
		ItemGrid.SlotChanged += OnSlotChanged;
	}

	public Inventory(ItemStackGrid _grid, int _selectedSlot)
	{
		SlotCount = _grid.Length;
		ItemGrid = _grid;
		preferredItemTypes = new int[SlotCount];
		SelectedSlot = _selectedSlot;
		FocusedSlot = _selectedSlot;
	}

	public void SetSelectedSlot(int _slot)
	{
		SelectedSlot = _slot;
		FocusedSlot = _slot;
	}

	public ItemStack GetStackAt(int _idx)
	{
		return ItemGrid[_idx];
	}

	public int ChangeSlotCount(int _idx, int _delta)
	{
		return RemoveItemFromSlotAndLog(ItemGrid, _idx, _delta);
	}

	public int RemoveItemFromSlotAndLog(ItemStackGrid _grid, int _idx, int _count)
	{
		int num;
		object obj;
		if (_grid == ItemGrid && entity is EntityPlayerLocal)
		{
			num = ((!_grid[_idx].IsEmpty()) ? 1 : 0);
			if (num != 0)
			{
				obj = _grid[_idx].itemValue.Clone();
				goto IL_003f;
			}
		}
		else
		{
			num = 0;
		}
		obj = null;
		goto IL_003f;
		IL_003f:
		ItemValue previousItemValue = (ItemValue)obj;
		int result = _grid.ChangeCount(_idx, _count);
		if (num != 0 && _grid[_idx].IsEmpty())
		{
			ToolBeltUsageEventData.ChangeTypes? toolBeltChangeType = ToolBeltChangeType;
			ToolBeltUsageEventData.ChangeTypes valueOrDefault = ToolBeltChangeType.GetValueOrDefault();
			if (!ToolBeltChangeType.HasValue)
			{
				valueOrDefault = ToolBeltUsageEventData.ChangeTypes.RemovedConsumedStack;
				ToolBeltChangeType = valueOrDefault;
			}
			LogToolBeltUsageEvent(null, previousItemValue, _idx, 0);
			ToolBeltChangeType = toolBeltChangeType;
		}
		return result;
	}

	public void SetStackAt(int _idx, ItemStack _stack)
	{
		ItemStack itemStack = _stack ?? ItemStack.Empty;
		bool flag = ToolBeltPreviousItem != null && itemStack.itemValue.ItemClass == null;
		if (_idx < preferredItemTypes.Length && itemStack.itemValue.type != 0 && itemStack.count != 0)
		{
			preferredItemTypes[_idx] = itemStack.itemValue.type;
		}
		if (_stack != null && !flag && !_stack.itemValue.Equals(ItemGrid.GetItem(_idx).itemValue) && !IsVariantHelperShapeChange(_stack.itemValue, ItemGrid[_idx].itemValue) && entity is EntityPlayerLocal)
		{
			ItemValue previousItemValue = ToolBeltPreviousItem ?? ItemGrid[_idx].itemValue;
			if (_stack.itemValue.ItemClass == null)
			{
				LogToolBeltUsageEvent(null, previousItemValue, _idx, _stack.count);
			}
			else
			{
				LogToolBeltUsageEvent(_stack.itemValue, previousItemValue, _idx, _stack.count);
			}
		}
		ItemGrid.SetItem(_idx, itemStack);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool IsVariantHelperShapeChange(ItemValue _new, ItemValue _previous)
	{
		if (_new != null && _previous != null && _new.type == _previous.type)
		{
			return _new.IsShapeHelperBlock;
		}
		return false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void LogToolBeltUsageEvent(ItemValue itemValue, ItemValue previousItemValue, int index, int stack_count)
	{
		if (!(entity is EntityPlayerLocal entityPlayerLocal) || Helper.IsEditingOrPlaytesting() || SuppressToolBeltUsageLog)
		{
			return;
		}
		if (ToolBeltChangeType == ToolBeltUsageEventData.ChangeTypes.ChangedMod && itemValue != null && previousItemValue != null)
		{
			ItemValue obj = ((itemValue.CosmeticModCount > 0) ? itemValue.GetCosmeticMod(0) : null);
			ItemValue itemValue2 = ((previousItemValue.CosmeticModCount > 0) ? previousItemValue.GetCosmeticMod(0) : null);
			if (obj != itemValue2)
			{
				ToolBeltChangeType = ToolBeltUsageEventData.ChangeTypes.ChangeDye;
			}
		}
		List<ToolBeltUsageEventData.StatsData> list = new List<ToolBeltUsageEventData.StatsData>();
		if (itemValue?.Stats != null)
		{
			ItemValue.Stat[] stats = itemValue.Stats;
			for (int i = 0; i < stats.Length; i++)
			{
				ItemValue.Stat stat = stats[i];
				if (stat.isBoosted)
				{
					list.Add(new ToolBeltUsageEventData.StatsData(stat.type.ToString()));
				}
			}
		}
		List<ToolBeltUsageEventData.ModificationData> list2 = new List<ToolBeltUsageEventData.ModificationData>();
		int num = 0;
		while (itemValue != null && num < itemValue.ModificationCount)
		{
			ItemValue modification = itemValue.GetModification(num);
			if (modification != null && !modification.IsEmpty())
			{
				list2.Add(new ToolBeltUsageEventData.ModificationData(modification.ItemClass?.Name, (modification.Quality != 0) ? new int?(modification.Quality) : ((int?)null)));
			}
			num++;
		}
		Dictionary<(PassiveEffects, PassiveEffect.ValueModifierTypes), float> dictionary = new Dictionary<(PassiveEffects, PassiveEffect.ValueModifierTypes), float>();
		MinEffectController minEffectController = itemValue?.ItemClass?.Effects;
		if (minEffectController != null)
		{
			foreach (MinEffectGroup effectGroup in minEffectController.EffectGroups)
			{
				foreach (PassiveEffect passiveEffect in effectGroup.PassiveEffects)
				{
					if (!dictionary.ContainsKey((passiveEffect.Type, passiveEffect.Modifier)))
					{
						dictionary.Add((passiveEffect.Type, passiveEffect.Modifier), (float)Math.Round(EffectManager.GetValue(passiveEffect.Type, itemValue, 1f, null, null, passiveEffect.Tags), 3));
					}
				}
			}
		}
		Dictionary<string, float> dictionary2 = new Dictionary<string, float>();
		if (itemValue?.ItemClass?.Effects != null)
		{
			IReadOnlyList<MinEventActionBase> readOnlyList = itemValue.ItemClass?.Effects.EffectGroups[0].GetTriggeredEffects(MinEventTypes.onSelfPrimaryActionEnd);
			if (readOnlyList != null)
			{
				foreach (MinEventActionBase item in readOnlyList)
				{
					if (item is MinEventActionModifyCVar minEventActionModifyCVar && !dictionary2.ContainsKey(minEventActionModifyCVar.cvarName))
					{
						dictionary2.Add(minEventActionModifyCVar.cvarName, minEventActionModifyCVar.value);
					}
				}
			}
		}
		Dictionary<string, float> dictionary3 = new Dictionary<string, float>();
		if (itemValue?.ItemClass?.Effects != null)
		{
			foreach (KeyValuePair<string, EffectDisplayValue> effectDisplayValue in itemValue.ItemClass.Effects.EffectGroups[0].EffectDisplayValues)
			{
				dictionary3.Add(effectDisplayValue.Key, effectDisplayValue.Value.Values[0]);
			}
		}
		string previousItemName = previousItemValue?.ItemClass?.GetItemName();
		List<KeyValuePair<string, float>> list3 = dictionary2?.Concat(dictionary3).ToList();
		ToolBeltUsageEventData analyticsEventData = new ToolBeltUsageEventData
		{
			ServerId = Helper.GetServerId(),
			SaveId = Helper.GetSaveId(),
			ToolbeltChangeTimestamp = DateTime.UtcNow.ToString("O"),
			PlayerLevel = entityPlayerLocal.Progression.Level,
			PersonalGameStage = entityPlayerLocal.gameStage,
			ToolbeltSlot = index + 1,
			ItemName = itemValue?.ItemClass?.GetItemName(),
			StatsEnhanced = ((list.Count > 0) ? list : null),
			PassiveEffects = ((dictionary.Count > 0) ? dictionary : null),
			Quality = ((itemValue?.Quality == 0) ? ((ushort?)null) : itemValue?.Quality),
			ModSlots = ((list2.Count > 0) ? list2 : null),
			Tags = itemValue?.ItemClass?.ItemTags.GetTagNames(),
			CurrentDegradation = itemValue?.UseTimes,
			ItemType = ((itemValue != null && itemValue.ItemClass?.DisplayType.Length == 0) ? null : itemValue?.ItemClass?.DisplayType),
			StackSize = ((stack_count != 0) ? new int?(stack_count) : ((int?)null)),
			PreviousItemName = previousItemName,
			Groups = itemValue?.ItemClass?.Groups,
			Properties = ((list3.Count > 0) ? list3 : null),
			ChangeType = ((ToolBeltUsageEventData.ChangeTypes)(((int?)ToolBeltChangeType) ?? ((itemValue?.ItemClass != null) ? 4 : 5))).ToStringCached()
		};
		ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(analyticsEventData);
		ToolBeltChangeType = null;
	}

	public List<ItemStack> ReadInto(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		_br.ReadByte();
		isReading = true;
		List<ItemStack> result;
		try
		{
			ItemGrid.ReadInto(_br, _eStreamMode);
			result = ItemGrid.Resize(new Vector2i(SlotCount, 1));
		}
		finally
		{
			isReading = false;
		}
		SetSelectedSlot(Utils.FastClamp(_br.ReadByte(), 0, SlotCount - 1));
		Hand.BindToolbelt(this);
		SetHoldingItemIdx(SelectedSlot);
		return result;
	}

	public void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		_bw.Write((byte)1);
		ItemGrid.Write(_bw, _eStreamMode);
		_bw.Write((byte)SelectedSlot);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnSlotChanged(int _idx)
	{
		if (!isReading)
		{
			CallOnToolbeltChangedInternal();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public int FindPreferredSlot(int _itemType, int _startSlotIdx)
	{
		for (int i = _startSlotIdx; i < preferredItemTypes.Length; i++)
		{
			if (preferredItemTypes[i] == _itemType)
			{
				return i;
			}
		}
		return -1;
	}

	public void CallOnToolbeltChangedInternal()
	{
		if (OnToolbeltItemsChangedInternal != null)
		{
			OnToolbeltItemsChangedInternal();
		}
	}

	public void SetSlots(ItemStack[] _slots)
	{
		for (int i = 0; i < _slots.Length && i < Length; i++)
		{
			SetItem(i, _slots[i].itemValue, _slots[i].count);
		}
	}

	public ItemClass GetItemInSlot(int _idx)
	{
		return GetStackAt(_idx).itemValue.ItemClass;
	}

	public ItemInventoryData GetItemDataInSlot(int _idx)
	{
		return Hand.GetSlotData(_idx);
	}

	public ItemStack GetItemStack(int _idx)
	{
		return GetStackAt(_idx);
	}

	public void ModifyValue(ItemValue _originalItemValue, PassiveEffects _passiveEffect, ref float _base_val, ref float _perc_val, FastTags<TagGroup.Global> tags)
	{
		if (holdingItemItemValue != null && !holdingItemItemValue.Equals(_originalItemValue) && !holdingItemItemValue.ItemClass.ItemTags.Test_AnySet(Hand.IgnoreWhenHeld))
		{
			holdingItemItemValue.ModifyValue(entity, _originalItemValue, _passiveEffect, ref _base_val, ref _perc_val, tags);
		}
	}

	public bool IsHandBusy()
	{
		return Hand.IsBusy;
	}

	public bool IsHandSwitching()
	{
		return Hand.IsSwitching;
	}

	public int GetFocusedItemIdx()
	{
		return FocusedSlot;
	}

	public int SetFocusedItemIdx(int _idx)
	{
		FocusedSlot = _idx;
		return _idx;
	}

	public bool IsHoldingItemActionRunning()
	{
		return Hand.IsActionRunning();
	}

	public void SetHoldingItemIdxNoHolsterTime(int _inventoryIdx)
	{
		Hand.SelectSlot(_inventoryIdx, _applyHolsterTime: false);
	}

	public void SetHoldingItemIdx(int _inventoryIdx)
	{
		Hand.SelectSlot(_inventoryIdx, _applyHolsterTime: true);
	}

	public void ReconcileHeldItem()
	{
		Hand.Reconcile();
	}

	public Transform GetHoldingItemTransform()
	{
		return Hand.ModelTransform;
	}

	public int GetBestQuickSwapSlot()
	{
		return Hand.GetBestQuickSwapSlot();
	}

	public void Execute(int _actionIdx, bool _bReleased, PlayerActionsLocal _playerActions = null)
	{
		Hand.Execute(_actionIdx, _bReleased, _playerActions);
	}

	public void ReleaseAll(PlayerActionsLocal _playerActions = null)
	{
		Hand.ReleaseAll(_playerActions);
	}

	public bool IsHUDDisabled()
	{
		return Hand.IsHUDDisabled();
	}

	public string CanInteract()
	{
		return Hand.CanInteract();
	}

	public void Interact()
	{
		Hand.Interact();
	}

	public bool IsHoldingGun()
	{
		if (holdingItem != null)
		{
			return holdingItem.IsGun();
		}
		return false;
	}

	public bool IsHoldingDynamicMelee()
	{
		if (holdingItem != null)
		{
			return holdingItem.IsDynamicMelee();
		}
		return false;
	}

	public bool IsHoldingBlock()
	{
		if (holdingItem != null)
		{
			return holdingItem.IsBlock();
		}
		return false;
	}

	public ItemAction GetHoldingPrimary()
	{
		return holdingItem.Actions[0];
	}

	public ItemAction GetHoldingSecondary()
	{
		return holdingItem.Actions[1];
	}

	public ItemActionAttack GetHoldingGun()
	{
		return holdingItem.Actions[0] as ItemActionAttack;
	}

	public ItemActionDynamic GetHoldingDynamicMelee()
	{
		return holdingItem.Actions[0] as ItemActionDynamic;
	}

	public ItemClassBlock GetHoldingBlock()
	{
		return holdingItem as ItemClassBlock;
	}

	public int GetItemCount(ItemValue _itemValue, bool _bConsiderTexture = false, int _seed = -1, int _meta = -1, bool _ignoreModdedItems = true)
	{
		int num = 0;
		for (int i = 0; i < Length; i++)
		{
			ItemStack stackAt = GetStackAt(i);
			if ((!_ignoreModdedItems || !stackAt.itemValue.HasModSlots || !stackAt.itemValue.HasMods()) && stackAt.itemValue.type == _itemValue.type && (!_bConsiderTexture || stackAt.itemValue.TextureFullArray == _itemValue.TextureFullArray) && (_seed == -1 || _seed == stackAt.itemValue.Seed) && (_meta == -1 || _meta == stackAt.itemValue.Meta))
			{
				num += stackAt.count;
			}
		}
		return num;
	}

	public int GetItemCount(FastTags<TagGroup.Global> itemTags, int _seed = -1, int _meta = -1, bool _ignoreModdedItems = true)
	{
		int num = 0;
		for (int i = 0; i < Length; i++)
		{
			ItemStack stackAt = GetStackAt(i);
			if (stackAt.itemValue.ItemClass != null && (!_ignoreModdedItems || !stackAt.itemValue.HasModSlots || !stackAt.itemValue.HasMods()) && !stackAt.itemValue.IsEmpty() && stackAt.itemValue.ItemClass.ItemTags.Test_AnySet(itemTags) && (_seed == -1 || _seed == stackAt.itemValue.Seed) && (_meta == -1 || _meta == stackAt.itemValue.Meta))
			{
				num += stackAt.count;
			}
		}
		return num;
	}

	public override bool AddItem(ItemStack _itemStack)
	{
		int _slot;
		return AddItem(_itemStack, out _slot);
	}

	public bool AddItem(ItemStack _itemStack, out int _slot)
	{
		return AddItem(_itemStack, 0, Length, out _slot);
	}

	public bool AddItem(ItemStack _itemStack, int _startSlot, int _slotCount, out int _slot)
	{
		if (!_itemStack.CanMoveTo(XUiC_ItemStack.StackLocationTypes.ToolBelt))
		{
			_slot = -1;
			return false;
		}
		if (_startSlot < 0)
		{
			_startSlot = 0;
		}
		int num = Utils.FastMin(_startSlot + _slotCount, Length);
		for (int i = _startSlot; i < num; i++)
		{
			if (GetStackAt(i).itemValue.type == _itemStack.itemValue.type && GetStackAt(i).CanStackWith(_itemStack))
			{
				ChangeSlotCount(i, _itemStack.count);
				entity.bPlayerStatsChanged = !entity.isEntityRemote;
				_slot = i;
				return true;
			}
		}
		for (int j = _startSlot; j < num; j++)
		{
			if (GetStackAt(j).IsEmpty())
			{
				SetItem(j, _itemStack.itemValue, _itemStack.count);
				entity.bPlayerStatsChanged = !entity.isEntityRemote;
				_slot = j;
				return true;
			}
		}
		_slot = -1;
		return false;
	}

	public bool ReturnItem(ItemStack _itemStack)
	{
		int num;
		for (num = 0; num < Length; num++)
		{
			num = FindPreferredSlot(_itemStack.itemValue.type, num);
			if (num < 0 || num >= Length)
			{
				return false;
			}
			if (AddItemAtSlot(_itemStack, num))
			{
				return true;
			}
		}
		return false;
	}

	public bool AddItemAtSlot(ItemStack _itemStack, int _slot)
	{
		bool flag = false;
		if (_slot >= 0 && _slot < Length)
		{
			if (GetStackAt(_slot).itemValue.type == _itemStack.itemValue.type && GetStackAt(_slot).CanStackWith(_itemStack))
			{
				ChangeSlotCount(_slot, _itemStack.count);
				flag = true;
			}
			if (GetStackAt(_slot).IsEmpty() && CanMoveToSlot(_itemStack, _slot))
			{
				SetItem(_slot, _itemStack.itemValue, _itemStack.count);
				flag = true;
			}
		}
		if (flag)
		{
			entity.bPlayerStatsChanged = !entity.isEntityRemote;
		}
		return flag;
	}

	public int DecItem(ItemValue _itemValue, int _count, bool _ignoreModdedItems = false, IList<ItemStack> _removedItems = null)
	{
		int num = _count;
		int num2 = 0;
		while (_count > 0 && num2 < Length)
		{
			if (GetStackAt(num2).itemValue.type == _itemValue.type && (!_ignoreModdedItems || !GetStackAt(num2).itemValue.HasModSlots || !GetStackAt(num2).itemValue.HasMods()))
			{
				if (ItemClass.GetForId(GetStackAt(num2).itemValue.type).CanStack())
				{
					int count = GetStackAt(num2).count;
					int num3 = ((count >= _count) ? _count : count);
					_removedItems?.Add(new ItemStack(GetStackAt(num2).itemValue.Clone(), num3));
					_count += ChangeSlotCount(num2, -num3);
				}
				else
				{
					_removedItems?.Add(GetStackAt(num2).Clone());
					clearSlotByIndex(num2);
					_count--;
				}
			}
			num2++;
		}
		return num - _count;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void clearSlotByIndex(int _idx)
	{
		ToolBeltUsageEventData.ChangeTypes? toolBeltChangeType = ToolBeltChangeType;
		ToolBeltUsageEventData.ChangeTypes valueOrDefault = ToolBeltChangeType.GetValueOrDefault();
		if (!ToolBeltChangeType.HasValue)
		{
			valueOrDefault = ToolBeltUsageEventData.ChangeTypes.RemovedConsumedStack;
			ToolBeltChangeType = valueOrDefault;
		}
		SetStackAt(_idx, ItemStack.Empty);
		ToolBeltChangeType = toolBeltChangeType;
	}

	public void SetItem(int _idx, ItemStack _itemStack)
	{
		SetItem(_idx, _itemStack.itemValue, _itemStack.count);
	}

	public void SetItem(int _idx, ItemValue _itemValue, int _count)
	{
		if ((uint)_idx < Length)
		{
			if (_itemValue.type != 0 && _itemValue.ItemClass == null)
			{
				Log.Warning("Inventory slot {0} {1} missing item class", _idx, _itemValue.type);
				_itemValue = ItemValue.None;
			}
			if (_count == 0)
			{
				_itemValue = ItemValue.None;
			}
			SetStackAt(_idx, new ItemStack(_itemValue, _count));
		}
	}

	public void FireEvent(MinEventTypes _eventType, MinEventParams _eventParms)
	{
		ItemValue itemValue = _eventParms.ItemValue;
		if (itemValue == null)
		{
			itemValue = holdingItemItemValue;
		}
		itemValue.FireEvent(_eventType, _eventParms);
	}

	public ItemStack GetItem(int _idx)
	{
		return GetStackAt(_idx);
	}

	public bool DecHoldingItem(int _count)
	{
		if (Hand.UsingBareHand())
		{
			return true;
		}
		ItemStack itemStack = holdingItemData.itemStack;
		int num = (holdingItem.CanStack() ? Utils.FastMin(_count, itemStack.count) : itemStack.count);
		if (itemStack.count - num <= 0)
		{
			ToolBeltUsageEventData.ChangeTypes? toolBeltChangeType = ToolBeltChangeType;
			ToolBeltUsageEventData.ChangeTypes valueOrDefault = ToolBeltChangeType.GetValueOrDefault();
			if (!ToolBeltChangeType.HasValue)
			{
				valueOrDefault = ToolBeltUsageEventData.ChangeTypes.RemovedConsumedStack;
				ToolBeltChangeType = valueOrDefault;
			}
			LogToolBeltUsageEvent(null, itemStack.itemValue, holdingItemData.slotIdx, 0);
			ToolBeltChangeType = toolBeltChangeType;
			itemStack.Clear();
		}
		else
		{
			itemStack.count -= num;
		}
		if (!itemStack.IsEmpty())
		{
			holdingItem.OnHoldingReset(holdingItemData);
		}
		Hand.Reconcile();
		return true;
	}

	public float GetLightLevel()
	{
		float num = 0f;
		activatables.Clear();
		entity.CollectActivatableItems(activatables);
		for (int i = 0; i < activatables.Count; i++)
		{
			ItemValue itemValue = activatables[i];
			if (itemValue != null && itemValue.Activated)
			{
				ItemClass itemClass = itemValue.ItemClass;
				if (itemClass != null)
				{
					num += itemClass.lightValue;
				}
			}
		}
		ItemClass itemClass2 = holdingItem;
		if (itemClass2.AlwaysActive != null && itemClass2.AlwaysActive.Value)
		{
			num += itemClass2.lightValue;
		}
		string propertyOverride = holdingItemItemValue.GetPropertyOverride("LightValue", string.Empty);
		if (propertyOverride.Length > 0)
		{
			num += float.Parse(propertyOverride);
		}
		return Mathf.Clamp01(num);
	}

	public IEnumerator SimulateActionExecution(int _actionIdx, ItemStackGrid _sourceGrid, int _sourceIdx)
	{
		return Hand.SimulateActionExecution(_actionIdx, _sourceGrid, _sourceIdx);
	}

	public bool CanStack(ItemStack _itemStack)
	{
		for (int i = 0; i < Length; i++)
		{
			if (CanMoveToSlot(_itemStack, i) && (GetStackAt(i).IsEmpty() || GetStackAt(i).CanStackWith(_itemStack)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanStackNoEmpty(ItemStack _itemStack)
	{
		for (int i = 0; i < Length; i++)
		{
			if (GetStackAt(i).CanStackPartlyWith(_itemStack, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public override (bool anyMoved, bool allMoved) TryStackItem(int startIndex, ItemStack _itemStack)
	{
		bool item = false;
		bool item2 = false;
		for (int i = startIndex; i < Length; i++)
		{
			if (!CanMoveToSlot(_itemStack, i))
			{
				continue;
			}
			int _count = _itemStack.count;
			ItemStack stackAt = GetStackAt(i);
			if (_itemStack.itemValue.type == stackAt.itemValue.type && !stackAt.IsEmpty() && stackAt.CanStackPartly(ref _count))
			{
				item = true;
				_itemStack.count -= ChangeSlotCount(i, _count);
				entity.bPlayerStatsChanged = !entity.isEntityRemote;
				if (_itemStack.count == 0)
				{
					item2 = true;
					break;
				}
			}
		}
		return (anyMoved: item, allMoved: item2);
	}

	public bool CanTakeItem(ItemStack _itemStack)
	{
		for (int i = 0; i < Length; i++)
		{
			if (GetStackAt(i).CanStackPartlyWith(_itemStack, out var _))
			{
				return true;
			}
			if (GetStackAt(i).IsEmpty())
			{
				return true;
			}
		}
		return false;
	}

	public void Cleanup()
	{
		ItemGrid.SlotChanged -= OnSlotChanged;
		entity = null;
	}

	public override void PerformActionOnSlots(Action<ItemStack> _action)
	{
		for (int i = 0; i < Length; i++)
		{
			_action(GetStackAt(i));
		}
	}

	public override bool HasItem(ItemValue _item)
	{
		return GetItemCount(_item) > 0;
	}

	public bool CanMoveToSlot(ItemStack _itemStack, int _slotIdx)
	{
		if (_itemStack.itemValue.ItemClass != null)
		{
			return _itemStack.itemValue.ItemClass.CanMoveToSlot(XUiC_ItemStack.StackLocationTypes.Backpack, _slotIdx);
		}
		return true;
	}
}
