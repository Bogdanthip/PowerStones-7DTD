using System;
using Audio;
using Platform;
using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntrySell : BaseItemActionEntry
{
	[PublicizedFrom(EAccessModifier.Private)]
	public enum StateTypes
	{
		Normal,
		ItemNotSellable,
		ItemNotSellableVending,
		PriceTooLow,
		NotEnoughItems,
		NotBundleSize
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly bool isOwner;

	[PublicizedFrom(EAccessModifier.Private)]
	public StateTypes state;

	public ItemActionEntrySell(XUiController _controller)
		: base(_controller, "OVERRIDDEN BELOW", "OVERRIDDEN BELOW", GamepadShortCut.None, "")
	{
		if (_controller.xui.Trader.Trader is TileEntityVendingMachine tileEntityVendingMachine)
		{
			TraderInfo traderInfo = _controller.xui.Trader.TraderData.TraderInfo;
			bool playerOwned = traderInfo.PlayerOwned;
			bool rentable = traderInfo.Rentable;
			isOwner = (playerOwned | rentable) && tileEntityVendingMachine.IsUserAllowed(PlatformManager.InternalLocalUserIdentifier);
		}
		else
		{
			isOwner = false;
		}
		if (isOwner)
		{
			ActionName = Localization.Get("lblContextActionAdd");
			IconName = "ui_game_symbol_hand";
		}
		else
		{
			ActionName = Localization.Get("lblContextActionSell");
			IconName = "ui_game_symbol_coin";
		}
	}

	public override void RefreshEnabled()
	{
		IItemStackController itemStackController = (IItemStackController)ItemController;
		int count = itemStackController.InfoWindow.BuySellCounter.Count;
		state = StateTypes.Normal;
		if (isOwner)
		{
			ItemStack itemStack = itemStackController.ItemStack.Clone();
			if (count <= 0)
			{
				state = StateTypes.NotEnoughItems;
			}
			if (!itemStack.IsEmpty())
			{
				float num = (itemStack.itemValue.ItemClass.IsBlock() ? Block.list[itemStack.itemValue.type].EconomicValue : itemStack.itemValue.ItemClass.EconomicValue);
				if (!itemStack.itemValue.ItemClass.CanDrop() || num <= 0f)
				{
					state = StateTypes.ItemNotSellableVending;
				}
			}
		}
		else if (!itemStackController.ItemStack.IsEmpty())
		{
			ItemStack itemStack2 = itemStackController.ItemStack.Clone();
			ItemClass itemClass = itemStack2.itemValue.ItemClass;
			if (!(itemClass.IsBlock() ? Block.list[itemStack2.itemValue.type].SellableToTrader : itemClass.SellableToTrader))
			{
				state = StateTypes.ItemNotSellable;
			}
			else if (XUiM_Trader.GetSellPrice(ItemController.xui, itemStack2.itemValue, count, itemClass) <= 0)
			{
				state = StateTypes.PriceTooLow;
			}
		}
		Enabled = state == StateTypes.Normal;
	}

	public override void OnDisabledActivate()
	{
		EntityPlayerLocal entityPlayer = ItemController.xui.playerUI.entityPlayer;
		switch (state)
		{
		case StateTypes.ItemNotSellable:
		case StateTypes.PriceTooLow:
			GameManager.ShowTooltip(entityPlayer, Localization.Get("ttCannotSellItem"), _showImmediately: false, _pinTooltip: false, 0.5f);
			if (ItemController.xui.Trader.Trader is EntityTrader entityTrader)
			{
				entityTrader.PlayVoiceSetEntry("refuse", entityPlayer);
			}
			break;
		case StateTypes.ItemNotSellableVending:
			GameManager.ShowTooltip(entityPlayer, "You cannot sell this item.");
			break;
		}
		Manager.PlayInsidePlayerHead("ui_denied");
	}

	public override void OnActivated()
	{
		TraderData traderData = ItemController.xui.Trader.TraderData;
		try
		{
			EntityPlayerLocal entityPlayer = ItemController.xui.playerUI.entityPlayer;
			IItemStackController itemStackController = (IItemStackController)ItemController;
			ItemValue itemValue = itemStackController.ItemStack.itemValue;
			ItemClass forId = ItemClass.GetForId(itemStackController.ItemStack.itemValue.type);
			ItemValue item = ItemClass.GetItem(TraderInfo.CurrencyItem);
			if (itemStackController.ItemStack.IsEmpty() || forId == null)
			{
				return;
			}
			int num = (forId.IsBlock() ? Block.list[itemValue.type].EconomicBundleSize : forId.EconomicBundleSize);
			if (itemStackController.ItemStack.count < num)
			{
				GameManager.ShowTooltip(entityPlayer, string.Format(Localization.Get("ttItemCountNotBundleSize"), num));
				Manager.PlayInsidePlayerHead("ui_denied");
				return;
			}
			if (isOwner)
			{
				int count = itemStackController.InfoWindow.BuySellCounter.Count;
				if (itemStackController.ItemStack.itemValue.type == item.type)
				{
					if (traderData.AvailableMoney + count > 6 * traderData.TraderInfo.RentCost)
					{
						GameManager.ShowTooltip(entityPlayer, Localization.Get("ttVendingMachineMaxCoin"));
						Manager.PlayInsidePlayerHead("ui_denied");
						return;
					}
					traderData.AvailableMoney += count;
					ItemController.xui.Trader.TraderWindowGroup.RefreshTraderWindow();
				}
				else
				{
					int num2 = 50;
					if (traderData.PrimaryInventory.Count == num2)
					{
						int num3 = count;
						for (int i = 0; i < traderData.PrimaryInventory.Count; i++)
						{
							if (traderData.PrimaryInventory[i].Item.itemValue.type == itemStackController.ItemStack.itemValue.type)
							{
								int num4 = forId.MaxCount - traderData.PrimaryInventory[i].Item.count;
								num3 -= num4;
								if (num3 <= 0)
								{
									break;
								}
							}
						}
						if (num3 > 0)
						{
							GameManager.ShowTooltip(entityPlayer, Localization.Get("ttVendingMachineMaxItems"));
							Manager.PlayInsidePlayerHead("ui_denied");
							return;
						}
					}
					int num5 = count % num;
					if (num5 != 0)
					{
						GameManager.ShowTooltip(entityPlayer, string.Format(Localization.Get("ttItemCountNotBundleSize"), num));
						count -= num5;
						itemStackController.InfoWindow.BuySellCounter.Count = count;
						Manager.PlayInsidePlayerHead("ui_denied");
						return;
					}
					ItemStack stack = itemStackController.ItemStack.Clone();
					stack = ItemActionEntryScrap.HandleRemoveAmmo(stack, ItemController.xui);
					stack.count = count;
					traderData.AddToPrimaryInventory(stack, addedByPlayer: true);
				}
				ItemController.xui.Trader.TraderWindowGroup.RefreshTraderItems();
				Manager.PlayInsidePlayerHead("craft_place_item");
				itemStackController.ItemStack.count -= count;
				itemStackController.InfoWindow.BuySellCounter.MaxCount -= count;
				if (itemStackController.ItemStack.count == 0)
				{
					itemStackController.ItemStack = ItemStack.Empty;
					itemStackController.IsSelected = false;
				}
				else
				{
					itemStackController.ForceRefreshItemStack();
				}
				return;
			}
			int count2 = itemStackController.InfoWindow.BuySellCounter.Count;
			int primaryItemCount = traderData.GetPrimaryItemCount(itemStackController.ItemStack.itemValue);
			int num6 = forId.MaxCount * TraderInfo.TraderBuyLimit;
			int num7 = Math.Min(num6 - primaryItemCount, count2);
			if (num6 > 0 && num7 <= 0)
			{
				GameManager.ShowTooltip(entityPlayer, Localization.Get("ttCannotSellItem"));
				Manager.PlayInsidePlayerHead("ui_denied");
				return;
			}
			if (num6 > 0 && num7 != count2)
			{
				GameManager.ShowTooltip(entityPlayer, string.Format(Localization.Get("ttCanOnlySellAmount"), num7));
				itemStackController.InfoWindow.BuySellCounter.Count = num7;
				Manager.PlayInsidePlayerHead("ui_denied");
				return;
			}
			int num8 = num7 % num;
			if (num8 != 0)
			{
				GameManager.ShowTooltip(entityPlayer, string.Format(Localization.Get("ttItemCountNotBundleSize"), num));
				num7 -= num8;
				itemStackController.InfoWindow.BuySellCounter.Count = num7;
				Manager.PlayInsidePlayerHead("ui_denied");
				return;
			}
			ItemStack itemStack = itemStackController.ItemStack.Clone();
			int sellPrice = XUiM_Trader.GetSellPrice(ItemController.xui, itemStack.itemValue, count2, forId);
			XUiM_PlayerInventory playerInventory = ItemController.xui.PlayerInventory;
			ItemStack itemStack2 = new ItemStack(item.Clone(), sellPrice);
			itemStack.count = count2;
			int slotCount = itemStackController.xui.PlayerInventory.Backpack.SlotCount;
			int slotNumber = itemStackController.SlotNumber + ((itemStackController.StackLocation == XUiC_ItemStack.StackLocationTypes.ToolBelt) ? slotCount : 0);
			if (playerInventory.CanSwapItems(itemStack, itemStack2, slotNumber))
			{
				itemStack = ItemActionEntryScrap.HandleRemoveAmmo(itemStack, ItemController.xui);
				itemStackController.ItemStack.count -= count2;
				itemStackController.InfoWindow.BuySellCounter.MaxCount -= count2;
				if (itemStackController.ItemStack.count == 0)
				{
					itemStackController.ItemStack = ItemStack.Empty;
					itemStackController.IsSelected = false;
				}
				else
				{
					itemStackController.ForceRefreshItemStack();
				}
				traderData.AddToPrimaryInventory(itemStack, addedByPlayer: true);
				if (ItemController.xui.Trader.TraderWindowGroup != null)
				{
					ItemController.xui.Trader.TraderWindowGroup.RefreshTraderItems();
				}
				if (ItemController.xui.Trader.Trader is EntityTrader entityTrader)
				{
					QuestEventManager.Current.SoldItems(entityTrader.EntityName, count2);
					entityPlayer.Progression.AddLevelExp(Math.Max(Convert.ToInt32(sellPrice), 1), "_xpFromSelling", Progression.XPTypes.Selling);
				}
				playerInventory.AddItem(itemStack2, _playCollectSound: false);
				Manager.PlayInsidePlayerHead("ui_trader_purchase");
			}
			else
			{
				GameManager.ShowTooltip(entityPlayer, Localization.Get("ttNoSpaceForSelling"));
				Manager.PlayInsidePlayerHead("ui_denied");
			}
		}
		finally
		{
			traderData.SetModified(ItemController.xui.Trader.Trader);
		}
	}
}
