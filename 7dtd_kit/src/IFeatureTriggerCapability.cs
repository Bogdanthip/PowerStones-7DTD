using System;
using System.Collections.Generic;

public interface IFeatureTriggerCapability
{
	[Flags]
	public enum ETriggerRole
	{
		None = 0,
		TriggeredBy = 1,
		Source = 2,
		Both = TriggeredBy | Source
	}

	ETriggerRole TriggerRole { get; }

	void OnBlockTriggered(EntityPlayer _player, Vector3i _blockPos, BlockValue _blockValue, List<BlockChangeInfo> _blockChanges, BlockTrigger _triggeredBy);
}
