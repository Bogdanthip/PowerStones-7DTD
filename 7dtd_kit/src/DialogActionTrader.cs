using UnityEngine.Scripting;

[Preserve]
public class DialogActionTrader : BaseDialogAction
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const string cTraderRestock = "restock";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cTraderTrade = "trade";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cTraderResetQuests = "reset_quests";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cTraderResponseNevermind = "trader_response_nevermind";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneCommandUnstuck = "drone_commands_unstuck";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneStorage = "drone_storage";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneCommandFollow = "drone_command_follow";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneCommandStay = "drone_command_stay";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneDontHealAllies = "drone_dont_heal_allies";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneHealAllies = "drone_heal_allies";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneAttackModePassive = "drone_attack_mode_passive";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneAttackModeAggressive = "drone_attack_mode_aggressive";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneLightOn = "drone_light_on";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneLightOff = "drone_light_off";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string cDroneCommandHeal = "drone_command_heal";

	[PublicizedFrom(EAccessModifier.Private)]
	public string name = "";

	public override ActionTypes ActionType => ActionTypes.Trader;

	public override void PerformAction(EntityPlayer player)
	{
		LocalPlayerUI uIForPlayer = LocalPlayerUI.GetUIForPlayer(player as EntityPlayerLocal);
		EntityNPC respondent = uIForPlayer.xui.Dialog.Respondent;
		if (!(respondent != null))
		{
			return;
		}
		if (respondent is EntityTrader entityTrader)
		{
			if (ID.EqualsCaseInsensitive("restock"))
			{
				entityTrader.TraderData.lastInventoryUpdate = 0uL;
			}
			else if (ID.EqualsCaseInsensitive("trade"))
			{
				entityTrader.SetNextTraderWindow(EntityTrader.TraderWindowState.Trade);
				uIForPlayer.windowManager.CloseAllOpenModalWindows();
			}
			else if (ID.EqualsCaseInsensitive("reset_quests"))
			{
				entityTrader.ClearActiveQuests(player.entityId);
			}
			else if (ID.EqualsCaseInsensitive("drone_commands_unstuck"))
			{
				if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
				{
					DroneManager.Instance.RecoverDroneForPlayer(player);
				}
				else
				{
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageDroneRecoveryRequest>().Setup(player.entityId, ID));
				}
			}
		}
		if (respondent is EntityDrone entityDrone)
		{
			if (ID.EqualsCaseInsensitive("drone_storage"))
			{
				entityDrone.OpenStorageFromDialog(player);
			}
			else if (ID.EqualsCaseInsensitive("drone_command_follow") || ID.EqualsCaseInsensitive("drone_command_stay"))
			{
				entityDrone.ToggleOrderState();
			}
			else if (ID.EqualsCaseInsensitive("drone_dont_heal_allies") || ID.EqualsCaseInsensitive("drone_heal_allies"))
			{
				entityDrone.ToggleHealAllies();
			}
			else if (ID.EqualsCaseInsensitive("drone_attack_mode_passive") || ID.EqualsCaseInsensitive("drone_attack_mode_aggressive"))
			{
				entityDrone.ToggleAttackMode();
			}
			else if (ID.EqualsCaseInsensitive("drone_light_on") || ID.EqualsCaseInsensitive("drone_light_off"))
			{
				entityDrone.ToggleLightAction();
			}
			else if (ID.EqualsCaseInsensitive("drone_command_heal"))
			{
				entityDrone.HealRequest();
			}
			else if (ID.EqualsCaseInsensitive("trader_response_nevermind"))
			{
				entityDrone.ProcessDialog(ID);
			}
		}
	}
}
