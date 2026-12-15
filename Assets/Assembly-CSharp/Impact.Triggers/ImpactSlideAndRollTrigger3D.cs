using System.Collections.Generic;
using Impact.Materials;
using Impact.Objects;
using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/3D Collision Triggers/Impact Slide and Roll Trigger 3D", 0)]
public class ImpactSlideAndRollTrigger3D : ImpactSlideAndRollTriggerBase
{
	public List<Collider> specificColliders;

	public CharacterSoundManager characterSoundManager;

	public bool useCharacterParams;

	public ImpactObjectRigidbody impactObjectRigidbody;

	private void Awake()
	{
		if (impactObjectRigidbody == null || characterSoundManager == null)
		{
			useCharacterParams = false;
		}
	}

	private void OnCollisionStay(Collision collision)
	{
		if (!base.Enabled || (!base.HighPriority && ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()) || ImpactManagerInstance.HasReachedContinuousInteractionLimit() || collision.relativeVelocity.magnitude < minRelativeVelocity)
		{
			return;
		}
		if (useCharacterParams)
		{
			if (characterSoundManager.selfAllBodyParts.Contains(collision.gameObject))
			{
				return;
			}
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				bool isFromSelfPlayer = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(characterSoundManager.mainController);
				impactObjectRigidbody.paramsDic = GetCharacterParams(isFromSelfPlayer);
			}
			else
			{
				impactObjectRigidbody.paramsDic = null;
			}
		}
		ContactPoint contact = collision.GetContact(0);
		if ((specificColliders.Count <= 0 || specificColliders.Contains(contact.thisCollider) || specificColliders.Contains(contact.otherCollider)) && ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(contact.otherCollider.gameObject, out var impactObject))
		{
			IImpactMaterial primaryMaterial = impactObject.GetPrimaryMaterial();
			IImpactObject impactObject2;
			if (base.MainTarget != null)
			{
				impactObject2 = base.MainTarget;
			}
			else if (!ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(contact.thisCollider.gameObject, out impactObject2))
			{
				return;
			}
			if (impactObject2.GetPrimaryMaterial().HasInteractionWithTagMask(primaryMaterial.MaterialTagsMask))
			{
				ImpactCollisionWrapper collision2 = new ImpactCollisionWrapper(collision);
				processCollision(collision2);
			}
		}
	}

	public Dictionary<string, float> GetCharacterParams(bool isFromSelfPlayer)
	{
		if (useCharacterParams)
		{
			return characterSoundManager.GetCharacterParamsForCollision(isFromSelfPlayer);
		}
		return null;
	}
}
