using System;
using UnityEngine.Scripting;

[Preserve]
public class BlockInfo : Block
{
	public enum InformationTypes
	{
		Time,
		Day,
		TimeAndDay
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropTakeDelay = "TakeDelay";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropInfoType = "InfoType";

	public InformationTypes InformationType;

	[PublicizedFrom(EAccessModifier.Protected)]
	public float TakeDelay = 2f;

	[PublicizedFrom(EAccessModifier.Private)]
	public new BlockActivationCommand[] cmds = new BlockActivationCommand[1]
	{
		new BlockActivationCommand("take", "hand", _enabled: false)
	};

	public override void Init()
	{
		base.Init();
		if (Properties.Values.ContainsKey(PropInfoType))
		{
			InformationType = Enum.Parse<InformationTypes>(Properties.Values[PropInfoType]);
		}
		Properties.ParseFloat(PropTakeDelay, ref TakeDelay);
	}

	public override bool HasBlockActivationCommands(WorldBase _world, BlockValue _blockValue, Vector3i _blockPos, EntityAlive _entityFocusing)
	{
		return TakeDelay > 0f;
	}

	public override BlockActivationCommand[] GetBlockActivationCommands(WorldBase _world, BlockValue _blockValue, Vector3i _blockPos, EntityAlive _entityFocusing)
	{
		bool flag = _world.IsMyLandProtectedBlock(_blockPos, _world.GetGameManager().GetPersistentLocalPlayer());
		cmds[0].enabled = flag && TakeDelay > 0f;
		return cmds;
	}

	public override string GetActivationText(WorldBase _world, BlockValue _blockValue, Vector3i _blockPos, EntityAlive _entityFocusing)
	{
		return InformationType switch
		{
			InformationTypes.Time => string.Format(Localization.Get("showClockTime"), GameUtils.WorldTimeToHourMinutesString(GameManager.Instance.World.worldTime)), 
			InformationTypes.Day => string.Format(Localization.Get("showCalendarDate"), GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime)), 
			InformationTypes.TimeAndDay => string.Format(Localization.Get("showTimeAndDay"), GameUtils.WorldTimeToHourMinutesString(GameManager.Instance.World.worldTime), GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime)), 
			_ => "", 
		};
	}

	public override bool OnBlockActivated(string _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)
	{
		if (_commandName == "take")
		{
			takeItemWithTimer(_blockPos, _blockValue, _player, TakeDelay);
			return true;
		}
		return false;
	}
}
