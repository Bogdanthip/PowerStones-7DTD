using UnityEngine;

public static class MetricHelpers
{
	public static CallbackMetric TextureStreamingCurrent = new CallbackMetric
	{
		Header = "Texture Streaming Current",
		callback = [PublicizedFrom(EAccessModifier.Internal)] () => $"{(double)Texture.currentTextureMemory * (1.0 / 1048576.0):F2}"
	};

	public static CallbackMetric TextureStreamingTarget = new CallbackMetric
	{
		Header = "Texture Streaming Target",
		callback = [PublicizedFrom(EAccessModifier.Internal)] () => $"{(double)Texture.targetTextureMemory * (1.0 / 1048576.0):F2}"
	};

	public static CallbackMetric TextureStreamingDesired = new CallbackMetric
	{
		Header = "Texture Streaming Desired",
		callback = [PublicizedFrom(EAccessModifier.Internal)] () => $"{(double)Texture.desiredTextureMemory * (1.0 / 1048576.0):F2}"
	};

	public static CallbackMetric TextureStreamingNonStreamed = new CallbackMetric
	{
		Header = "Texture Streaming Non-Streamed",
		callback = [PublicizedFrom(EAccessModifier.Internal)] () => $"{(double)Texture.nonStreamingTextureMemory * (1.0 / 1048576.0):F2}"
	};

	public static CallbackMetric TextureStreamingBudget = new CallbackMetric
	{
		Header = "Texture Streaming Budget",
		callback = [PublicizedFrom(EAccessModifier.Internal)] () => $"{(QualitySettings.streamingMipmapsActive ? QualitySettings.streamingMipmapsMemoryBudget : (-1f)):F2}"
	};
}
