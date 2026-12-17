using UnityEngine;

public class PhysicsBodyBoxCollider : PhysicsBodyColliderBase
{
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 center;

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 size;

	[PublicizedFrom(EAccessModifier.Private)]
	public BoxCollider collider;

	public override EnumColliderMode ColliderMode
	{
		set
		{
			if (collider == null)
			{
				return;
			}
			switch (value)
			{
			case EnumColliderMode.Disabled:
				collider.enabled = false;
				collider.size = size;
				collider.center = center;
				enableRigidBody(_enabled: false);
				break;
			case EnumColliderMode.Collision:
				enableRigidBody(_enabled: false);
				if ((Config.EnabledFlags & EnumColliderEnabledFlags.Collision) != 0)
				{
					collider.enabled = true;
					collider.size = Vector3.Scale(size, Config.CollisionScale);
					collider.center = center + Config.CollisionOffset;
					collider.gameObject.layer = Config.CollisionLayer;
				}
				else
				{
					collider.enabled = false;
				}
				break;
			case EnumColliderMode.Ragdoll:
			case EnumColliderMode.RagdollDead:
				if ((Config.EnabledFlags & EnumColliderEnabledFlags.Ragdoll) != 0)
				{
					collider.enabled = true;
					collider.size = Vector3.Scale(size, Config.RagdollScale);
					collider.center = center + Config.RagdollOffset;
					collider.gameObject.layer = ((value == EnumColliderMode.Ragdoll) ? Config.RagdollLayer : 17);
					enableRigidBody(_enabled: true);
				}
				else
				{
					collider.enabled = false;
					enableRigidBody(_enabled: false);
				}
				break;
			}
		}
	}

	public PhysicsBodyBoxCollider(BoxCollider _collider, PhysicsBodyColliderConfiguration _config)
		: base(_collider.transform, _config)
	{
		center = _collider.center;
		size = _collider.size;
		collider = _collider;
	}
}
