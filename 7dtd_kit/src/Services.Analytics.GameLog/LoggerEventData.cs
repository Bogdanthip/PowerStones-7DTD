namespace Services.Analytics.GameLog;

public class LoggerEventData : BaseEventData
{
	public string Message;

	public string Trace;

	public string LogType;

	public readonly LoggerData Data;

	public override string EventType => "Logger." + LogType;

	public SdtdErrorCodes? ErrorCode => Data.ErrorCode;

	public string Context => Data.Context;

	public LoggerEventData(string message, string trace, string logType, in LoggerData data)
	{
		Message = message;
		Trace = trace;
		LogType = logType;
		Data = data;
	}
}
