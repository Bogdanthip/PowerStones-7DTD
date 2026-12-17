using Newtonsoft.Json;

namespace Services.Analytics.GameLog;

public class DuplicateServerSessionEventData : BaseEventData
{
	[JsonIgnore]
	public bool ServerJoined;

	public int SessionCount;

	public bool HasEosClientId;

	public bool DedicatedServer;

	public string ServerAddress;

	public int ServerPort;

	public string ServerSessionId;

	public string UniqueId;

	public string ServerName;

	public override string EventType => "Sessions.Duplicate" + (ServerJoined ? "Joined" : "Found");

	public DuplicateServerSessionEventData(bool serverJoined, int sessionCount, bool hasEosClientId, bool dedicatedServer, string serverAddress, int serverPort, string serverSessionId, string uniqueId, string serverName)
	{
		ServerJoined = serverJoined;
		SessionCount = sessionCount;
		HasEosClientId = hasEosClientId;
		DedicatedServer = dedicatedServer;
		ServerAddress = serverAddress;
		ServerPort = serverPort;
		ServerSessionId = serverSessionId;
		UniqueId = uniqueId;
		ServerName = serverName;
	}
}
