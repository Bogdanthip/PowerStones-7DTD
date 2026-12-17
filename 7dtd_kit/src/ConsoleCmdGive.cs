using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ConsoleCmdGive : ConsoleCmdAbstract
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "give an item to a player (entity id or name)";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Give an item to a player by dropping it in front of that player\nUsage:\n   give <name / entity id> <item name> <amount>\n   give <name / entity id> <item name> <amount> <quality>\nEither pass the full name of a player or his entity id (given by e.g. \"lpi\").\nItem name has to be the exact name of an item as listed by \"listitems\".\nAmount is the number of instances of this item to drop (as a single stack).\nQuality is the quality of the dropped items for items that have a quality.";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[2]
		{
			"give",
			string.Empty
		};
	}

	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count != 3 && _params.Count != 4)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output($"Wrong number of arguments, expected 3 or 4, found {_params.Count}.");
			return;
		}
		ClientInfo clientInfo = ConsoleHelper.ParseParamIdOrName(_params[0]);
		if (clientInfo == null)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Playername or entity id not found.");
			return;
		}
		ItemValue item = ItemClass.GetItem(_params[1], _caseInsensitive: true);
		if (item.type == ItemValue.None.type)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Item not found.");
			return;
		}
		item = new ItemValue(item.type, _bCreateDefaultParts: true);
		if (!int.TryParse(_params[2], out var result) || result <= 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Amount is not an integer or not greater than zero.");
			return;
		}
		ushort result2 = 6;
		if (_params.Count == 4 && (!ushort.TryParse(_params[3], out result2) || result2 > 6))
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Quality is not an integer or not greater than zero.");
			return;
		}
		if (ItemClass.list[item.type].HasSubItems)
		{
			for (int i = 0; i < item.ModificationCount; i++)
			{
				ItemValue modification = item.GetModification(i);
				modification.Quality = result2;
				item.SetModification(i, modification);
			}
		}
		else if (ItemClass.list[item.type].HasQuality)
		{
			item.Quality = result2;
		}
		EntityPlayer entityPlayer = GameManager.Instance.World.Players.dict[clientInfo.entityId];
		ItemStack itemStack = new ItemStack(item, result);
		GameManager.Instance.ItemDropServer(itemStack, entityPlayer.GetPosition(), Vector3.zero);
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Dropped item");
	}
}
