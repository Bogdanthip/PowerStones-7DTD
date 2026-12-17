using System.Collections.Generic;
using UnityEngine;

public class ItemClassWildChicken : ItemClassHeldEntity
{
	public enum FullStressEvents
	{
		None,
		Random,
		DropChicken,
		AngryChicken,
		SpawnZombieHorde,
		SpawnMurderChickens,
		EnrageZombies
	}

	public static FullStressEvents FullStressEventType;

	[PublicizedFrom(EAccessModifier.Protected)]
	public int ZombieHordeGS = 15;

	[PublicizedFrom(EAccessModifier.Protected)]
	public int AngryChickenGS = 30;

	[PublicizedFrom(EAccessModifier.Protected)]
	public int MurderChickensGS = 100;

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropZombieHordeGS = "ZombieHordeGS";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropAngryChickenGS = "AngryChickenGS";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropMurderChickensGS = "MurderChickensGS";

	[PublicizedFrom(EAccessModifier.Private)]
	public List<FullStressEvents> StressEvents = new List<FullStressEvents>();

	public override void Init()
	{
		base.Init();
		Properties.ParseInt(PropZombieHordeGS, ref ZombieHordeGS);
		Properties.ParseInt(PropAngryChickenGS, ref AngryChickenGS);
		Properties.ParseInt(PropMurderChickensGS, ref MurderChickensGS);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool HandleFullStress(EntityPlayerLocal epl)
	{
		if (FullStressEvent != "")
		{
			GameEventManager.Current.HandleAction(FullStressEvent, null, epl, twitchActivated: false);
			return false;
		}
		FullStressEvents fullStressEvents = FullStressEventType;
		if (FullStressEventType == FullStressEvents.Random)
		{
			int gameStage = epl.gameStage;
			StressEvents.Clear();
			StressEvents.Add(FullStressEvents.DropChicken);
			if (gameStage >= ZombieHordeGS)
			{
				StressEvents.Add(FullStressEvents.SpawnZombieHorde);
			}
			if (gameStage >= AngryChickenGS)
			{
				StressEvents.Add(FullStressEvents.AngryChicken);
			}
			if (gameStage >= MurderChickensGS)
			{
				StressEvents.Add(FullStressEvents.SpawnMurderChickens);
			}
			Vector3 size = Vector3.one * 80f;
			List<Entity> entitiesInBounds = GameManager.Instance.World.GetEntitiesInBounds(epl, new Bounds(epl.position, size), _isAlive: true);
			for (int i = 0; i < entitiesInBounds.Count; i++)
			{
				if (entitiesInBounds[i] is EntityEnemy)
				{
					StressEvents.Add(FullStressEvents.EnrageZombies);
					break;
				}
			}
			fullStressEvents = StressEvents[epl.rand.RandomRange(0, StressEvents.Count)];
		}
		switch (fullStressEvents)
		{
		case FullStressEvents.AngryChicken:
			GameEventManager.Current.HandleAction("chicken_angry_chicken", null, epl, twitchActivated: false);
			epl.SetCVar(CVarUseAltVersion, 1f);
			return true;
		case FullStressEvents.DropChicken:
			GameEventManager.Current.HandleAction("chicken_drop_chicken", null, epl, twitchActivated: false);
			return true;
		case FullStressEvents.EnrageZombies:
			GameEventManager.Current.HandleAction("chicken_enrage_zombies", null, epl, twitchActivated: false);
			return true;
		case FullStressEvents.SpawnZombieHorde:
			GameEventManager.Current.HandleAction("chicken_zombie_horde", null, epl, twitchActivated: false);
			return true;
		case FullStressEvents.SpawnMurderChickens:
			GameEventManager.Current.HandleAction("chicken_murder_chicken", null, epl, twitchActivated: false);
			return true;
		default:
			return false;
		}
	}
}
