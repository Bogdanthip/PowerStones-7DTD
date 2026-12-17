using UnityEngine;
using WorldGenerationEngineFinal;

[PublicizedFrom(EAccessModifier.Internal)]
public static class _0024BurstDirectCallInitializer
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void Initialize()
	{
		ChunkProviderGenerateWorldFromRaw.RoadSmooth_00005759_0024BurstDirectCall.Initialize();
		PathingUtils.FindDetailedPath_0000BA84_0024BurstDirectCall.Initialize();
		PathingUtils.FindDetailedPath_0000BA86_0024BurstDirectCall.Initialize();
		PathingUtils.CalcPathBounds_0000BA87_0024BurstDirectCall.Initialize();
		PathingUtils.FindClosestPathPoint_0000BA88_0024BurstDirectCall.Initialize();
		PathingUtils.FindClosestPathPoint_0000BA89_0024BurstDirectCall.Initialize();
		PathingUtils.IsPointOnPath_0000BA8A_0024BurstDirectCall.Initialize();
		RawStamp.SmoothAlpha_0000BAD3_0024BurstDirectCall.Initialize();
		StampManager.DrawStamp_0000BAF6_0024BurstDirectCall.Initialize();
		StampManager.DrawWaterStamp_0000BAF9_0024BurstDirectCall.Initialize();
		WorldBuilder.ClearWaterUnderTerrain_0000BBBA_0024BurstDirectCall.Initialize();
		WorldBuilder.FinalizeWater_0000BBBD_0024BurstDirectCall.Initialize();
		WorldBuilder.SmoothRoadTerrainTask_0000BBC4_0024BurstDirectCall.Initialize();
		WorldBuilder.AdjustHeights_0000BBD7_0024BurstDirectCall.Initialize();
	}
}
