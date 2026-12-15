using System.Collections.Generic;
using Impact.Objects;
using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/Impact Particle Collision Trigger")]
public class ImpactParticleCollisionTrigger : ImpactTriggerBase
{
	[SerializeField]
	private ParticleSystem _particles;

	private List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();

	private void OnParticleCollision(GameObject other)
	{
		if (base.Enabled && (base.HighPriority || !ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()))
		{
			bool flag = _particles != null;
			int num = 0;
			if (flag)
			{
				num = _particles.GetCollisionEvents(other, collisionEvents);
			}
			else
			{
				ParticleSystem component = other.GetComponent<ParticleSystem>();
				num = component.GetCollisionEvents(base.gameObject, collisionEvents);
			}
			for (int i = 0; i < num; i++)
			{
				processParticleCollision(collisionEvents[i], other, flag);
			}
		}
	}

	private void processParticleCollision(ParticleCollisionEvent particleCollisionEvent, GameObject onParticleCollisionObject, bool isParticleSystem)
	{
		IImpactObject impactObject = ((!isParticleSystem) ? getImpactObject(particleCollisionEvent.colliderComponent.gameObject) : base.MainTarget);
		if (impactObject != null)
		{
			IImpactObject impactObject2 = null;
			impactObject2 = ((!isParticleSystem) ? onParticleCollisionObject.GetComponentInParent<IImpactObject>() : particleCollisionEvent.colliderComponent.GetComponentInParent<IImpactObject>());
			bool flag = impactObject2 != null;
			if (base.UseMaterialComposition && flag)
			{
				int materialCompositionNonAlloc = impactObject2.GetMaterialCompositionNonAlloc(particleCollisionEvent.intersection, ImpactManagerInstance.MaterialCompositionBuffer);
				VelocityData velocityData;
				VelocityData velocityData2;
				if (isParticleSystem)
				{
					velocityData = new VelocityData(particleCollisionEvent.velocity, Vector3.zero);
					velocityData2 = impactObject2.GetVelocityDataAtPoint(particleCollisionEvent.intersection);
				}
				else
				{
					velocityData = impactObject.GetVelocityDataAtPoint(particleCollisionEvent.intersection);
					velocityData2 = new VelocityData(particleCollisionEvent.velocity, Vector3.zero);
				}
				Vector3 velocity = velocityData2.TotalPointVelocity - velocityData.TotalPointVelocity;
				for (int i = 0; i < materialCompositionNonAlloc; i++)
				{
					ImpactMaterialComposition impactMaterialComposition = ImpactManagerInstance.MaterialCompositionBuffer[i];
					if (impactMaterialComposition.CompositionValue > 0f)
					{
						InteractionData interactionData = default(InteractionData);
						interactionData.TagMask = impactMaterialComposition.Material.MaterialTagsMask;
						interactionData.Point = particleCollisionEvent.intersection;
						interactionData.Normal = particleCollisionEvent.normal;
						interactionData.Velocity = velocity;
						interactionData.InteractionType = 0;
						interactionData.ThisObject = base.gameObject;
						interactionData.OtherObject = impactObject2.GameObject;
						interactionData.CompositionValue = 1f;
						InteractionData interactionData2 = interactionData;
						ImpactManagerInstance.ProcessInteraction(interactionData2, base.MainTarget);
					}
				}
			}
			else
			{
				VelocityData velocityData3;
				VelocityData velocityData4;
				if (isParticleSystem)
				{
					velocityData3 = new VelocityData(particleCollisionEvent.velocity, Vector3.zero);
					velocityData4 = (flag ? impactObject2.GetVelocityDataAtPoint(particleCollisionEvent.intersection) : default(VelocityData));
				}
				else
				{
					velocityData3 = impactObject.GetVelocityDataAtPoint(particleCollisionEvent.intersection);
					velocityData4 = new VelocityData(particleCollisionEvent.velocity, Vector3.zero);
				}
				Vector3 velocity2 = velocityData4.TotalPointVelocity - velocityData3.TotalPointVelocity;
				int otherPhysicsMaterialID = (isParticleSystem ? getPhysicsMaterialID(particleCollisionEvent.colliderComponent) : 0);
				ImpactTagMask? otherObjectTagMask = getOtherObjectTagMask(impactObject2, particleCollisionEvent.intersection, otherPhysicsMaterialID, flag);
				InteractionData interactionData = default(InteractionData);
				interactionData.TagMask = otherObjectTagMask;
				interactionData.Point = particleCollisionEvent.intersection;
				interactionData.Normal = particleCollisionEvent.normal;
				interactionData.Velocity = velocity2;
				interactionData.InteractionType = 0;
				interactionData.ThisObject = base.gameObject;
				interactionData.OtherObject = particleCollisionEvent.colliderComponent.gameObject;
				interactionData.CompositionValue = 1f;
				InteractionData interactionData3 = interactionData;
				ImpactManagerInstance.ProcessInteraction(interactionData3, base.MainTarget);
			}
		}
		else
		{
			Debug.LogError("Unable to find Impact Object on GameObject " + base.gameObject.name);
		}
	}

	private int getPhysicsMaterialID(Component colliderComponent)
	{
		Collider collider = colliderComponent as Collider;
		if (collider != null && collider.sharedMaterial != null)
		{
			return collider.sharedMaterial.GetInstanceID();
		}
		Collider2D collider2D = colliderComponent as Collider2D;
		if (collider2D != null && collider2D.sharedMaterial != null)
		{
			return collider2D.sharedMaterial.GetInstanceID();
		}
		return 0;
	}
}
