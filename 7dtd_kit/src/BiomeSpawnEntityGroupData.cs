public class BiomeSpawnEntityGroupData
{
	public enum eType
	{
		Normal,
		Animal,
		Rare
	}

	public int idHash;

	public string entityGroupName;

	public int maxCount;

	public int[] respawnDelayInWorldTime;

	public EDaytime daytime;

	public FastTags<TagGroup.Poi> POITags;

	public FastTags<TagGroup.Poi> noPOITags;

	public eType type;

	public BiomeSpawnEntityGroupData(int _idHash, int _maxCount, int[] _respawndelay, EDaytime _daytime, eType _type)
	{
		idHash = _idHash;
		maxCount = _maxCount;
		daytime = _daytime;
		respawnDelayInWorldTime = _respawndelay;
		type = _type;
	}
}
