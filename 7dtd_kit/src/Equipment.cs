using System;
using System.Collections.Generic;
using Audio;
using BhvrAnalyticsServices.Interfaces;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine;

public class Equipment
{
	[PublicizedFrom(EAccessModifier.Private)]
	public class ArmorGroupInfo
	{
		public int Count;

		public int LowestQuality;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public const int CurrentSaveVersion = 6;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStackGrid itemGrid;

	[PublicizedFrom(EAccessModifier.Private)]
	public int slotsSetFlags;

	[PublicizedFrom(EAccessModifier.Private)]
	public int slotsChangedFlags;

	[PublicizedFrom(EAccessModifier.Private)]
	public int[] preferredItemSlots;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass[] m_cosmeticSlots;

	public List<int> m_unlockedCosmetics = new List<int>();

	public int tempCosmeticSlotIndex = -1;

	public ItemClass tempCosmeticSlot;

	[PublicizedFrom(EAccessModifier.Private)]
	public EntityAlive m_entity;

	[PublicizedFrom(EAccessModifier.Private)]
	public float insulation;

	[PublicizedFrom(EAccessModifier.Private)]
	public float waterProof;

	public float CurrentLowestDurability = 1f;

	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, ArmorGroupInfo> ArmorGroupEquipped = new Dictionary<string, ArmorGroupInfo>();

	[PublicizedFrom(EAccessModifier.Private)]
	public float lastUpdateTime;

	[PublicizedFrom(EAccessModifier.Private)]
	public static FastTags<TagGroup.Global> physicalDamageTypes = FastTags<TagGroup.Global>.Parse("piercing,bashing,slashing,crushing,none,corrosive");

	[PublicizedFrom(EAccessModifier.Private)]
	public static FastTags<TagGroup.Global> coreDamageResist = FastTags<TagGroup.Global>.Parse("coredamageresist");

	public static Dictionary<int, string> CosmeticMappingIDString = new Dictionary<int, string>();

	public static Dictionary<string, int> CosmeticMappingStringID = new Dictionary<string, int>();

	public ItemStackGrid ItemGrid => itemGrid;

	public ItemClass[] CosmeticSlots
	{
		get
		{
			return m_cosmeticSlots;
		}
		set
		{
			m_cosmeticSlots = value;
		}
	}

	public event Action OnChanged;

	public event Equipment_CosmeticUnlocked CosmeticUnlocked;

	public Equipment()
		: this(null)
	{
	}

	public Equipment(EntityAlive _entity)
	{
		m_entity = _entity;
		int num = 13;
		itemGrid = ItemStackGrid.Create(new Vector2i(num, 1), XUiC_ItemStack.StackLocationTypes.Equipment, _hasLocks: false, _hasPreferences: false, _entity);
		CosmeticSlots = new ItemClass[num];
		preferredItemSlots = new int[num];
	}

	public ItemClass GetCosmeticSlot(int index, bool useTemporary)
	{
		if (index >= CosmeticSlots.Length)
		{
			return null;
		}
		if (useTemporary && tempCosmeticSlotIndex == index)
		{
			return tempCosmeticSlot;
		}
		return CosmeticSlots[index];
	}

	public void SetCosmeticSlot(ItemClassArmor itemClass)
	{
		if (itemClass.EquipSlot.SlotType() != EquipmentSlotType.Armor || !HasCosmeticUnlocked(itemClass).isUnlocked)
		{
			return;
		}
		int equipSlot = (int)itemClass.EquipSlot;
		if (!(CosmeticSlots[equipSlot] is ItemClassArmor itemClassArmor) || !(itemClassArmor.ArmorGroup[0] == itemClass.ArmorGroup[0]))
		{
			CosmeticSlots[equipSlot] = itemClass;
			if ((bool)m_entity && !m_entity.isEntityRemote)
			{
				m_entity.bPlayerEquipmentChanged = true;
			}
		}
	}

	public void SetCosmeticSlot(int slotID, int id)
	{
		if (id == 0)
		{
			CosmeticSlots[slotID] = null;
			if ((bool)m_entity && !m_entity.isEntityRemote)
			{
				m_entity.bPlayerEquipmentChanged = true;
			}
			return;
		}
		if (!CosmeticMappingIDString.TryGetValue(id, out var value))
		{
			Log.Warning($"[Equipment] Unknown cosmetic id {id}; slot {slotID} cleared.");
			CosmeticSlots[slotID] = null;
			return;
		}
		ItemClass itemClass = ItemClass.GetItemClass(value);
		if (itemClass is ItemClassArmor itemClassArmor)
		{
			if (itemClassArmor.EquipSlot.SlotType() == EquipmentSlotType.Armor)
			{
				CosmeticSlots[(int)itemClassArmor.EquipSlot] = itemClass;
				if ((bool)m_entity && !m_entity.isEntityRemote)
				{
					m_entity.bPlayerEquipmentChanged = true;
				}
			}
		}
		else
		{
			CosmeticSlots[slotID] = itemClass;
			if ((bool)m_entity && !m_entity.isEntityRemote)
			{
				m_entity.bPlayerEquipmentChanged = true;
			}
		}
	}

	public int[] GetCosmeticIDs()
	{
		int num = 13;
		int[] array = new int[num];
		for (int i = 0; i < num; i++)
		{
			if (m_cosmeticSlots[i] == null)
			{
				array[i] = 0;
			}
			else
			{
				array[i] = CosmeticMappingStringID[m_cosmeticSlots[i].GetItemName()];
			}
		}
		return array;
	}

	public void ClearCosmeticSlots()
	{
		for (int i = 0; i < m_cosmeticSlots.Length; i++)
		{
			m_cosmeticSlots[i] = null;
		}
		if ((bool)m_entity && !m_entity.isEntityRemote)
		{
			m_entity.bPlayerEquipmentChanged = true;
		}
	}

	public void UnlockCosmeticItem(ItemClass itemClass)
	{
		if (itemClass == null)
		{
			return;
		}
		string itemName = itemClass.GetItemName();
		if (!CosmeticMappingStringID.ContainsKey(itemName))
		{
			return;
		}
		int item = CosmeticMappingStringID[itemName];
		if (!m_unlockedCosmetics.Contains(item))
		{
			m_unlockedCosmetics.Add(item);
			if (CosmeticUnlocked != null)
			{
				CosmeticUnlocked(itemName);
			}
		}
	}

	public void ModifyValue(ItemValue _originalItemValue, PassiveEffects _passiveEffect, ref float _base_val, ref float _perc_val, FastTags<TagGroup.Global> tags, bool _useDurability = false)
	{
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty() && !itemValue.Equals(_originalItemValue) && itemValue.ItemClass != null)
			{
				itemValue.ModifyValue(m_entity, _originalItemValue, _passiveEffect, ref _base_val, ref _perc_val, tags, _useMods: true, _useDurability);
			}
		}
	}

	public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, ItemValue _originalItemValue, PassiveEffects _passiveEffect, ref float _base_val, ref float _perc_val, FastTags<TagGroup.Global> tags)
	{
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty() && !itemValue.Equals(_originalItemValue) && itemValue.ItemClass != null)
			{
				itemValue.GetModifiedValueData(_modValueSources, _sourceType, m_entity, _originalItemValue, _passiveEffect, ref _base_val, ref _perc_val, tags);
			}
		}
	}

	public (bool isUnlocked, EntitlementSetEnum set) HasCosmeticUnlocked(ItemClass itemClass)
	{
		if (itemClass == null)
		{
			return (isUnlocked: false, set: EntitlementSetEnum.None);
		}
		string itemName = itemClass.GetItemName();
		if (!CosmeticMappingStringID.ContainsKey(itemName))
		{
			return (isUnlocked: false, set: EntitlementSetEnum.None);
		}
		EntitlementSetEnum entitlementSetEnum = EntitlementSetEnum.None;
		if (itemClass.SDCSData != null)
		{
			entitlementSetEnum = EntitlementManager.Instance.GetSetForAsset(itemClass.SDCSData.PrefabName);
			if (entitlementSetEnum != EntitlementSetEnum.None && EntitlementManager.Instance.HasEntitlement(entitlementSetEnum))
			{
				return (isUnlocked: true, set: entitlementSetEnum);
			}
		}
		return (isUnlocked: m_unlockedCosmetics.Contains(CosmeticMappingStringID[itemClass.GetItemName()]), set: entitlementSetEnum);
	}

	public void FireEvent(MinEventTypes _eventType, MinEventParams _params)
	{
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty() && itemValue.ItemClass != null)
			{
				itemValue.FireEvent(_eventType, _params);
			}
		}
	}

	public void DropItems()
	{
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty())
			{
				DropItemOnGround(itemValue);
				SetSlotItem(i, ItemValue.None);
			}
		}
		updateInsulation();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void updateInsulation()
	{
		waterProof = 0f;
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty())
			{
				waterProof += itemValue.ItemClass.WaterProof;
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public void DropItemOnGround(ItemValue _itemValue)
	{
		m_entity.world.GetGameManager().ItemDropServer(new ItemStack(_itemValue, 1), m_entity.GetPosition(), new Vector3(0.5f, 0f, 0.5f), m_entity.belongsPlayerId);
	}

	public float GetTotalInsulation()
	{
		return insulation;
	}

	public float GetTotalWaterproof()
	{
		return waterProof;
	}

	public int GetSlotCount()
	{
		return itemGrid.Length;
	}

	public ItemValue GetSlotItem(int index)
	{
		if (index >= itemGrid.Length)
		{
			return ItemValue.None;
		}
		return itemGrid[index].itemValue;
	}

	public bool HasAnyItems()
	{
		for (int i = 0; i < itemGrid.Length; i++)
		{
			if (!itemGrid[i].IsEmpty())
			{
				return true;
			}
		}
		return false;
	}

	public void PerformActionOnSlots(Action<ItemValue> _action)
	{
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty())
			{
				_action(itemValue);
			}
		}
	}

	public void SetTempCosmeticSlot(int index, ItemClass itemClass)
	{
		tempCosmeticSlotIndex = index;
		tempCosmeticSlot = itemClass;
	}

	public void ClearTempCosmeticSlot()
	{
		tempCosmeticSlotIndex = -1;
		tempCosmeticSlot = null;
	}

	public void ApplyTempCosmeticSlot()
	{
		if (tempCosmeticSlotIndex != -1)
		{
			m_cosmeticSlots[tempCosmeticSlotIndex] = tempCosmeticSlot;
			if ((bool)m_entity && !m_entity.isEntityRemote)
			{
				m_entity.bPlayerEquipmentChanged = true;
			}
		}
	}

	public void CalcDamage(ref int entityDamageTaken, ref int armorDamageTaken, FastTags<TagGroup.Global> damageTypeTag, EntityAlive attacker, ItemValue attackingItem)
	{
		armorDamageTaken = entityDamageTaken;
		if (damageTypeTag.Test_AnySet(physicalDamageTypes))
		{
			if (entityDamageTaken > 0)
			{
				float num = GetTotalPhysicalArmorRating(attacker, attackingItem) / 100f;
				armorDamageTaken = Utils.FastMax((num > 0f) ? 1 : 0, Utils.FastRoundToInt((float)entityDamageTaken * num));
				entityDamageTaken -= armorDamageTaken;
			}
		}
		else
		{
			entityDamageTaken = Utils.FastRoundToInt(Utils.FastMax(0f, (float)entityDamageTaken * (1f - EffectManager.GetValue(PassiveEffects.ElementalDamageResist, null, 0f, m_entity, null, damageTypeTag) / 100f)));
			armorDamageTaken = Utils.FastRoundToInt(Utils.FastMax(0, armorDamageTaken - entityDamageTaken));
		}
	}

	public float GetTotalPhysicalArmorRating(EntityAlive attacker, ItemValue attackingItem)
	{
		FastTags<TagGroup.Global> tags = coreDamageResist;
		if (attackingItem != null)
		{
			tags |= attackingItem.ItemClassOrMissing.ItemTags;
		}
		float value = EffectManager.GetValue(PassiveEffects.PhysicalDamageResist, null, 0f, m_entity, null, tags, calcEquipment: true, calcHoldingItem: true, calcProgression: true, calcBuffs: true, calcChallenges: true, 1, useMods: true, _useDurability: true);
		return EffectManager.GetValue(PassiveEffects.TargetArmor, attackingItem, value, attacker);
	}

	public List<ItemValue> GetArmor()
	{
		List<ItemValue> list = new List<ItemValue>();
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty())
			{
				float _originalValue = 0f;
				float _perc_value = 1f;
				itemValue.ModifyValue(m_entity, null, PassiveEffects.PhysicalDamageResist, ref _originalValue, ref _perc_value, FastTags<TagGroup.Global>.all);
				if (_originalValue != 0f)
				{
					list.Add(itemValue);
				}
			}
		}
		return list;
	}

	public bool CheckBreakUseItems()
	{
		bool result = false;
		CurrentLowestDurability = 1f;
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (itemValue.IsEmpty())
			{
				continue;
			}
			ItemClass forId = ItemClass.GetForId(itemValue.type);
			float percentUsesLeft = itemValue.PercentUsesLeft;
			if (percentUsesLeft < CurrentLowestDurability)
			{
				CurrentLowestDurability = percentUsesLeft;
			}
			if (forId != null && itemValue.MaxUseTimes > 0 && forId.MaxUseTimesBreaksAfter.Value && itemValue.UseTimes > (float)itemValue.MaxUseTimes)
			{
				SetSlotItem(i, ItemValue.None);
				if (m_entity != null && forId.Properties.Values.ContainsKey(ItemClass.PropSoundDestroy))
				{
					Manager.BroadcastPlay(m_entity, forId.Properties.Values[ItemClass.PropSoundDestroy]);
				}
				result = true;
			}
		}
		return result;
	}

	public void SetSlotItem(int index, ItemValue value)
	{
		if (value == null)
		{
			value = ItemValue.None;
		}
		ItemValue itemValue = itemGrid[index].itemValue.Clone();
		if (value.IsEmpty() && itemValue.IsEmpty())
		{
			return;
		}
		m_entity.IsEquipping = true;
		if (!itemValue.IsEmpty() && itemValue.Equals(value))
		{
			itemGrid[index] = new ItemStack(value, 1);
			ItemValue itemValue2 = itemGrid[index].itemValue;
			m_entity.MinEventContext.ItemValue = itemValue2;
			itemValue2.FireEvent(MinEventTypes.onSelfEquipStart, m_entity.MinEventContext);
		}
		else
		{
			TeardownSlot(index);
			itemGrid[index] = (value.IsEmpty() ? ItemStack.Empty : new ItemStack(value, 1));
			BuildSlot(index);
			OnEquipmentChanged();
			if ((bool)m_entity && !m_entity.isEntityRemote)
			{
				LogEquipmentUsageEvent(itemValue, value);
			}
		}
		m_entity.IsEquipping = false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void TeardownSlot(int _index)
	{
		ItemValue itemValue = itemGrid[_index].itemValue;
		if (itemValue.IsEmpty())
		{
			return;
		}
		if (itemValue.ItemClass.HasTrigger(MinEventTypes.onSelfItemActivate) && itemValue.Activated)
		{
			m_entity.MinEventContext.ItemValue = itemValue;
			itemValue.FireEvent(MinEventTypes.onSelfItemDeactivate, m_entity.MinEventContext);
			itemValue.Activated = false;
		}
		for (int i = 0; i < itemValue.ModificationCount; i++)
		{
			ItemValue modification = itemValue.GetModification(i);
			if (modification != null)
			{
				ItemClass itemClass = modification.ItemClass;
				if (itemClass != null && itemClass.HasTrigger(MinEventTypes.onSelfItemActivate) && modification.Activated)
				{
					m_entity.MinEventContext.ItemValue = modification;
					modification.FireEvent(MinEventTypes.onSelfItemDeactivate, m_entity.MinEventContext);
					modification.Activated = false;
				}
			}
		}
		m_entity.MinEventContext.ItemValue = itemValue;
		itemValue.FireEvent(MinEventTypes.onSelfEquipStop, m_entity.MinEventContext);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BuildSlot(int _index)
	{
		preferredItemSlots[_index] = itemGrid[_index].itemValue.type;
		slotsSetFlags |= 1 << _index;
		slotsChangedFlags |= 1 << _index;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEquipmentChanged()
	{
		if ((bool)m_entity && !m_entity.isEntityRemote)
		{
			m_entity.bPlayerEquipmentChanged = true;
		}
		ResetArmorGroups();
		OnChanged?.Invoke();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void LogEquipmentUsageEvent(ItemValue previousItem, ItemValue currentItem)
	{
		if (Helper.IsEditingOrPlaytesting() || !GameManager.Instance.GameHasStarted || !(m_entity is EntityPlayerLocal entityPlayerLocal))
		{
			return;
		}
		List<EquipmentUsageEventData.ModificationData> list = new List<EquipmentUsageEventData.ModificationData>();
		int num = 0;
		while (currentItem != null && num < currentItem.ModificationCount)
		{
			ItemValue modification = currentItem.GetModification(num);
			if (modification != null && !modification.IsEmpty())
			{
				list.Add(new EquipmentUsageEventData.ModificationData(modification.ItemClass?.Name, (modification.Quality != 0) ? new int?(modification.Quality) : ((int?)null)));
			}
			num++;
		}
		Dictionary<(PassiveEffects, PassiveEffect.ValueModifierTypes), float> dictionary = new Dictionary<(PassiveEffects, PassiveEffect.ValueModifierTypes), float>();
		MinEffectController minEffectController = currentItem?.ItemClass?.Effects;
		if (minEffectController != null)
		{
			foreach (MinEffectGroup effectGroup in minEffectController.EffectGroups)
			{
				foreach (PassiveEffect passiveEffect in effectGroup.PassiveEffects)
				{
					if (!dictionary.ContainsKey((passiveEffect.Type, passiveEffect.Modifier)))
					{
						dictionary.Add((passiveEffect.Type, passiveEffect.Modifier), (float)Math.Round(EffectManager.GetValue(passiveEffect.Type, currentItem, 1f, null, null, passiveEffect.Tags), 3));
					}
				}
			}
		}
		EquipmentUsageEventData analyticsEventData = new EquipmentUsageEventData
		{
			ServerId = Helper.GetServerId(),
			SaveId = Helper.GetSaveId(),
			EquipmentChangeTimestamp = DateTime.UtcNow.ToString("O"),
			PlayerLevel = entityPlayerLocal.Progression.GetLevel(),
			PersonalGameStage = entityPlayerLocal.gameStage,
			EquipmentName = currentItem?.ItemClass?.Name,
			EquipmentSlot = (currentItem?.ItemClass as ItemClassArmor)?.EquipSlot.ToStringCached(),
			EquipmentTags = currentItem?.ItemClass?.ItemTags.GetTagNames(),
			Quality = ((currentItem?.Quality == 0) ? ((ushort?)null) : currentItem?.Quality),
			ModSlots = ((list.Count != 0) ? list : null),
			PassiveEffects = ((dictionary.Count != 0) ? dictionary : null),
			Stats = currentItem?.Stats,
			CurrentDegradation = currentItem?.UseTimes,
			PreviousEquipment = previousItem.ItemClass?.Name
		};
		ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(analyticsEventData);
	}

	public void FireEventsForSlots(MinEventTypes _event, int _flags = -1)
	{
		m_entity.MinEventContext.Self = m_entity;
		for (int i = 0; i < itemGrid.Length; i++)
		{
			if ((_flags & (1 << i)) > 0)
			{
				ItemValue itemValue = itemGrid[i].itemValue;
				if (!itemValue.IsEmpty() && itemValue.ItemClass != null)
				{
					m_entity.MinEventContext.ItemValue = itemValue;
					itemValue.FireEvent(_event, m_entity.MinEventContext);
				}
			}
		}
	}

	public void FireEventsForSetSlots()
	{
		FireEventsForSlots(MinEventTypes.onSelfEquipStart, slotsSetFlags);
		slotsSetFlags = 0;
	}

	public void FireEventsForChangedSlots()
	{
		if (slotsChangedFlags == 0)
		{
			return;
		}
		m_entity.IsEquipping = true;
		for (int i = 0; i < itemGrid.Length; i++)
		{
			if ((slotsChangedFlags & (1 << i)) <= 0)
			{
				continue;
			}
			ItemValue itemValue = itemGrid[i].itemValue;
			if (itemValue.IsEmpty())
			{
				continue;
			}
			ItemClass itemClass = itemValue.ItemClass;
			if (itemClass == null)
			{
				continue;
			}
			m_entity.MinEventContext.Self = m_entity;
			m_entity.MinEventContext.ItemValue = itemValue;
			itemValue.FireEvent(MinEventTypes.onSelfEquipChanged, m_entity.MinEventContext);
			if (itemClass.HasTrigger(MinEventTypes.onSelfItemActivate))
			{
				if (!itemValue.Activated)
				{
					itemValue.FireEvent(MinEventTypes.onSelfItemDeactivate, m_entity.MinEventContext);
				}
				else
				{
					itemValue.FireEvent(MinEventTypes.onSelfItemActivate, m_entity.MinEventContext);
				}
			}
			for (int j = 0; j < itemValue.ModificationCount; j++)
			{
				ItemValue modification = itemValue.GetModification(j);
				if (modification != null && modification.ItemClass != null && modification.ItemClass.HasTrigger(MinEventTypes.onSelfItemActivate))
				{
					m_entity.MinEventContext.ItemValue = modification;
					if (!modification.Activated)
					{
						modification.FireEvent(MinEventTypes.onSelfItemDeactivate, m_entity.MinEventContext);
					}
					else
					{
						modification.FireEvent(MinEventTypes.onSelfItemActivate, m_entity.MinEventContext);
					}
				}
			}
		}
		slotsChangedFlags = 0;
		m_entity.IsEquipping = false;
	}

	public void Update()
	{
		if (!(Time.time - lastUpdateTime >= 1f))
		{
			return;
		}
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty())
			{
				m_entity.MinEventContext.ItemValue = itemValue;
				itemValue.FireEvent(MinEventTypes.onSelfEquipUpdate, m_entity.MinEventContext);
			}
		}
		lastUpdateTime = Time.time;
	}

	public void SetPreferredItemSlot(int _slot, ItemValue _itemValue)
	{
		if (_slot >= 0 && _slot < preferredItemSlots.Length)
		{
			preferredItemSlots[_slot] = _itemValue.type;
		}
	}

	public int PreferredItemSlot(ItemValue _itemValue)
	{
		for (int i = 0; i < preferredItemSlots.Length; i++)
		{
			if (_itemValue.type == preferredItemSlots[i])
			{
				return i;
			}
		}
		return -1;
	}

	public int PreferredItemSlot(ItemStack _itemStack)
	{
		for (int i = 0; i < preferredItemSlots.Length; i++)
		{
			if (_itemStack.itemValue.type == preferredItemSlots[i])
			{
				return i;
			}
		}
		return -1;
	}

	public void Write(PooledBinaryWriter writer, StreamModeWrite _eStreamMode)
	{
		writer.Write((byte)6);
		itemGrid.Write(writer, _eStreamMode);
		for (int i = 0; i < m_cosmeticSlots.Length; i++)
		{
			if (m_cosmeticSlots[i] == null)
			{
				writer.Write(0);
			}
			else
			{
				writer.Write(CosmeticMappingStringID[m_cosmeticSlots[i].GetItemName()]);
			}
		}
		writer.Write(m_unlockedCosmetics.Count);
		for (int j = 0; j < m_unlockedCosmetics.Count; j++)
		{
			writer.Write(m_unlockedCosmetics[j]);
		}
	}

	public static Equipment Read(PooledBinaryReader reader, StreamModeRead _eStreamMode)
	{
		Equipment equipment = new Equipment();
		equipment.ReadInto(reader, _eStreamMode);
		return equipment;
	}

	public void ReadInto(PooledBinaryReader reader, StreamModeRead _eStreamMode)
	{
		int num = reader.ReadByte();
		bool flag = m_entity;
		if (flag)
		{
			m_entity.IsEquipping = true;
			for (int i = 0; i < itemGrid.Length; i++)
			{
				TeardownSlot(i);
			}
		}
		int num2 = itemGrid.Length;
		if (num <= 2)
		{
			num2 = 5;
		}
		else if (num <= 3)
		{
			num2 = 8;
		}
		else if (num <= 5)
		{
			num2 = 12;
		}
		if (num >= 5)
		{
			itemGrid.ReadInto(reader, _eStreamMode);
			List<ItemStack> list = itemGrid.Resize(new Vector2i(13, 1));
			if (list != null)
			{
				Log.Warning($"[Equipment] Save holds {list.Count} slot(s) past EquipmentSlots.Count; contents discarded.");
			}
		}
		else
		{
			ItemStack[] array = new ItemStack[itemGrid.Length];
			for (int j = 0; j < num2; j++)
			{
				ItemValue itemValue = ItemValue.ReadOrNull(reader);
				if (itemValue != null && !itemValue.IsEmpty())
				{
					array[j] = new ItemStack(itemValue, 1);
				}
			}
			itemGrid.SetItems(array, _fireSlotChanged: false);
		}
		if (num >= 2)
		{
			for (int k = 0; k < num2; k++)
			{
				int num3 = reader.ReadInt32();
				if (num3 == 0)
				{
					m_cosmeticSlots[k] = null;
					continue;
				}
				if (CosmeticMappingIDString.TryGetValue(num3, out var _))
				{
					m_cosmeticSlots[k] = ItemClass.GetItemClass(CosmeticMappingIDString[num3]);
					continue;
				}
				m_cosmeticSlots[k] = null;
				Log.Warning($"[Equipment] Unknown cosmetic id {num3} in slot {k}; slot cleared. The save or packet was written by a build with different cosmetic ids.");
			}
			m_unlockedCosmetics.Clear();
			int num4 = reader.ReadInt32();
			for (int l = 0; l < num4; l++)
			{
				m_unlockedCosmetics.Add(reader.ReadInt32());
			}
		}
		if (flag)
		{
			for (int m = 0; m < itemGrid.Length; m++)
			{
				BuildSlot(m);
			}
			OnEquipmentChanged();
			m_entity.IsEquipping = false;
			FireEventsForSetSlots();
			if (m_entity.emodel is EModelSDCS eModelSDCS)
			{
				eModelSDCS.UpdateEquipment();
			}
			FireEventsForChangedSlots();
		}
	}

	public virtual bool ReturnItem(ItemStack _itemStack)
	{
		int num = PreferredItemSlot(_itemStack);
		if (num < 0 || num >= itemGrid.Length)
		{
			return false;
		}
		if (itemGrid[num].IsEmpty())
		{
			SetSlotItem(num, _itemStack.itemValue);
			return true;
		}
		return false;
	}

	public void InitializeEquipmentTransforms()
	{
		FireEventsForSlots(MinEventTypes.onSelfEquipStop);
		FireEventsForSlots(MinEventTypes.onSelfEquipStart);
		slotsSetFlags = 0;
		slotsChangedFlags = -1;
		FireEventsForChangedSlots();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void AddArmorGroup(string armorGroup, int quality)
	{
		if (ArmorGroupEquipped.ContainsKey(armorGroup))
		{
			ArmorGroupInfo armorGroupInfo = ArmorGroupEquipped[armorGroup];
			armorGroupInfo.Count++;
			if (armorGroupInfo.LowestQuality > quality)
			{
				armorGroupInfo.LowestQuality = quality;
			}
		}
		else
		{
			ArmorGroupEquipped[armorGroup] = new ArmorGroupInfo
			{
				Count = 1,
				LowestQuality = quality
			};
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void ResetArmorGroups()
	{
		ArmorGroupEquipped.Clear();
		for (int i = 0; i < itemGrid.Length; i++)
		{
			ItemValue itemValue = itemGrid[i].itemValue;
			if (!itemValue.IsEmpty() && itemValue.ItemClass is ItemClassArmor itemClassArmor)
			{
				for (int j = 0; j < itemClassArmor.ArmorGroup.Length; j++)
				{
					AddArmorGroup(itemClassArmor.ArmorGroup[j], itemValue.Quality);
				}
			}
		}
	}

	public int GetArmorGroupCount(string armorGroup)
	{
		if (ArmorGroupEquipped.ContainsKey(armorGroup))
		{
			return ArmorGroupEquipped[armorGroup].Count;
		}
		return 0;
	}

	public int GetArmorGroupLowestQuality(string armorGroup)
	{
		if (ArmorGroupEquipped.ContainsKey(armorGroup))
		{
			return ArmorGroupEquipped[armorGroup].LowestQuality;
		}
		return 0;
	}

	public static void AddCosmeticMapping(int ID, string name)
	{
		CosmeticMappingIDString.Add(ID, name);
		CosmeticMappingStringID.Add(name, ID);
	}

	public static void SetupCosmeticMapping()
	{
		CosmeticMappingIDString.Clear();
		CosmeticMappingStringID.Clear();
		AddCosmeticMapping(-1, "missingItem");
		AddCosmeticMapping(1, "armorPrimitiveHelmet");
		AddCosmeticMapping(2, "armorPrimitiveOutfit");
		AddCosmeticMapping(3, "armorPrimitiveGloves");
		AddCosmeticMapping(4, "armorPrimitiveBoots");
		AddCosmeticMapping(5, "armorLumberjackHelmet");
		AddCosmeticMapping(6, "armorLumberjackOutfit");
		AddCosmeticMapping(7, "armorLumberjackGloves");
		AddCosmeticMapping(8, "armorLumberjackBoots");
		AddCosmeticMapping(9, "armorPreacherHelmet");
		AddCosmeticMapping(10, "armorPreacherOutfit");
		AddCosmeticMapping(11, "armorPreacherGloves");
		AddCosmeticMapping(12, "armorPreacherBoots");
		AddCosmeticMapping(13, "armorRogueHelmet");
		AddCosmeticMapping(14, "armorRogueOutfit");
		AddCosmeticMapping(15, "armorRogueGloves");
		AddCosmeticMapping(16, "armorRogueBoots");
		AddCosmeticMapping(17, "armorAthleticHelmet");
		AddCosmeticMapping(18, "armorAthleticOutfit");
		AddCosmeticMapping(19, "armorAthleticGloves");
		AddCosmeticMapping(20, "armorAthleticBoots");
		AddCosmeticMapping(21, "armorEnforcerHelmet");
		AddCosmeticMapping(22, "armorEnforcerOutfit");
		AddCosmeticMapping(23, "armorEnforcerGloves");
		AddCosmeticMapping(24, "armorEnforcerBoots");
		AddCosmeticMapping(25, "armorFarmerHelmet");
		AddCosmeticMapping(26, "armorFarmerOutfit");
		AddCosmeticMapping(27, "armorFarmerGloves");
		AddCosmeticMapping(28, "armorFarmerBoots");
		AddCosmeticMapping(29, "armorBikerHelmet");
		AddCosmeticMapping(30, "armorBikerOutfit");
		AddCosmeticMapping(31, "armorBikerGloves");
		AddCosmeticMapping(32, "armorBikerBoots");
		AddCosmeticMapping(33, "armorScavengerHelmet");
		AddCosmeticMapping(34, "armorScavengerOutfit");
		AddCosmeticMapping(35, "armorScavengerGloves");
		AddCosmeticMapping(36, "armorScavengerBoots");
		AddCosmeticMapping(37, "armorRangerHelmet");
		AddCosmeticMapping(38, "armorRangerOutfit");
		AddCosmeticMapping(39, "armorRangerGloves");
		AddCosmeticMapping(40, "armorRangerBoots");
		AddCosmeticMapping(41, "armorCommandoHelmet");
		AddCosmeticMapping(42, "armorCommandoOutfit");
		AddCosmeticMapping(43, "armorCommandoGloves");
		AddCosmeticMapping(44, "armorCommandoBoots");
		AddCosmeticMapping(45, "armorAssassinHelmet");
		AddCosmeticMapping(46, "armorAssassinOutfit");
		AddCosmeticMapping(47, "armorAssassinGloves");
		AddCosmeticMapping(48, "armorAssassinBoots");
		AddCosmeticMapping(49, "armorMinerHelmet");
		AddCosmeticMapping(50, "armorMinerOutfit");
		AddCosmeticMapping(51, "armorMinerGloves");
		AddCosmeticMapping(52, "armorMinerBoots");
		AddCosmeticMapping(53, "armorNomadHelmet");
		AddCosmeticMapping(54, "armorNomadOutfit");
		AddCosmeticMapping(55, "armorNomadGloves");
		AddCosmeticMapping(56, "armorNomadBoots");
		AddCosmeticMapping(57, "armorNerdHelmet");
		AddCosmeticMapping(58, "armorNerdOutfit");
		AddCosmeticMapping(59, "armorNerdGloves");
		AddCosmeticMapping(60, "armorNerdBoots");
		AddCosmeticMapping(61, "armorRaiderHelmet");
		AddCosmeticMapping(62, "armorRaiderOutfit");
		AddCosmeticMapping(63, "armorRaiderGloves");
		AddCosmeticMapping(64, "armorRaiderBoots");
		AddCosmeticMapping(65, "armorDesertHelmet");
		AddCosmeticMapping(66, "armorDesertOutfit");
		AddCosmeticMapping(67, "armorDesertGloves");
		AddCosmeticMapping(68, "armorDesertBoots");
		AddCosmeticMapping(69, "armorHoarderHelmet");
		AddCosmeticMapping(70, "armorHoarderOutfit");
		AddCosmeticMapping(71, "armorHoarderGloves");
		AddCosmeticMapping(72, "armorHoarderBoots");
		AddCosmeticMapping(73, "armorMarauderHelmet");
		AddCosmeticMapping(74, "armorMarauderOutfit");
		AddCosmeticMapping(75, "armorMarauderGloves");
		AddCosmeticMapping(76, "armorMarauderBoots");
		AddCosmeticMapping(77, "armorCrimsonWarlordHelmet");
		AddCosmeticMapping(78, "armorCrimsonWarlordOutfit");
		AddCosmeticMapping(79, "armorCrimsonWarlordGloves");
		AddCosmeticMapping(80, "armorCrimsonWarlordBoots");
		AddCosmeticMapping(81, "armorSamuraiHelmet");
		AddCosmeticMapping(82, "armorSamuraiOutfit");
		AddCosmeticMapping(83, "armorSamuraiGloves");
		AddCosmeticMapping(84, "armorSamuraiBoots");
		AddCosmeticMapping(85, "armorPimpHatBlueHelmet");
		AddCosmeticMapping(86, "armorPimpHatPurpleHelmet");
		AddCosmeticMapping(87, "armorWatcherHelmet");
		AddCosmeticMapping(88, "armorWatcherOutfit");
		AddCosmeticMapping(89, "armorWatcherGloves");
		AddCosmeticMapping(90, "armorWatcherBoots");
		AddCosmeticMapping(91, "armorCrackABookHelmet");
		AddCosmeticMapping(92, "armorCrackABookOutfit");
		AddCosmeticMapping(93, "armorMoPowerHelmet");
		AddCosmeticMapping(94, "armorMoPowerOutfit");
		AddCosmeticMapping(95, "armorPassNGasHelmet");
		AddCosmeticMapping(96, "armorPassNGasOutfit");
		AddCosmeticMapping(99, "armorSavageCountryHelmet");
		AddCosmeticMapping(100, "armorSavageCountryOutfit");
		AddCosmeticMapping(101, "armorShamwayHelmet");
		AddCosmeticMapping(102, "armorShamwayOutfit");
		AddCosmeticMapping(107, "armorPirateHelmet");
		AddCosmeticMapping(108, "armorPirateOutfit");
		AddCosmeticMapping(109, "armorPirateGloves");
		AddCosmeticMapping(110, "armorPirateBoots");
		AddCosmeticMapping(111, "armorHellreaverHelmet");
		AddCosmeticMapping(112, "armorHellreaverOutfit");
		AddCosmeticMapping(113, "armorHellreaverGloves");
		AddCosmeticMapping(114, "armorHellreaverBoots");
		AddCosmeticMapping(115, "armorMonsterMaskHelmet");
		AddCosmeticMapping(116, "armorVampireMaskHelmet");
		AddCosmeticMapping(117, "armorWerewolfMaskHelmet");
		AddCosmeticMapping(118, "armorZombieMaskHelmet");
		AddCosmeticMapping(119, "armorInspectorMaskHelmet");
		AddCosmeticMapping(120, "armorNobleThiefMaskHelmet");
		AddCosmeticMapping(121, "armorPennyPincherMaskHelmet");
		AddCosmeticMapping(122, "armorTheHatterMaskHelmet");
		AddCosmeticMapping(123, "armorClassicSurvivorHelmet");
		AddCosmeticMapping(124, "armorClassicSurvivorOutfit");
		AddCosmeticMapping(125, "armorClassicSurvivorBoots");
		AddCosmeticMapping(126, "armorSantaHatHelmet");
		AddCosmeticMapping(127, "armorButcherHelmet");
		AddCosmeticMapping(128, "armorButcherOutfit");
		AddCosmeticMapping(129, "armorButcherGloves");
		AddCosmeticMapping(130, "armorButcherBoots");
		AddCosmeticMapping(131, "armorElfHatHelmet");
		AddCosmeticMapping(132, "armorReindeerHatHelmet");
		AddCosmeticMapping(133, "armorSnowmanHatHelmet");
		AddCosmeticMapping(134, "armorTreeHatHelmet");
		AddCosmeticMapping(135, "armorWinterHelmet");
		AddCosmeticMapping(136, "armorWinterOutfit");
		AddCosmeticMapping(137, "armorWinterGloves");
		AddCosmeticMapping(138, "armorWinterBoots");
		AddCosmeticMapping(139, "armorWorkingStiffHelmet");
		AddCosmeticMapping(140, "armorWorkingStiffOutfit");
		AddCosmeticMapping(141, "armorWorkingStiffGloves");
		AddCosmeticMapping(142, "armorWorkingStiffBoots");
		AddCosmeticMapping(143, "armorCasualOutfit");
		AddCosmeticMapping(144, "armorCasualGloves");
		AddCosmeticMapping(145, "armorCasualBoots");
		AddCosmeticMapping(146, "armorBeachHelmet");
		AddCosmeticMapping(147, "armorBeachOutfit");
		AddCosmeticMapping(148, "armorBeachGloves");
		AddCosmeticMapping(149, "armorBeachBoots");
		AddCosmeticMapping(150, "armorBeachHelmet02");
		AddCosmeticMapping(151, "armorBigbeakHelmet");
		AddCosmeticMapping(152, "armorBigbeakOutfit");
		AddCosmeticMapping(153, "armorBigbeakGloves");
		AddCosmeticMapping(154, "armorBigbeakBoots");
		AddCosmeticMapping(155, "armorKegBreakerHelmet");
		AddCosmeticMapping(156, "armorKegBreakerOutfit");
		AddCosmeticMapping(157, "armorKegBreakerGloves");
		AddCosmeticMapping(158, "armorKegBreakerBoots");
		CosmeticSetRegistrar.RegisterCosmeticMappings();
	}
}
