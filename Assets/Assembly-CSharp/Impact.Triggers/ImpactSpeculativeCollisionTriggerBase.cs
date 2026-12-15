using System;
using System.Collections.Generic;
using Impact.Objects;
using UnityEngine;

namespace Impact.Triggers;

public abstract class ImpactSpeculativeCollisionTriggerBase : ImpactCollisionTriggerBase
{
	[Serializable]
	private struct SpeculativeCollisionContact : IEquatable<SpeculativeCollisionContact>
	{
		public int Lifetime;

		public Vector3 RelativeContactPoint;

		public bool IsAlive => Lifetime > 0;

		public bool Equals(SpeculativeCollisionContact other)
		{
			return RelativeContactPoint.Equals(other.RelativeContactPoint);
		}
	}

	[SerializeField]
	private int _maxCollisionsPerFrame = 2;

	[SerializeField]
	private float _contactPointComparisonThreshold = 0.001f;

	[SerializeField]
	private int _contactPointLifetime = 2;

	private List<SpeculativeCollisionContact> continousCollisionContacts = new List<SpeculativeCollisionContact>();

	public int MaxCollisionsPerFrame
	{
		get
		{
			return _maxCollisionsPerFrame;
		}
		set
		{
			_maxCollisionsPerFrame = value;
		}
	}

	public float ContactPointComparisonThreshold
	{
		get
		{
			return _contactPointComparisonThreshold;
		}
		set
		{
			_contactPointComparisonThreshold = value;
		}
	}

	public int ContactPointLifetime
	{
		get
		{
			return _contactPointLifetime;
		}
		set
		{
			_contactPointLifetime = value;
		}
	}

	private void FixedUpdate()
	{
		for (int i = 0; i < continousCollisionContacts.Count; i++)
		{
			if (!continousCollisionContacts[i].IsAlive)
			{
				continousCollisionContacts.RemoveAt(i);
				i--;
			}
			else
			{
				SpeculativeCollisionContact value = continousCollisionContacts[i];
				value.Lifetime--;
				continousCollisionContacts[i] = value;
			}
		}
	}

	protected void processSpeculativeCollision(ImpactCollisionWrapper collision)
	{
		int num = 0;
		for (int i = 0; i < collision.ContactCount; i++)
		{
			ImpactContactPoint contact = collision.GetContact(i);
			IImpactObject impactObject = getImpactObject(contact.ThisObject);
			if (impactObject == null)
			{
				continue;
			}
			SpeculativeCollisionContact c = new SpeculativeCollisionContact
			{
				RelativeContactPoint = impactObject.GetContactPointRelativePosition(contact.Point),
				Lifetime = _contactPointLifetime
			};
			int num2 = continousCollisionContacts.FindIndex((SpeculativeCollisionContact e) => (e.RelativeContactPoint - c.RelativeContactPoint).sqrMagnitude < _contactPointComparisonThreshold);
			if (num2 == -1)
			{
				continousCollisionContacts.Add(c);
				if (num < MaxCollisionsPerFrame)
				{
					processCollisionContact(collision, contact);
					num++;
				}
			}
			else
			{
				SpeculativeCollisionContact value = continousCollisionContacts[num2];
				value.Lifetime = _contactPointLifetime;
				continousCollisionContacts[num2] = value;
			}
		}
	}
}
