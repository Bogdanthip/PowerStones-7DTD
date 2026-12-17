using System;
using System.Xml.Linq;
using BhvrAnalyticsServices.Interfaces;
using UnityEngine;

namespace Services.Analytics.GameLog;

public static class Utils
{
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool _gameLogEnabled = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool _versionEnabled = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string PlatformDefault = "DEFAULT";

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string ElementPlatform = "platform";

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string ElementEnabled = "enabled";

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string ElementExcludedVersions = "excludedversions";

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string AttributeValue = "value";

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string AttributeName = "name";

	public static void EnableGameLogs()
	{
		Log.LogCallbacksExtendedData -= LogOnLogCallbacksGameLog;
		Log.LogCallbacksExtendedData += LogOnLogCallbacksGameLog;
		ServiceProvider.Instance.Get<IAnalyticsService>().GameLogsEnabled = true;
	}

	public static void DisableGameLogs()
	{
		Log.LogCallbacksExtendedData -= LogOnLogCallbacksGameLog;
		ServiceProvider.Instance.Get<IAnalyticsService>().GameLogsEnabled = false;
	}

	public static void UpdateConfig(XmlFile xmlFile)
	{
		XElement root = xmlFile.XmlDoc.Root;
		if (root == null)
		{
			Log.Out($"Could not load GameLog xml config from file {xmlFile}");
			return;
		}
		_versionEnabled = true;
		foreach (XElement item in root.Elements(ElementPlatform))
		{
			if (!item.TryGetAttribute(AttributeName, out var _result))
			{
				throw new XmlLoadException("GameLogConfig", item, "Platform node attribute 'name' missing");
			}
			if (!_result.Equals(PlatformDefault, StringComparison.OrdinalIgnoreCase) && !_result.Equals(Application.platform.ToStringCached(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			foreach (XElement item2 in item.Elements())
			{
				if (item2.Name == ElementEnabled)
				{
					_gameLogEnabled = item2.TryGetAttribute(AttributeValue, out var _result2) && _result2.Equals("true", StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					if (!(item2.Name == ElementExcludedVersions) || !item2.TryGetAttribute(AttributeValue, out var _result3))
					{
						continue;
					}
					string[] array = _result3.Split(",");
					foreach (string text in array)
					{
						if (Constants.cVersionInformation.SerializableString.ContainsCaseInsensitive(text.Trim()))
						{
							_versionEnabled = false;
							break;
						}
					}
				}
			}
		}
		if (_gameLogEnabled && _versionEnabled)
		{
			EnableGameLogs();
		}
		else
		{
			DisableGameLogs();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void LogOnLogCallbacksGameLog(string formattedMessage, string plainMessage, string trace, LogType type, DateTime timestamp, long uptime, in LoggerData data = default(LoggerData))
	{
		if (!Application.isEditor && type == LogType.Exception)
		{
			ServiceProvider.Instance.Get<IAnalyticsService>().LogGameLogEvent(new LoggerEventData(plainMessage, trace, type.ToStringCached(), in data));
		}
	}
}
