using Platform;

namespace Services.Analytics.GameLog;

public class KrakenAuthEventData : BaseEventData
{
	public string Provider = PlatformManager.NativePlatform?.PlatformIdentifier.ToStringCached();

	public string BasePath;

	public string Message;

	public SdtdErrorCodes? ErrorCode;

	public override string EventType => "KrakenAuth";
}
