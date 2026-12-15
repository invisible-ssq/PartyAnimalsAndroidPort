using Impact.Materials;
using Impact.Objects;
using UnityEngine;

namespace Impact.Triggers;

public abstract class ImpactTriggerBase : MonoBehaviour
{
	[SerializeField]
	private bool _enabled = true;

	[SerializeField]
	private ImpactObjectBase _target;

	[SerializeField]
	private bool _useMaterialComposition;

	[SerializeField]
	private ImpactTriggerContactMode _contactMode;

	[SerializeField]
	private bool _highPriority;

	public float minRelativeVelocity;

	public bool Enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			_enabled = value;
		}
	}

	public ImpactObjectBase MainTarget
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
		}
	}

	public bool UseMaterialComposition
	{
		get
		{
			return _useMaterialComposition;
		}
		set
		{
			_useMaterialComposition = value;
		}
	}

	public ImpactTriggerContactMode ContactMode
	{
		get
		{
			return _contactMode;
		}
		set
		{
			_contactMode = value;
		}
	}

	public bool HighPriority
	{
		get
		{
			return _highPriority;
		}
		set
		{
			_highPriority = value;
		}
	}

	protected IImpactObject getImpactObject(GameObject c)
	{
		if (MainTarget != null)
		{
			return MainTarget;
		}
		if (ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(c.gameObject, out var impactObject))
		{
			return impactObject;
		}
		return null;
	}

	protected void processCollision(ImpactCollisionWrapper collision)
	{
		if (ContactMode == ImpactTriggerContactMode.Single)
		{
			processCollisionSingleContact(collision);
		}
		else if (ContactMode == ImpactTriggerContactMode.SingleAverage)
		{
			processCollisionSingleAveragedContact(collision);
		}
		else if (ContactMode == ImpactTriggerContactMode.Multiple)
		{
			processCollisionMultipleContacts(collision);
		}
	}

	protected void processCollisionSingleContact(ImpactCollisionWrapper collision)
	{
		processCollisionContact(collision, collision.GetContact(0));
	}

	protected void processCollisionSingleAveragedContact(ImpactCollisionWrapper collision)
	{
		ImpactContactPoint contactPoint = new ImpactContactPoint(collision.GetContact(0));
		for (int i = 1; i < collision.ContactCount; i++)
		{
			ImpactContactPoint contact = collision.GetContact(i);
			contactPoint.Point += contact.Point;
			contactPoint.Normal += contact.Normal;
		}
		contactPoint.Point /= (float)collision.ContactCount;
		contactPoint.Normal = contactPoint.Normal.normalized;
		processCollisionContact(collision, contactPoint);
	}

	protected void processCollisionMultipleContacts(ImpactCollisionWrapper collision)
	{
		for (int i = 0; i < collision.ContactCount; i++)
		{
			ImpactContactPoint contact = collision.GetContact(i);
			processCollisionContact(collision, contact);
		}
	}

	protected void processCollisionContact(ImpactCollisionWrapper collision, ImpactContactPoint contactPoint)
	{
		IImpactObject impactObject = getImpactObject(contactPoint.ThisObject);
		if (impactObject != null)
		{
			Rigidbody body = null;
			if (impactObject is ImpactObjectRigidbody)
			{
				body = ((ImpactObjectRigidbody)impactObject).Rigidbody.Rigidbody3D;
			}
			IImpactObject impactObject2;
			bool impactObjectByGameObject = ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(contactPoint.OtherObject, out impactObject2);
			if (UseMaterialComposition && impactObjectByGameObject)
			{
				int materialCompositionNonAlloc = impactObject2.GetMaterialCompositionNonAlloc(contactPoint.Point, ImpactManagerInstance.MaterialCompositionBuffer);
				VelocityData velocityDataAtPoint = impactObject.GetVelocityDataAtPoint(contactPoint.Point);
				VelocityData velocityDataAtPoint2 = impactObject2.GetVelocityDataAtPoint(contactPoint.Point);
				for (int i = 0; i < materialCompositionNonAlloc; i++)
				{
					ImpactMaterialComposition impactMaterialComposition = ImpactManagerInstance.MaterialCompositionBuffer[i];
					if (impactMaterialComposition.CompositionValue > 0f)
					{
						buildInteractionData(impactObject, collision, contactPoint, velocityDataAtPoint, velocityDataAtPoint2, impactMaterialComposition.Material.MaterialTagsMask, impactMaterialComposition.CompositionValue, body);
					}
				}
			}
			else
			{
				VelocityData otherVelocityData = (impactObjectByGameObject ? impactObject2.GetVelocityDataAtPoint(contactPoint.Point) : default(VelocityData));
				VelocityData velocityDataAtPoint3 = impactObject.GetVelocityDataAtPoint(contactPoint.Point);
				ImpactTagMask? otherObjectTagMask = getOtherObjectTagMask(impactObject2, contactPoint.Point, contactPoint.OtherPhysicsMaterialID, impactObjectByGameObject);
				buildInteractionData(impactObject, collision, contactPoint, velocityDataAtPoint3, otherVelocityData, otherObjectTagMask, 1f, body);
			}
		}
		else
		{
			Debug.LogError("Unable to find Impact Object on GameObject " + base.gameObject.name);
		}
	}

	protected ImpactTagMask? getOtherObjectTagMask(IImpactObject impactObject, Vector3 point, int otherPhysicsMaterialID, bool hasOtherObject)
	{
		IImpactMaterial impactMaterial2;
		if (hasOtherObject)
		{
			IImpactMaterial impactMaterial = impactObject.GetPrimaryMaterial(point);
			if (impactMaterial != null)
			{
				return impactMaterial.MaterialTagsMask;
			}
			if (ImpactManagerInstance.UseMaterialMapping && ImpactManagerInstance.TryGetImpactMaterialFromMapping(otherPhysicsMaterialID, out impactMaterial))
			{
				return impactMaterial.MaterialTagsMask;
			}
		}
		else if (ImpactManagerInstance.UseMaterialMapping && ImpactManagerInstance.TryGetImpactMaterialFromMapping(otherPhysicsMaterialID, out impactMaterial2))
		{
			return impactMaterial2.MaterialTagsMask;
		}
		return null;
	}

	protected virtual void buildInteractionData(IImpactObject target, ImpactCollisionWrapper collision, ImpactContactPoint contactPoint, VelocityData myVelocityData, VelocityData otherVelocityData, ImpactTagMask? tagMask, float compositionValue, Rigidbody body)
	{
	}
}
