using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ConsoleCmdSetTargetFps : ConsoleCmdAbstract
{
	public override bool IsExecuteOnClient => true;

	public override bool AllowedInMainMenu => true;

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[1] { "settargetfps" };
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Set the target FPS the game should run at (upper limit)";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Set the target FPS the game should run at (upper limit).\nUsage:\n  1. settargetfps\n  2. settargetfps <fps>\n1. gets the current target FPS.\n2. sets the target FPS to the given integer value, 0 disables the FPS limiter.";
	}

	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		int result;
		if (_params.Count == 0)
		{
			int targetFrameRate = Application.targetFrameRate;
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output((targetFrameRate > 0) ? $"Current FPS limit is {targetFrameRate}" : "FPS limiter is currently disabled");
		}
		else if (_params.Count != 1)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output($"Wrong number of arguments, expected 0 or 1, found {_params.Count}.");
		}
		else if (!int.TryParse(_params[0], out result))
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("\"" + _params[0] + "\" is not a valid integer.");
		}
		else if (result < 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("FPS must be >= 0");
		}
		else
		{
			Application.targetFrameRate = ((result == 0) ? (-1) : result);
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output((result > 0) ? $"Set FPS limit to {result}" : "Disabled target FPS limiter");
		}
	}
}
