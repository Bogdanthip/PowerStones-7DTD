using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("ToolBeltUsageEvent")]
public class ToolBeltUsageEventData : BaseEventData
{
	public enum ChangeTypes
	{
		RemovedCrafting,
		AddedCrafting,
		RemovedConsumedStack,
		RemovedDropped,
		AddedInventory,
		RemovedInventory,
		ChangedMod,
		TwitchAction,
		RemovedScrap,
		AddedLoot,
		RemovedWear,
		ChangeDye
	}

	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
	public readonly struct ModificationData(string name, int? quality)
	{
		[JsonConverter(typeof(TruncateStringSerializerConverter))]
		public readonly string Name = name;

		public readonly int? Quality = quality;
	}

	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
	public readonly struct StatsData(string name)
	{
		[JsonConverter(typeof(TruncateStringSerializerConverter))]
		public readonly string StatName = name;
	}

	[JsonProperty(PropertyName = "toolbelt_change_ts")]
	[Description("The moment when the player equipped or removed the item.")]
	[DateTimeFormat]
	public string ToolbeltChangeTimestamp;

	[JsonProperty(PropertyName = "player_level")]
	[Description("The current level of the player at the time of equipping the item.")]
	public int PlayerLevel;

	[JsonProperty(PropertyName = "personal_game_stage")]
	[Description("The current personal game Stage of the player at the time of equipping the item.")]
	public int PersonalGameStage;

	[JsonProperty(PropertyName = "toolbelt_slot")]
	[Description("the index number of the slot")]
	public int ToolbeltSlot;

	[JsonProperty(PropertyName = "item_name")]
	[Description("the name of the item being equipped (watch out of localization)")]
	public string ItemName;

	[JsonProperty(PropertyName = "stats_enhanced")]
	[Description("List of stats enhanced on the item")]
	public object StatsEnhanced;

	[JsonProperty(PropertyName = "passive_effects")]
	[Description("An object containing of the passive effects on the item")]
	public object PassiveEffects;

	[JsonProperty(PropertyName = "quality")]
	[Description("the quality of the item. Can be null")]
	public int? Quality;

	[JsonProperty(PropertyName = "mod_slots")]
	[Description("Mods on the item")]
	public IEnumerable<ModificationData> ModSlots;

	[JsonProperty(PropertyName = "tags")]
	[Description("the list of tags on the item (Not localized value)")]
	public object Tags;

	[JsonProperty(PropertyName = "current_degradation")]
	[Description("The current level of degradation on the item")]
	public float? CurrentDegradation;

	[JsonProperty(PropertyName = "item_type")]
	[Description("The item type")]
	public string ItemType;

	[JsonProperty(PropertyName = "stack_size")]
	[Description("The stack size")]
	public int? StackSize;

	[JsonProperty(PropertyName = "previous_item_name")]
	[Description("The name of the item that was previously there ?")]
	public string PreviousItemName;

	[JsonProperty(PropertyName = "groups")]
	[Description("what is the item group")]
	public object Groups;

	[JsonProperty(PropertyName = "properties")]
	[Description("all property on the item")]
	public object Properties;

	[JsonProperty(PropertyName = "change_type")]
	[Description("The type of change that caused the toolbelt to update.")]
	public string ChangeType;

	public override string EventType => "toolbelt_usage";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }
}
