using System.Collections.Generic;
using UnityEngine;

public class MissileThrustForce : MonoBehaviour
{
	public MissileSystem missileSystem;

	private float launchHeight = 9f;

	private Vector3 thrustLocalPos = new Vector3(0f, -11f, 0f);

	private Vector3 engineLocalPos = new Vector3(0f, -7.24f, 0f);

	private Vector3 sphereCheckALocalPos = new Vector3(0f, -6f, 0f);

	private Vector3 sphereCheckBLocalPos = new Vector3(0f, -170f, 0f);

	public Transform myTransform;

	public Rigidbody myRigidbody;

	public MissileThrustData missileThrustData;

	private Collider[] thrustOverlapColliders = new Collider[300];

	private HashSet<Rigidbody> thrustAffectedRigidbodies = new HashSet<Rigidbody>();

	private HashSet<Rigidbody> holdingAffectedRigidbodies = new HashSet<Rigidbody>();

	public LayerMask affectLayer;

	private LayerMask notAffectLayer;

	private int updateIndex;

	private Vector3 holdingCheckCenter;

	private Vector3 holdingForceCenter;

	private float holdingDur;

	private bool isAboveDeck = false;

	private float aboveDeckDur;

	private bool isThrustOn = false;

	private float thrustOnDur;

	private float e = 45f;

	private float holdingMul = 60f;

	private float sideMul = 100f;

	private float thrustMul = 100f;

	private void Awake()
	{
		updateIndex = MissileThrustForceUpdateIndexManager.index;
		notAffectLayer = ~(int)affectLayer;
		holdingCheckCenter = myTransform.TransformPoint(new Vector3(0f, 0.65f, 0f));
		holdingForceCenter = holdingCheckCenter + Vector3.down * 1.2f;
		if (MissileThrustForceUpdateManager.missileThrustForceUpdater == null)
		{
			GameObject gameObject = new GameObject
			{
				name = "ThrustForceUpdaterDontDestroyThis"
			};
			MissileThrustForceUpdateManager.missileThrustForceUpdater = gameObject.AddComponent<MissileThrustForceUpdater>();
		}
		MissileThrustForceUpdateManager.missileThrustForceUpdater.MissileThrustForces.Add(this);
	}

	private void OnDestroy()
	{
		if (MissileThrustForceUpdateManager.missileThrustForceUpdater != null)
		{
			MissileThrustForceUpdateManager.missileThrustForceUpdater.MissileThrustForces.Remove(this);
		}
	}

	public void CustomUpdate()
	{
		if (missileSystem.currentCoverStatus == MissileSystem.CoverStatus.Holding || missileSystem.currentCoverStatus == MissileSystem.CoverStatus.Closing)
		{
			holdingDur += Time.fixedDeltaTime;
			if (!isAboveDeck)
			{
				if (myTransform.position.y > 9.663f)
				{
					isAboveDeck = true;
				}
			}
			else
			{
				aboveDeckDur += Time.fixedDeltaTime;
			}
			if (!isThrustOn)
			{
				if (myRigidbody.velocity.magnitude <= 2.1f && isAboveDeck)
				{
					isThrustOn = true;
				}
			}
			else
			{
				thrustOnDur += Time.fixedDeltaTime;
			}
			Vector3 vector = myTransform.TransformPoint(thrustLocalPos);
			Vector3 vector2 = myTransform.TransformPoint(engineLocalPos);
			float num = holdingDur * 3f;
			Vector3 vector3 = new Vector3(Mathf.PerlinNoise(num, 0f), Mathf.PerlinNoise(0f, num), Mathf.PerlinNoise(num, num)) - Vector3.one * 0.5f;
			if (GreenUtility.frameCount % 3 == updateIndex)
			{
				Vector3 vector4 = myTransform.TransformPoint(sphereCheckALocalPos);
				vector4 = new Vector3(vector4.x, Mathf.Clamp(vector4.y, -5f, 50f), vector4.z);
				Vector3 vector5 = myTransform.TransformPoint(sphereCheckBLocalPos);
				vector5 = new Vector3(vector5.x, Mathf.Clamp(vector5.y, -7f, 1.8f), vector5.z);
				FindAffectedRigidbodies(vector4, vector5, vector);
			}
			if (holdingAffectedRigidbodies.Count == 0 && thrustAffectedRigidbodies.Count == 0)
			{
				return;
			}
			Vector3 vector6 = vector3 * 2.2f;
			Vector3 vector7 = vector3 * 0.5f;
			foreach (Rigidbody holdingAffectedRigidbody in holdingAffectedRigidbodies)
			{
				if (holdingAffectedRigidbody != null)
				{
					Vector3 position = holdingAffectedRigidbody.position;
					Vector3 vector8 = position - holdingForceCenter - vector6;
					float magnitude = Vector3.ProjectOnPlane(vector8, Vector3.up).magnitude;
					if (position.y < 1.7f)
					{
						vector8 = Vector3.up + vector7;
					}
					float num2 = Vector3.Angle(vector8, Vector3.up);
					float num3 = holdingMul * ((num2 < e) ? 1f : 0f) * 1f * missileThrustData.data.LiftForceOnRadius.Evaluate(magnitude) * missileThrustData.data.LiftForceOnTime.Evaluate(holdingDur) + Mathf.PerlinNoise(Time.timeSinceLevelLoad * 3f, 0f) * 0.5f;
					holdingAffectedRigidbody.AddForce(vector8.normalized * num3, ForceMode.Force);
				}
			}
			float num4 = Mathf.PerlinNoise(num, 0f) * 0.2f + 0.8f;
			{
				foreach (Rigidbody thrustAffectedRigidbody in thrustAffectedRigidbodies)
				{
					if (thrustAffectedRigidbody != null)
					{
						Vector3 position2 = thrustAffectedRigidbody.position;
						float time = position2.y - 1.86f;
						Vector3 vector9 = Vector3.ProjectOnPlane(position2 - vector, Vector3.up);
						float magnitude2 = vector9.magnitude;
						float num5 = missileThrustData.data.SideForce2OnTime.Evaluate(thrustOnDur);
						float num6 = sideMul * Mathf.Min(Mathf.SmoothStep(1f, 0f, magnitude2 / 12f), 0.55f) * Mathf.Max(missileThrustData.data.SideForce1OnTime.Evaluate(aboveDeckDur), num5) * missileThrustData.data.SideForceOnHeight.Evaluate(time);
						thrustAffectedRigidbody.AddForce(vector9.normalized * num6, ForceMode.Force);
						if (num5 > 10f && magnitude2 < 4f && PccManager.RigidbodyHasPhysicCharacterController(thrustAffectedRigidbody.gameObject, out var physicCharacterController))
						{
							physicCharacterController.characterStates.SetBalanceValue(-1f);
						}
						Vector3 from = position2 - vector2;
						float num7 = Vector3.Angle(from, Vector3.down);
						if (num7 < 14f)
						{
							float num8 = thrustMul * Mathf.Min(3f, 1f / Mathf.Pow(from.magnitude, 2f)) * missileThrustData.data.ThrustForceOnAngle.Evaluate(num7) * missileThrustData.data.ThrustForceOnTime.Evaluate(thrustOnDur) * num4;
							thrustAffectedRigidbody.AddForce(from.normalized * num8, ForceMode.Force);
						}
					}
				}
				return;
			}
		}
		holdingDur = 0f;
		aboveDeckDur = 0f;
		isThrustOn = false;
		isAboveDeck = false;
		thrustOnDur = 0f;
	}

	private void FindAffectedRigidbodies(Vector3 centerPos1, Vector3 centerPos2, Vector3 thrustPos)
	{
		thrustAffectedRigidbodies.Clear();
		holdingAffectedRigidbodies.Clear();
		int num = Physics.OverlapCapsuleNonAlloc(centerPos1, centerPos2, 12f, thrustOverlapColliders, affectLayer);
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			Rigidbody attachedRigidbody = thrustOverlapColliders[i].attachedRigidbody;
			if (attachedRigidbody != null)
			{
				Vector3 position = attachedRigidbody.position;
				if (Vector3.Distance(holdingCheckCenter, position) < 3f)
				{
					holdingAffectedRigidbodies.Add(attachedRigidbody);
				}
				Vector3 direction = position - thrustPos;
				if (!Physics.Raycast(thrustPos, direction, direction.magnitude, notAffectLayer))
				{
					thrustAffectedRigidbodies.Add(attachedRigidbody);
				}
			}
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		foreach (Rigidbody thrustAffectedRigidbody in thrustAffectedRigidbodies)
		{
			if (!(thrustAffectedRigidbody == null))
			{
				Gizmos.DrawWireSphere(thrustAffectedRigidbody.position, 0.06f);
				Gizmos.DrawLine(thrustAffectedRigidbody.position, myTransform.TransformPoint(thrustLocalPos));
			}
		}
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(holdingCheckCenter, 0.06f);
		if (isThrustOn)
		{
			Gizmos.DrawSphere(myTransform.TransformPoint(new Vector3(0f, -10.7f, 0f)), 0.5f);
		}
	}
}
