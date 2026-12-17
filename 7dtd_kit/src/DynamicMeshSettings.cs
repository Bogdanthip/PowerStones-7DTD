using System;
using System.Runtime.CompilerServices;

public static class DynamicMeshSettings
{
	public static int MaxRegionMeshData;

	public static int MaxRegionLoadMsPerFrame;

	public static int MaxDyMeshData;

	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool UseImposterValues__BackingField;

	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool OnlyPlayerAreas__BackingField;

	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public static int PlayerAreaChunkBuffer__BackingField;

	[PublicizedFrom(EAccessModifier.Private)]
	public static int _maxViewDistance;

	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool NewWorldFullRegen__BackingField;

	public static bool UseImposterValues
	{
		[CompilerGenerated]
		get
		{
			return UseImposterValues__BackingField;
		}
		[CompilerGenerated]
		set
		{
			UseImposterValues__BackingField = value;
		}
	}

	public static bool OnlyPlayerAreas
	{
		[CompilerGenerated]
		get
		{
			return OnlyPlayerAreas__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OnlyPlayerAreas__BackingField = value;
		}
	}

	public static int PlayerAreaChunkBuffer
	{
		[CompilerGenerated]
		get
		{
			return PlayerAreaChunkBuffer__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PlayerAreaChunkBuffer__BackingField = value;
		}
	}

	public static int MaxViewDistance
	{
		get
		{
			return _maxViewDistance;
		}
		set
		{
			_maxViewDistance = Math.Min(3000, value);
			PrefabLODManager.lodPoiDistance = _maxViewDistance;
		}
	}

	public static bool NewWorldFullRegen
	{
		[CompilerGenerated]
		get
		{
			return NewWorldFullRegen__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NewWorldFullRegen__BackingField = value;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	static DynamicMeshSettings()
	{
		MaxRegionMeshData = 1;
		MaxRegionLoadMsPerFrame = 2;
		MaxDyMeshData = 3;
		UseImposterValues__BackingField = true;
		OnlyPlayerAreas__BackingField = false;
		PlayerAreaChunkBuffer__BackingField = 3;
		_maxViewDistance = 1000;
		NewWorldFullRegen__BackingField = false;
		GamePrefs.OnGamePrefChanged += OnGamePrefChanged;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void OnGamePrefChanged(EnumGamePrefs _pref)
	{
		if (_pref == EnumGamePrefs.DynamicMeshDistance)
		{
			MaxViewDistance = GamePrefs.GetInt(_pref);
		}
	}

	public static void LogSettings()
	{
		Log.Out("Dynamic Mesh Settings");
		Log.Out("Use Imposter Values: " + UseImposterValues);
		Log.Out("Only Player Areas: " + OnlyPlayerAreas);
		Log.Out("Player Area Buffer: " + PlayerAreaChunkBuffer);
		Log.Out("Max View Distance: " + MaxViewDistance);
		Log.Out("Regen all on new world: " + NewWorldFullRegen);
	}

	public static void Validate()
	{
	}
}
