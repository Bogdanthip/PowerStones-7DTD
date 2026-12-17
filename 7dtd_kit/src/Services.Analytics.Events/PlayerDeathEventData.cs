using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("QuestAdded")]
public class PlayerDeathEventData : BaseEventData
{
	public struct EngagedEnemyData
	{
		[JsonProperty(PropertyName = "entity_id")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public string EntityId { get; set; }

		[JsonProperty(PropertyName = "count")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public int Count { get; set; }
	}

	public struct ActiveConditionData
	{
		[JsonProperty(PropertyName = "condition_name")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public string ConditionName { get; set; }
	}

	public struct PlayerStateData
	{
		[JsonProperty(PropertyName = "max_stamina")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float MaxStamina { get; set; }

		[JsonProperty(PropertyName = "current_stamina")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float CurrentStamina { get; set; }

		[JsonProperty(PropertyName = "max_health")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float MaxHealth { get; set; }

		[JsonProperty(PropertyName = "current_health")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float CurrentHealth { get; set; }

		[JsonProperty(PropertyName = "max_water")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float MaxWater { get; set; }

		[JsonProperty(PropertyName = "current_water")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float CurrentWater { get; set; }

		[JsonProperty(PropertyName = "max_food")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float MaxFood { get; set; }

		[JsonProperty(PropertyName = "current_food")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float CurrentFood { get; set; }

		[JsonProperty(PropertyName = "temperature")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public float Temperature { get; set; }
	}

	public struct PlayerInventoryData
	{
		[field: PublicizedFrom(EAccessModifier.Private)]
		public object Inventory { get; set; }

		[field: PublicizedFrom(EAccessModifier.Private)]
		public object Toolbelt { get; set; }

		[field: PublicizedFrom(EAccessModifier.Private)]
		public object Gear { get; set; }
	}

	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
	public struct InventoryItemData
	{
		[field: PublicizedFrom(EAccessModifier.Private)]
		public int Slot { get; set; }

		[field: PublicizedFrom(EAccessModifier.Private)]
		public bool? IsEncumberedSlot { get; set; }

		[field: PublicizedFrom(EAccessModifier.Private)]
		public string ObjectName { get; set; }

		[field: PublicizedFrom(EAccessModifier.Private)]
		public int Quantity { get; set; }

		[field: PublicizedFrom(EAccessModifier.Private)]
		public float Durability { get; set; }
	}

	public const float EngagedFoeRange = 10f;

	[JsonProperty(PropertyName = "cause_of_death_buff_id")]
	[Description("If the death is caused by a buff, this is the buff's id")]
	public string CauseOfDeathBuffId;

	[JsonProperty(PropertyName = "cause_of_death_item_id")]
	[Description("If the death is caused by an item, this is the item's id")]
	public string CauseOfDeathItemId;

	[JsonProperty(PropertyName = "cause_of_death_entity_id")]
	[Description("This is the id of the entity that caused the death")]
	public string CauseOfDeathEntityId;

	[JsonProperty(PropertyName = "death_penalty")]
	[Description("What the penalty for that death was: XP loss, None, etc.")]
	public string DeathPenalty;

	public override string EventType => "player_death";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Server identity")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Save/world identity")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "death_ts")]
	[Description("Time of event trigger")]
	[DateTimeFormat]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string DeathTimestamp { get; set; }

	[JsonProperty(PropertyName = "elapsed_time")]
	[Description("cumulative number of seconds online on this server at the time of death")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public uint ElapsedTime { get; set; }

	[JsonProperty(PropertyName = "cause_of_death")]
	[Description("the cause of death like heat, cold, the name of the disease, etc.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string CauseOfDeath { get; set; }

	[JsonProperty(PropertyName = "cause_of_death_provider_id")]
	[KrakenIdTransform("$.cause_of_death_provider_id")]
	[Description("If cause of death is another player, this is the player's provider id, otherwise this field is null")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string CauseOfDeathProviderId { get; set; }

	[JsonProperty(PropertyName = "damage_taken")]
	[Description("Damage value of ‘last hit'")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int DamageTaken { get; set; }

	[JsonProperty(PropertyName = "count_foes_engaged")]
	[Description("The enemies around the player when they die.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int CountFoesEngaged { get; set; }

	[JsonProperty(PropertyName = "foes_engaged")]
	[Description("List of enemies currently in combat with the player at the time of death")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public object FoesEngaged { get; set; }

	[JsonProperty(PropertyName = "active_conditions")]
	[Description("the list of conditions currently affecting the player, their duration, their damage_type and so on.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public object ActiveConditions { get; set; }

	[JsonProperty(PropertyName = "player_state")]
	[Description("For each of the character stats (Stamina, Health, Water, Food, Temperature):\n\nCurrent_Value (at the time of death), Max_Value,")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public object PlayerState { get; set; }

	[JsonProperty(PropertyName = "player_loc")]
	[Description("Coordinates of the player' location at the time of death.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PlayerLocation { get; set; }

	[JsonProperty(PropertyName = "biome_id")]
	[Description("Id of the biome where they died")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string BiomeId { get; set; }

	[JsonProperty(PropertyName = "biome_name")]
	[Description("name of the biome where they died")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string BiomeName { get; set; }

	[JsonProperty(PropertyName = "poi_id")]
	[Description("POI ID if player died in a POI otherwise use biome location as shown in the HUD.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PoiId { get; set; }

	[JsonProperty(PropertyName = "poi_name")]
	[Description("POI name if player died in a POI otherwise use biome location as shown in the HUD.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PoiName { get; set; }

	[JsonProperty(PropertyName = "party_loc")]
	[Description("Coordinates of the player's teammates at the time of their death.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public object PartyLoc { get; set; }

	[JsonProperty(PropertyName = "player_inventory")]
	[Description("backpack: what the player was holding in their backback at the time of death.\n\ntoolbelt: what the player was holding in their toolbet at the time of death.\n\ngear: what the player had equipped at the time of death.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public object PlayerInventory { get; set; }
}
