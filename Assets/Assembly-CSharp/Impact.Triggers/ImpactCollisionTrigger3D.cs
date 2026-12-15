using System.Collections.Generic;
using System.Text;
using Impact.Materials;
using Impact.Objects;
using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/3D Collision Triggers/Impact Collision Trigger 3D", 0)]
public class ImpactCollisionTrigger3D : ImpactCollisionTriggerBase
{
	public List<Collider> specificColliders;

	public CharacterSoundManager characterSoundManager;

	public bool useCharacterParams;

	public ImpactObjectRigidbody impactObjectRigidbody;

	public HashSet<GameObject> excludeCollisionGameObjects = new HashSet<GameObject>();

	public bool contactPointIgnore;

	public float contactPointIgnoreLength;

	public bool isWeapon;

	public WeaponSoundBase weaponSoundBase;

	private IImpactObject m_ChildImpactObject;

	private void Awake()
	{
		if (impactObjectRigidbody == null || characterSoundManager == null)
		{
			useCharacterParams = false;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!base.Enabled || (!base.HighPriority && ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()) || collision.relativeVelocity.magnitude < minRelativeVelocity || excludeCollisionGameObjects.Contains(collision.gameObject))
		{
			return;
		}
		ContactPoint contact = collision.GetContact(0);
		if (specificColliders.Count > 0 && !specificColliders.Contains(contact.thisCollider) && !specificColliders.Contains(contact.otherCollider))
		{
			return;
		}
		if (contactPointIgnore)
		{
			float z = base.transform.InverseTransformPoint(contact.point).z;
			if (z > contactPointIgnoreLength)
			{
				return;
			}
		}
		if (!ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(contact.otherCollider.gameObject, out var impactObject))
		{
			return;
		}
		IImpactMaterial primaryMaterial = impactObject.GetPrimaryMaterial();
		IImpactObject impactObject2;
		if (base.MainTarget != null)
		{
			impactObject2 = base.MainTarget;
		}
		else
		{
			ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(contact.thisCollider.gameObject, out impactObject2);
			m_ChildImpactObject = impactObject2;
		}
		if (impactObject2 == null || !impactObject2.GetPrimaryMaterial().HasInteractionWithTagMask(primaryMaterial.MaterialTagsMask))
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
				this.impactObjectRigidbody.paramsDic = GetCharacterParams(isFromSelfPlayer);
			}
			else
			{
				this.impactObjectRigidbody.paramsDic = null;
			}
		}
		if (isWeapon && (bool)weaponSoundBase)
		{
			if (this.impactObjectRigidbody != null)
			{
				this.impactObjectRigidbody.isWeapon = true;
				this.impactObjectRigidbody.isEquiped = weaponSoundBase.weaponOwnerIndex > 0;
				GetWeaponParams(this.impactObjectRigidbody.paramsDic, this.impactObjectRigidbody.isEquiped);
			}
			else if (m_ChildImpactObject is ImpactObjectRigidbody impactObjectRigidbody)
			{
				impactObjectRigidbody.isWeapon = true;
				impactObjectRigidbody.isEquiped = weaponSoundBase.weaponOwnerIndex > 0;
				GetWeaponParams(impactObjectRigidbody.paramsDic, impactObjectRigidbody.isEquiped);
			}
		}
		ImpactCollisionWrapper collision2 = new ImpactCollisionWrapper(collision);
		processCollision(collision2);
	}

	private string GetHierarchyName(GameObject obj)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(obj.gameObject.name);
		stringBuilder.Append("/");
		while (obj.transform.parent != null)
		{
			stringBuilder.Append(obj.transform.parent.gameObject.name);
			stringBuilder.Append("/");
			obj = obj.transform.parent.gameObject;
		}
		return stringBuilder.ToString();
	}

	private void GetWeaponParams(Dictionary<string, float> dic, bool isEquiped)
	{
		if (isWeapon)
		{
			if (dic.ContainsKey("IS EQUIPED"))
			{
				dic["IS EQUIPED"] = (isEquiped ? 1 : 0);
			}
			else
			{
				dic.Add("IS EQUIPED", isEquiped ? 1 : 0);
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
