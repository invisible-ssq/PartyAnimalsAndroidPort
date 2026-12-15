using System.Collections.Generic;
using UnityEngine;

public class CharacterDustRunning : CharacterDustBase
{
	public GameObject runingSmokeGo;

	private float rateOverDis = 0f;

	private Collider[] colliders = new Collider[2];

	private HashSet<Rigidbody> steppedRigidbodies = new HashSet<Rigidbody>();

	private ParticleSystem.EmissionModule pe;

	private float maxRateOverDis = 15f;

	private Vector3 overlapSphereLocalPos = new Vector3(0f, 0f, -0.251f);

	private Transform selfTransform;

	public LayerMask layerWithDust;

	private Vector3 m_LastUpdatePosition;

	private Rigidbody m_myRigidbody;

	public Rigidbody myRigidbody
	{
		get
		{
			if (m_myRigidbody == null)
			{
				m_myRigidbody = GetComponent<Rigidbody>();
			}
			return m_myRigidbody;
		}
	}

	private void Start()
	{
		selfTransform = base.transform;
		GameObject gameObject = Object.Instantiate(runingSmokeGo, selfTransform);
		pe = gameObject.GetComponent<ParticleSystem>().emission;
		maxRateOverDis = pe.rateOverDistance.constant;
	}

	public override void CustomUpdate(float deltaTime)
	{
		Vector3 position = selfTransform.position;
		Vector3 velocity = myRigidbody.velocity;
		for (int i = 0; i < colliders.Length; i++)
		{
			colliders[i] = null;
		}
		if (Physics.OverlapSphereNonAlloc(selfTransform.localToWorldMatrix.MultiplyPoint(overlapSphereLocalPos), 0.19f, colliders, layerWithDust) == 0)
		{
			if (velocity.magnitude <= 50f)
			{
				if (rateOverDis <= 0f)
				{
					rateOverDis = 0f;
				}
				else
				{
					rateOverDis -= deltaTime * maxRateOverDis * 16f;
				}
			}
			else
			{
				rateOverDis = 0f;
			}
		}
		else
		{
			steppedRigidbodies.Clear();
			Collider[] array = colliders;
			foreach (Collider collider in array)
			{
				if (collider != null && collider.attachedRigidbody != null)
				{
					steppedRigidbodies.Add(collider.attachedRigidbody);
				}
			}
			Vector3 vector;
			if (steppedRigidbodies.Count > 0)
			{
				vector = Vector3.zero;
				foreach (Rigidbody steppedRigidbody in steppedRigidbodies)
				{
					Vector3 vector2 = velocity - steppedRigidbody.GetPointVelocity(position);
					if (vector2.magnitude > vector.magnitude)
					{
						vector = vector2;
					}
				}
			}
			else
			{
				vector = velocity;
			}
			if (vector.magnitude >= 4f)
			{
				if (vector.magnitude <= 50f)
				{
					if (rateOverDis < maxRateOverDis)
					{
						rateOverDis += deltaTime * maxRateOverDis * 8f;
					}
					else
					{
						rateOverDis = maxRateOverDis;
					}
				}
				else
				{
					rateOverDis = 0f;
				}
			}
			else if (velocity.magnitude <= 50f)
			{
				if (rateOverDis <= 0f)
				{
					rateOverDis = 0f;
				}
				else
				{
					rateOverDis -= deltaTime * maxRateOverDis * 16f;
				}
			}
			else
			{
				rateOverDis = 0f;
			}
		}
		if (Vector3.Distance(m_LastUpdatePosition, position) > 5f)
		{
			rateOverDis = 0f;
		}
		pe.rateOverDistance = Mathf.Max(0f, rateOverDis);
		m_LastUpdatePosition = position;
	}
}
