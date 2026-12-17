using Services.Analytics.Events;

public class XUiM_AssembleItem : XUiModel
{
	public XUiC_AssembleWindow AssembleWindow;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack currentItem;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ItemStack currentItemStackController;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_EquipmentStack currentEquipmentStackController;

	public ItemStack CurrentItem
	{
		get
		{
			return currentItem;
		}
		set
		{
			currentItem = value;
			if (value != null)
			{
				SetPartCount();
			}
		}
	}

	public XUiC_ItemStack CurrentItemStackController
	{
		get
		{
			return currentItemStackController;
		}
		set
		{
			if (currentItemStackController != null)
			{
				currentItemStackController.AssembleLock = false;
			}
			currentItemStackController = value;
			if (currentItemStackController != null)
			{
				currentItemStackController.AssembleLock = true;
			}
		}
	}

	public XUiC_EquipmentStack CurrentEquipmentStackController
	{
		get
		{
			return currentEquipmentStackController;
		}
		set
		{
			currentEquipmentStackController = value;
		}
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int PartCount
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void SetPartCount()
	{
		PartCount = 0;
		for (int i = 0; i < CurrentItem.itemValue.ModificationCount; i++)
		{
			if (CurrentItem.itemValue.GetModification(i) == null)
			{
				CurrentItem.itemValue.SetModification(i, ItemValue.None);
			}
			if (!CurrentItem.itemValue.GetModification(i).IsEmpty())
			{
				PartCount++;
			}
		}
	}

	public void RefreshAssembleItem()
	{
		PartCount = 0;
		bool flag = false;
		for (int i = 0; i < CurrentItem.itemValue.ModificationCount; i++)
		{
			if (!CurrentItem.itemValue.GetModification(i).IsEmpty())
			{
				PartCount++;
			}
			else
			{
				flag = true;
			}
		}
		if (CurrentItemStackController != null)
		{
			Inventory inventory = ((CurrentItemStackController.StackLocation == XUiC_ItemStack.StackLocationTypes.ToolBelt) ? CurrentItemStackController.xui.PlayerInventory.Toolbelt : null);
			if (inventory != null)
			{
				inventory.ToolBeltChangeType = ToolBeltUsageEventData.ChangeTypes.ChangedMod;
			}
			CurrentItemStackController.ItemStack = CurrentItem;
			if (inventory != null)
			{
				inventory.ToolBeltChangeType = null;
			}
			CurrentItemStackController.AssembleLock = true;
		}
		if (currentEquipmentStackController != null)
		{
			currentEquipmentStackController.ItemStack = CurrentItem;
		}
		if (flag)
		{
			QuestEventManager.Current.AssembledItem(CurrentItem);
		}
	}

	public bool AddPartToItem(ItemStack _partStack, out ItemStack _resultStack)
	{
		if (CurrentItem == null || CurrentItem.IsEmpty())
		{
			_resultStack = _partStack;
			return false;
		}
		ItemClassModifier itemClassModifier = _partStack.itemValue.ItemClass as ItemClassModifier;
		if (itemClassModifier != null)
		{
			if (CurrentItem.itemValue.ItemClass.HasAnyTags(itemClassModifier.DisallowedTags))
			{
				_resultStack = _partStack;
				return false;
			}
			if (itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes))
			{
				for (int i = 0; i < CurrentItem.itemValue.CosmeticModCount; i++)
				{
					if (CurrentItem.itemValue.GetCosmeticMod(i) != null && CurrentItem.itemValue.GetCosmeticMod(i).ItemClass != null && CurrentItem.itemValue.GetCosmeticMod(i).ItemClass is ItemClassModifier itemClassModifier2 && itemClassModifier.ModifierTags.Test_AnySet(itemClassModifier2.ModifierTags))
					{
						_resultStack = _partStack;
						return false;
					}
				}
			}
			else
			{
				int num = 0;
				for (int j = 0; j < CurrentItem.itemValue.ModificationCount; j++)
				{
					if (CurrentItem.itemValue.GetModification(j) != null && CurrentItem.itemValue.GetModification(j).ItemClass != null && !itemClassModifier.HasAnyTags(EntityDrone.StorageModifierTags) && CurrentItem.itemValue.GetModification(j).ItemClass is ItemClassModifier itemClassModifier3 && itemClassModifier.ModifierTags.Test_AnySet(itemClassModifier3.ModifierTags))
					{
						num++;
					}
				}
				if (num >= itemClassModifier.MaxModsAllowed)
				{
					_resultStack = _partStack;
					return false;
				}
			}
		}
		if (CurrentItem.itemValue.ItemClass.HasAnyTags(itemClassModifier.InstallableTags))
		{
			if (itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes))
			{
				if (CurrentItem.itemValue.CosmeticModCount > 0)
				{
					for (int k = 0; k < CurrentItem.itemValue.CosmeticModCount; k++)
					{
						if (CurrentItem.itemValue.GetCosmeticMod(k) == null || CurrentItem.itemValue.GetCosmeticMod(k).IsEmpty())
						{
							float num2 = 1f - CurrentItem.itemValue.PercentUsesLeft;
							CurrentItem.itemValue.SetCosmeticMod(k, _partStack.itemValue.Clone());
							if (CurrentItemStackController != null)
							{
								XUiC_AssembleWindowGroup.GetWindowGroup(CurrentItemStackController.xui).ItemStack = CurrentItem;
							}
							if (currentEquipmentStackController != null)
							{
								XUiC_AssembleWindowGroup.GetWindowGroup(CurrentEquipmentStackController.xui).ItemStack = CurrentItem;
							}
							RefreshAssembleItem();
							if (CurrentItem.itemValue.MaxUseTimes > 0)
							{
								CurrentItem.itemValue.UseTimes = (int)(num2 * (float)CurrentItem.itemValue.MaxUseTimes);
							}
							UpdateAssembleWindow();
							_resultStack = ItemStack.Empty;
							return true;
						}
					}
				}
			}
			else if (CurrentItem.itemValue.ModificationCount > 0)
			{
				for (int l = 0; l < CurrentItem.itemValue.ModificationCount; l++)
				{
					if (CurrentItem.itemValue.GetModification(l) == null || CurrentItem.itemValue.GetModification(l).IsEmpty())
					{
						float num3 = 1f - CurrentItem.itemValue.PercentUsesLeft;
						CurrentItem.itemValue.SetModification(l, _partStack.itemValue.Clone());
						if (CurrentItemStackController != null)
						{
							XUiC_AssembleWindowGroup.GetWindowGroup(CurrentItemStackController.xui).ItemStack = CurrentItem;
						}
						if (currentEquipmentStackController != null)
						{
							XUiC_AssembleWindowGroup.GetWindowGroup(CurrentEquipmentStackController.xui).ItemStack = CurrentItem;
						}
						RefreshAssembleItem();
						if (CurrentItem.itemValue.MaxUseTimes > 0)
						{
							CurrentItem.itemValue.UseTimes = (int)(num3 * (float)CurrentItem.itemValue.MaxUseTimes);
						}
						UpdateAssembleWindow();
						_resultStack = ItemStack.Empty;
						return true;
					}
				}
			}
		}
		_resultStack = _partStack;
		return false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateAssembleWindow()
	{
		if (AssembleWindow != null)
		{
			AssembleWindow.ItemStack = CurrentItem;
			AssembleWindow.OnChanged();
		}
	}
}
