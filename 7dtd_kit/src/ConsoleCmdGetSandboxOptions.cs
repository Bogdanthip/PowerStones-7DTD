using System;
using System.Collections.Generic;
using SandboxOptions;
using UnityEngine.Scripting;

[Preserve]
public class ConsoleCmdGetSandboxOptions : ConsoleCmdAbstract
{
	public enum ELogType
	{
		LogOnly,
		Console,
		RemoteConsole
	}

	public override int DefaultPermissionLevel => 1000;

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[2] { "getsandboxoptions", "gso" };
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Gets the current game's Sandbox Options";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return ("\r\n\t\t\t|Usage:\r\n\t\t\t|  " + PrimaryCommand + " [show all]\r\n\t\t\t|Shows the currently loaded game's Sandbox Options.\r\n\t\t\t|By default only shows those that have non-default values, but can show all options by specifying the optional argument with \"true\".\r\n\t\t\t").Unindent();
	}

	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		bool showAll = _params.Count > 0 && StringParsers.ParseBool(_params[0]);
		LogOptions(GameStats.GetString(EnumGameStats.SandboxCode), showAll, ELogType.RemoteConsole);
	}

	public static void LogOptions(string _code, bool _showAll, ELogType _logTarget)
	{
		Action<string> action = _logTarget switch
		{
			ELogType.LogOnly => (Action<string>)PrintLog, 
			ELogType.Console => PrintConsole, 
			ELogType.RemoteConsole => PrintRemoteConsole, 
			_ => throw new ArgumentOutOfRangeException("_logTarget", _logTarget, null), 
		};
		if (_code == null)
		{
			_code = "";
		}
		action("Sandbox Code: " + _code);
		action("Sandbox Options:");
		SandboxOptionManager current = SandboxOptionManager.Current;
		SandboxOptionPreset sandboxOptionPreset = new SandboxOptionPreset();
		if (!current.LoadOptionsFromCode(_code, sandboxOptionPreset))
		{
			action("  - Invalid code -");
			return;
		}
		foreach (var (text2, list2) in current.OptionsByCategory.dict)
		{
			bool flag = false;
			foreach (BaseSandboxOption item in list2)
			{
				int defaultIndex = item.GetDefaultIndex();
				int value = defaultIndex;
				if (sandboxOptionPreset.PresetValues.TryGetValue(item.Option, out value) || _showAll)
				{
					if (!flag)
					{
						flag = true;
						action("*** " + text2.ToUpper() + " ***");
					}
					string valueTextFromIndex = item.GetValueTextFromIndex(value);
					string valueTextFromIndex2 = item.GetValueTextFromIndex(defaultIndex);
					action($"Option {item.Option.ToStringCached()}: {value}/{valueTextFromIndex} (default: {defaultIndex}/{valueTextFromIndex2})");
				}
			}
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		static void PrintConsole(string _line)
		{
			Log.Out(_line);
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		static void PrintLog(string _line)
		{
			Log.WriteLine(_line);
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		static void PrintRemoteConsole(string _line)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(_line);
		}
	}
}
