using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ConsoleCmdTransformDebug : ConsoleCmdAbstract
{
	public override bool IsExecuteOnClient => true;

	public override bool AllowedInMainMenu => true;

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[2] { "transformdebug", "tdbg" };
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Transform Debugging";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "tdbg - Toggle Transform Debugging";
	}

	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 0)
		{
			TransformDebug.SetEnabled(!TransformDebug.IsEnabled);
		}
		else
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(getHelp());
		}
	}
}
