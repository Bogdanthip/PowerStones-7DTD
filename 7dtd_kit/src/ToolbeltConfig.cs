public class ToolbeltConfig
{
	[field: PublicizedFrom(EAccessModifier.Private)]
	public static ToolbeltConfig GameConfig { get; set; } = new ToolbeltConfig();

	[field: PublicizedFrom(EAccessModifier.Private)]
	public static ToolbeltConfig EditorConfig { get; set; } = new ToolbeltConfig();

	public static ToolbeltConfig CurrentConfig
	{
		get
		{
			if (PrefabEditModeManager.Instance == null || !PrefabEditModeManager.Instance.IsActive())
			{
				return GameConfig;
			}
			return EditorConfig;
		}
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int SlotsPerBar { get; set; } = 10;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int BarsPerPage { get; set; } = 1;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public int PageCount { get; set; } = 1;

	public int SlotsPerPage => BarsPerPage * SlotsPerBar;

	public int TotalSlots => SlotsPerBar * BarsPerPage * PageCount;
}
