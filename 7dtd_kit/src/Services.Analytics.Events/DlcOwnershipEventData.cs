using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("DLC Ownership")]
public class DlcOwnershipEventData : BaseEventData
{
	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
	public struct EntitlementData
	{
		public string Name;

		public string ID;

		public string AcquiredDate;
	}

	public override string EventType => "dlc_ownership";

	[JsonProperty(PropertyName = "dlc_owned")]
	[Description("Dlc owned by a player, Acquired data is steam only ")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public IEnumerable<EntitlementData> DlcOwned { get; set; }

	[JsonProperty(PropertyName = "is_family_share")]
	[Description("Is the user playing form a family library? (Steam Only)")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool? IsFamilyShare { get; set; }
}
