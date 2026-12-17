using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ConsoleCmdLogChunkGenerationDebugInfo : ConsoleCmdAbstract
{
	public override bool IsExecuteOnClient => true;

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[2] { "lcg", "logChunkGenerationState" };
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Log the chunk generation debug information for testing purposes.";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "lcg - log the current state of ChunkManager and ChunkProvider\r\nlcg ftw - test 'fell through world' debug logging\r\nlcg rs - test respawning stuck at spawn position debug logging\r\nlcg ws - test respawning stuck at generating world around player debug logging";
	}

	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 0)
		{
			World world = GameManager.Instance.World;
			world.m_ChunkManager.LogCurrentGenerationState();
			if (world.ChunkCache?.ChunkProvider is ChunkProviderGenerateWorld chunkProviderGenerateWorld)
			{
				chunkProviderGenerateWorld.LogCurrentChunkGeneration();
			}
			return;
		}
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		switch (_params[0].ToLowerInvariant())
		{
		case "fellthroughworld":
		case "ftw":
			primaryPlayer.LogFellThroughWorldDebugInfo();
			break;
		case "respawnstuck":
		case "rs":
			primaryPlayer.MoveController.LogRespawnPositionStuck(primaryPlayer.position);
			break;
		case "worldstuck":
		case "ws":
			primaryPlayer.MoveController.LogRespawnWorldStuck(0, 0);
			break;
		}
	}
}
