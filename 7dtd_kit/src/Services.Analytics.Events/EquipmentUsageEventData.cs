using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("Equipment Usage")]
public class EquipmentUsageEventData : BaseEventData
{
	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
	public readonly struct ModificationData(string name, int? quality)
	{
		[JsonConverter(typeof(TruncateStringSerializerConverter))]
		public readonly string Name = name;

		public readonly int? Quality = quality;
	}

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server, null if not in one")]
	public string ServerId;

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	public string SaveId;

	[JsonProperty(PropertyName = "equipment_change_ts")]
	[Description("The moment when the player equipped the item")]
	[DateTimeFormat]
	public string EquipmentChangeTimestamp;

	[JsonProperty(PropertyName = "player_level")]
	[Description("The current level of the player at the time of equipping the item")]
	public int PlayerLevel;

	[JsonProperty(PropertyName = "personal_game_stage")]
	[Description("The current personal  game Stage of the player at the time of equipping the item")]
	public int PersonalGameStage;

	[JsonProperty(PropertyName = "source")]
	[Description("The source from which the item came")]
	public string Source;

	[JsonProperty(PropertyName = "equipment_name")]
	[Description("The name of the item (truncated to the first 50 characters)")]
	[JsonConverter(typeof(TruncateStringSerializerConverter))]
	public string EquipmentName;

	[JsonProperty(PropertyName = "equipment_slot")]
	[Description("The slot where the equipment goes")]
	public string EquipmentSlot;

	[JsonProperty(PropertyName = "equipment_tags")]
	[Description("The list of tags on the item")]
	public object EquipmentTags;

	[JsonProperty(PropertyName = "quality")]
	[Description("The quality of the Item")]
	public int? Quality;

	[JsonProperty(PropertyName = "mod_slots")]
	[Description("Name and quality of the equipped mods")]
	public IEnumerable<ModificationData> ModSlots;

	[JsonProperty(PropertyName = "passive_effects")]
	[Description("An object containing of the passive effects on the item")]
	public object PassiveEffects;

	[JsonProperty(PropertyName = "stats")]
	[Description("List of boosted stats on the item and their values")]
	public object Stats;

	[JsonProperty(PropertyName = "current_degradation")]
	[Description("Current level of degradation on the item")]
	public float? CurrentDegradation;

	[JsonProperty(PropertyName = "previous_equipment")]
	[Description("The name of the item that replaced by the new piece (truncated to the first 50 characters). NULL if previously no equipment")]
	[JsonConverter(typeof(TruncateStringSerializerConverter))]
	public string PreviousEquipment;

	public override string EventType => "equipment_usage";
}
