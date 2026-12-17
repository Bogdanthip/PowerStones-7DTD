using System;
using System.Collections.Generic;

namespace GearVariants;

[Serializable]
public class GearFitEntry
{
	public string wornKey = "";

	public string wornGuid = "";

	public List<BodyFit> fits = new List<BodyFit>();
}
