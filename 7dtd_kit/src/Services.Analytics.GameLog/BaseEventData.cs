using BhvrAnalyticsServices.Interfaces;
using Newtonsoft.Json;
using UnityEngine;

namespace Services.Analytics.GameLog;

[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore, MemberSerialization = MemberSerialization.OptOut)]
public abstract class BaseEventData : IGameLogEventData
{
	public string BuildVersion => Constants.cVersionInformation.LongString;

	[JsonIgnore]
	public abstract string EventType { get; }

	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SessionID
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	public string Platform => Application.platform.ToStringCached();

	public void SetSessionID(string sessionID)
	{
		SessionID = sessionID;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public BaseEventData()
	{
	}
}
