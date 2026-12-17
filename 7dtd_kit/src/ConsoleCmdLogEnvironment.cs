using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ConsoleCmdLogEnvironment : ConsoleCmdAbstract
{
	public override bool AllowedInMainMenu => true;

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[1] { "logenv" };
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Log the process environment variables";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "";
	}

	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		foreach (DictionaryEntry environmentVariable in Environment.GetEnvironmentVariables())
		{
			string text = environmentVariable.Key as string;
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = environmentVariable.Value as string;
				Log.Out("Environment variable '" + text + "' = '" + text2 + "'");
			}
		}
	}
}
