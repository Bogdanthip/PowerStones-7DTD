using System;
using System.Collections.Generic;
using UnityEngine;

public class TraderDoorController : MonoBehaviour
{
	public TEFeatureDoor OwnerDoor;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<Transform, TraderDoorController> ControllerDictionary = new Dictionary<Transform, TraderDoorController>();

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public Transform doorTransform;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<EntityVehicle> vehiclesInside = new List<EntityVehicle>();

	public static TraderDoorController AddTraderDoorController(Transform _doorTransform, GameObject go)
	{
		RemoveTraderDoorController(_doorTransform);
		TraderDoorController traderDoorController = go.AddComponent<TraderDoorController>();
		traderDoorController.doorTransform = _doorTransform;
		ControllerDictionary.Add(_doorTransform, traderDoorController);
		return traderDoorController;
	}

	public static TraderDoorController GetTraderDoorController(Transform _doorTransform)
	{
		if ((object)_doorTransform != null && ControllerDictionary.TryGetValue(_doorTransform, out var value))
		{
			return value;
		}
		return null;
	}

	public static void RemoveTraderDoorController(Transform _doorTransform)
	{
		if ((object)_doorTransform != null && ControllerDictionary.TryGetValue(_doorTransform, out var value))
		{
			ControllerDictionary.Remove(_doorTransform);
			value.ReleaseHornActivation();
			if ((bool)value)
			{
				value.doorTransform = null;
				value.gameObject.SetActive(value: false);
				UnityEngine.Object.Destroy(value.gameObject);
			}
		}
	}

	public static void OnWorldUnloaded()
	{
		foreach (TraderDoorController value in ControllerDictionary.Values)
		{
			if ((bool)value)
			{
				value.doorTransform = null;
				UnityEngine.Object.Destroy(value.gameObject);
			}
		}
		ControllerDictionary.Clear();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		ReleaseHornActivation();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDestroy()
	{
		if ((object)doorTransform != null && ControllerDictionary.TryGetValue(doorTransform, out var value) && (object)value == this)
		{
			ControllerDictionary.Remove(doorTransform);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void ReleaseHornActivation()
	{
		for (int i = 0; i < vehiclesInside.Count; i++)
		{
			EntityVehicle entityVehicle = vehiclesInside[i];
			if ((bool)entityVehicle)
			{
				entityVehicle.HornTriggerRemove(this);
			}
		}
		vehiclesInside.Clear();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerEnter(Collider other)
	{
		EntityVehicle vehicleFromCollider = GetVehicleFromCollider(other);
		if (vehicleFromCollider != null)
		{
			if (!vehiclesInside.Contains(vehicleFromCollider))
			{
				vehiclesInside.Add(vehicleFromCollider);
			}
			vehicleFromCollider.HornTriggerEnter(this);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerExit(Collider other)
	{
		EntityVehicle vehicleFromCollider = GetVehicleFromCollider(other);
		if (vehicleFromCollider != null && vehicleFromCollider.HornTriggerExit(this))
		{
			vehiclesInside.Remove(vehicleFromCollider);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public EntityVehicle GetVehicleFromCollider(Collider collider)
	{
		if (collider == null)
		{
			return null;
		}
		Transform transform = collider.transform;
		if (transform != null)
		{
			EntityVehicle entityVehicle = transform.GetComponent<EntityVehicle>();
			if (entityVehicle == null)
			{
				entityVehicle = transform.GetComponentInParent<EntityVehicle>();
			}
			if (entityVehicle == null && transform.parent != null)
			{
				entityVehicle = transform.parent.GetComponentInChildren<EntityVehicle>();
			}
			if (entityVehicle == null)
			{
				entityVehicle = transform.GetComponentInChildren<EntityVehicle>();
			}
			if (entityVehicle != null && entityVehicle.IsAlive())
			{
				return entityVehicle;
			}
		}
		return null;
	}

	public bool CanActivate(EntityPlayer _player)
	{
		if (OwnerDoor != null)
		{
			return OwnerDoor.CanHonkOpen(_player);
		}
		return false;
	}

	public void Activate(EntityPlayer _player)
	{
		if (CanActivate(_player))
		{
			Activate();
		}
	}

	public void Activate()
	{
		TEFeatureLockable _typedTe = null;
		OwnerDoor.TryGetSelfOrFeature<TEFeatureLockable>(out _typedTe);
		if (_typedTe == null || !_typedTe.IsLocked())
		{
			OwnerDoor.SetOpen(!OwnerDoor.IsOpen(), _animate: true);
		}
	}
}
