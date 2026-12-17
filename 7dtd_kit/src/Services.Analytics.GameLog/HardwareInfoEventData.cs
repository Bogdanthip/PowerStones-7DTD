using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Services.Analytics.GameLog;

public class HardwareInfoEventData : BaseEventData
{
	public override string EventType => "HardwareInfo";

	[JsonProperty(PropertyName = "os")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string OperatingSystem
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = SystemInfo.operatingSystem;

	[JsonProperty(PropertyName = "osFamily")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string OperatingSystemFamily
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = SystemInfo.operatingSystemFamily.ToString();

	[JsonProperty(PropertyName = "cpuData")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, string> CpuData
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		{
			"type",
			SystemInfo.processorType
		},
		{
			"count",
			SystemInfo.processorCount.ToString()
		}
	};

	[JsonProperty(PropertyName = "gpuData")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, string> GpuData
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		{
			"name",
			SystemInfo.graphicsDeviceName
		},
		{
			"type",
			SystemInfo.graphicsDeviceType.ToString()
		},
		{
			"version",
			SystemInfo.graphicsDeviceVersion
		},
		{
			"memory",
			SystemInfo.graphicsMemorySize.ToString()
		},
		{
			"vendor",
			SystemInfo.graphicsDeviceVendor
		}
	};

	[JsonProperty(PropertyName = "memoryRamMb")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int MemoryRamMb
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = SystemInfo.systemMemorySize;
}
