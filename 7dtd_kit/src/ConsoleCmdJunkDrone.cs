using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ConsoleCmdJunkDrone : ConsoleCmdAbstract
{
	public override bool IsExecuteOnClient => true;

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[2] { "junkDrone", "jd" };
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Local player junk drone commands.";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return buildHelpLog();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public string buildHelpLog()
	{
		string text = "JunkDrone help:" + Environment.NewLine;
		text = text + "[Client Commands]" + Environment.NewLine;
		text = text + "jd, log - logs out local player owned drones" + Environment.NewLine;
		text = text + "unstuck - triggers teleport to player" + Environment.NewLine;
		if (GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled))
		{
			text = text + "debuglog - toggles extended data logging" + Environment.NewLine;
			text = text + "clear - Clears local player drone type owned entities" + Environment.NewLine;
			text = text + "debugcam, dcam - toggles debug camera" + Environment.NewLine;
			text = text + "friendlyfire, ff - toggles friendly fire" + Environment.NewLine;
		}
		return text;
	}

	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		GameManager instance = GameManager.Instance;
		if (!instance)
		{
			return;
		}
		World world = instance.World;
		if (world == null)
		{
			return;
		}
		EntityPlayer entityPlayer = ((_senderInfo.RemoteClientInfo == null) ? world.GetPrimaryPlayer() : (world.GetEntity(_senderInfo.RemoteClientInfo.entityId) as EntityPlayer));
		if (!entityPlayer)
		{
			return;
		}
		if (_params.Count == 0)
		{
			Log.Out(logPlayerOwnedDrones(entityPlayer));
			return;
		}
		string text = _params[0];
		if (text.Equals("debuglog"))
		{
			DroneManager.DebugLogEnabled = !DroneManager.DebugLogEnabled;
			Log.Out("Drone debug log enabled: " + DroneManager.DebugLogEnabled);
		}
		else if (text.Equals("help"))
		{
			Log.Out(buildHelpLog());
		}
		else if (text.Equals("log"))
		{
			Log.Out(logPlayerOwnedDrones(entityPlayer));
		}
		else if (text.Equals("unstuck"))
		{
			List<OwnedEntityData> drones = getDrones(entityPlayer);
			if (drones.Count <= 0)
			{
				return;
			}
			EntityDrone entityDrone = GameManager.Instance.World.GetEntity(drones[0].Id) as EntityDrone;
			if (entityDrone != null)
			{
				entityDrone.DebugTeleportUnstuck();
				Log.Out("drone unstuck complete");
				return;
			}
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				entityDrone = DroneManager.Instance?.LoadDrone(drones[0].Id, GameManager.Instance.World);
				if ((bool)entityDrone)
				{
					entityDrone.DebugTeleportUnstuck();
					return;
				}
			}
			Log.Warning("Client drone unstuck failed. Try server side unstuck using command \"jds unstuck\"");
		}
		else if (text.Equals("clear"))
		{
			clearDronesForPlayer(entityPlayer);
			Log.Out("JunkDrone data cleared for {0}.", entityPlayer.EntityName);
		}
		else
		{
			if (!GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled))
			{
				return;
			}
			if (text.Equals("debugcam") || text.Equals("dcam"))
			{
				toggleDebugCam(entityPlayer);
			}
			else if (text.Equals("friendlyfire") || text.Equals("ff"))
			{
				List<OwnedEntityData> drones2 = getDrones(entityPlayer);
				if (drones2.Count > 0)
				{
					EntityDrone entityDrone2 = GameManager.Instance.World.GetEntity(drones2[0].Id) as EntityDrone;
					entityDrone2.DebugToggleFriendlyFire();
					Log.Out("JunkDrone friendlyfire {0}", entityDrone2.DebugFrendlyFireEnabled);
				}
			}
			else if (text.Equals("debugrecon") || text.Equals("drc"))
			{
				List<OwnedEntityData> drones3 = getDrones(entityPlayer);
				if (drones3.Count > 0)
				{
					EntityDrone entityDrone3 = GameManager.Instance.World.GetEntity(drones3[0].Id) as EntityDrone;
					entityDrone3.DebugToggleDebugCamera();
					Log.Out("JunkDrone debugcam {0}", entityDrone3.IsDebugCameraEnabled);
				}
			}
			else if (text.Equals("debug"))
			{
				EntityDrone.DebugModeEnabled = !EntityDrone.DebugModeEnabled;
				List<OwnedEntityData> drones4 = getDrones(entityPlayer);
				if (drones4.Count > 0)
				{
					(GameManager.Instance.World.GetEntity(drones4[0].Id) as EntityDrone).SetDebugCameraEnabled(EntityDrone.DebugModeEnabled);
				}
				Log.Out("drone debug mode enabled: " + EntityDrone.DebugModeEnabled);
			}
			else if (text.Equals("teir"))
			{
				toggleDebugCam(entityPlayer);
				toggleEnemiesInRange(entityPlayer);
			}
			else if (text.Equals("eir"))
			{
				toggleEnemiesInRange(entityPlayer);
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public List<OwnedEntityData> getDrones(EntityPlayer player)
	{
		if ((bool)player)
		{
			return player.GetOwnedEntities(EntityClass.junkDroneClass);
		}
		return null;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void toggleDebugCam(EntityPlayer player)
	{
		List<OwnedEntityData> drones = getDrones(player);
		if (drones.Count > 0)
		{
			EntityDrone entityDrone = GameManager.Instance.World.GetEntity(drones[0].Id) as EntityDrone;
			entityDrone.DebugToggleDebugCamera();
			Log.Out("JunkDrone debugcam {0}", entityDrone.IsDebugCameraEnabled);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public string logPlayerOwnedDrones(EntityPlayer player)
	{
		string empty = string.Empty;
		int num = 0;
		List<OwnedEntityData> drones = getDrones(player);
		string text = string.Empty;
		for (int i = 0; i < drones.Count; i++)
		{
			OwnedEntityData ownedEntityData = drones[i];
			if (ownedEntityData != null && EntityClass.list[ownedEntityData.ClassId].entityClassName.ContainsCaseInsensitive("entityJunkDrone"))
			{
				text = text + string.Format("entityId: {0}, classId: {1}, lastKnownPosition: {2}", ownedEntityData.Id, EntityClass.GetEntityClassName(ownedEntityData.ClassId), ownedEntityData.hasLastKnownPosition ? ownedEntityData.LastKnownPosition.ToString() : "none") + Environment.NewLine;
				num++;
			}
		}
		return empty + string.Format("[{0} - count({1})]" + Environment.NewLine + "{2}", player.EntityName, num, text);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void clearDronesForPlayer(EntityPlayer player)
	{
		List<OwnedEntityData> drones = getDrones(player);
		for (int i = 0; i < drones.Count; i++)
		{
			player.RemoveOwnedEntity(drones[i]);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void toggleEnemiesInRange(EntityPlayer player)
	{
		List<OwnedEntityData> drones = getDrones(player);
		if (drones.Count > 0)
		{
			EntityDrone entityDrone = GameManager.Instance.World.GetEntity(drones[0].Id) as EntityDrone;
			entityDrone.DebugEnemiesInRange = !entityDrone.DebugEnemiesInRange;
			Log.Out("JunkDrone DebugEnemiesInRange {0}", entityDrone.DebugEnemiesInRange);
		}
	}
}
