using UnityEngine;

public class DecoSuppressArea : IDesignatedArea
{
	[field: PublicizedFrom(EAccessModifier.Private)]
	public BoundsInt AreaBounds
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	public DecoSuppressArea(Vector3i _position, Vector3i _size)
	{
		AreaBounds = new BoundsInt(_position, _size);
	}
}
