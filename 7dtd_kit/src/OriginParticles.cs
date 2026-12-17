using UnityEngine;

public class OriginParticles : MonoBehaviour
{
	public void OnEnable()
	{
		Origin.particleSystemTs.Add(transform);
	}

	public void OnDisable()
	{
		Origin.particleSystemTs.Remove(transform);
	}
}
