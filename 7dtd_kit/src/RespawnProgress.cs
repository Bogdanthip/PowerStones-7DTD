public enum RespawnProgress : byte
{
	Done,
	WaitingForVideoToPlay,
	WaitingForRespawnTime,
	WaitingForSpawnWindowToOpen,
	WaitingForSpawnWindowToClose,
	WaitingForSpawnPointSelection,
	WaitingForSpawnChunk,
	RetryingRespawn,
	WaitingForCollider,
	WaitingForUI,
	WaitingForWorld
}
