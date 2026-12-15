using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("RayFire/Rayfire Vortex")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-vortex-component/")]
public class RayfireVortex : MonoBehaviour
{
	[Header("Hidden")]
	[HideInInspector]
	public Transform transForm;

	[HideInInspector]
	public Collider[] colliders;

	[HideInInspector]
	public List<Rigidbody> rigidbodies = new List<Rigidbody>();

	[HideInInspector]
	public List<Rigidbody> myRigidbodies = new List<Rigidbody>();

	private Vector3 bot;

	private Vector3 top;

	private Vector3 normal;

	private Vector3 direction;

	private Vector3 rbPos;

	private Vector3 linePoint;

	private Vector3 vectorUp;

	private Vector3 centerOutVector;

	private Vector3 vectorCenter;

	private Vector3 perpend;

	private Vector3 vectorSwirl;

	private Vector3 forceVector;

	private float distancePerpend;

	private float distanceBottom;

	private float upRateNow;

	private float localRadius;

	private float upRateOwn;

	private float centerRateOwn;

	private float centerRateNow;

	private float upRateDif;

	private float centerRateDif;

	private float maxRadius;

	private float axisDistance;

	private Plane bottomPlane;

	private float torqueVal;

	[Header("Anchor points")]
	public Vector3 topAnchor = new Vector3(3f, 30f, 2f);

	public Vector3 bottomAnchor = new Vector3(0f, 0f, 0f);

	[Header("Gizmo")]
	[Range(0.1f, 50f)]
	public float topRadius = 15f;

	[Range(0f, 50f)]
	public float bottomRadius = 3f;

	[Header("Eye")]
	[Range(0.05f, 0.9f)]
	public float eye = 0.1f;

	[Header("Strength")]
	public bool forceByMass = true;

	[Range(1f, 10f)]
	public float stiffness = 1f;

	[Range(-40f, 40f)]
	public float swirlStrength = 10f;

	[Header("Torque")]
	public bool enableTorque = true;

	[Range(-1f, 1f)]
	public float torqueStrength = 0.5f;

	[Range(0f, 1f)]
	public float torqueVariation = 0.5f;

	[Header("Height bias")]
	public bool enableHeightBias = true;

	[Range(0f, 1f)]
	public float biasSpeed = 0.025f;

	[Range(0f, 1f)]
	public float biasSpread = 1f;

	[Header("Seed")]
	[Range(0f, 100f)]
	public int seed = 0;

	[Header("Preview")]
	[Range(2f, 10f)]
	public int circles = 3;

	[HideInInspector]
	public bool showGizmo = true;

	[HideInInspector]
	public bool topHandle = false;

	[Header("Filters")]
	[HideInInspector]
	public int mask = -1;

	[HideInInspector]
	public string tagFilter = "Untagged";

	private void Awake()
	{
		DefineComponents();
	}

	private void DefineComponents()
	{
		transForm = GetComponent<Transform>();
		colliders = new Collider[10];
	}

	private IEnumerator VortexForceCor()
	{
		yield return new WaitForSeconds(Random.Range(0f, 0.95f));
		while (base.enabled)
		{
			SetForce();
			yield return new WaitForSeconds(0.066f);
		}
	}

	private IEnumerator SetCollidersCor()
	{
		SetColliderGizmo();
		yield return new WaitForSeconds(Random.Range(0f, 0.95f));
		while (base.enabled)
		{
			SetColliders();
			SetRigidBodies();
			yield return new WaitForSeconds(0.3f);
		}
	}

	private void OnEnable()
	{
		StartCoroutine(SetCollidersCor());
		StartCoroutine(VortexForceCor());
	}

	private void SetColliders()
	{
		int num = Physics.OverlapCapsuleNonAlloc(bot, top, maxRadius, colliders, mask);
		if (num == colliders.Length)
		{
			colliders = new Collider[num + 30];
			Physics.OverlapCapsuleNonAlloc(bot, top, maxRadius, colliders, mask);
		}
		if (colliders.Length > num + 50)
		{
			colliders = new Collider[num - 30];
			Physics.OverlapCapsuleNonAlloc(bot, top, maxRadius, colliders, mask);
		}
	}

	private void SetColliderGizmo()
	{
		bot = transForm.TransformPoint(bottomAnchor);
		top = transForm.TransformPoint(topAnchor);
		direction = top - bot;
		normal = base.transform.up;
		axisDistance = topAnchor.y - bottomAnchor.y;
		maxRadius = topRadius;
		if (bottomRadius > topRadius)
		{
			maxRadius = bottomRadius;
		}
		bottomPlane = new Plane(base.transform.up, bot);
	}

	private void SetRigidBodies()
	{
		rigidbodies.Clear();
		Collider[] array = colliders;
		foreach (Collider collider in array)
		{
			if (!(collider == null) && (!(tagFilter != "Untagged") || !(collider.tag != tagFilter)))
			{
				Rigidbody attachedRigidbody = collider.attachedRigidbody;
				if (attachedRigidbody != null && !attachedRigidbody.isKinematic && !rigidbodies.Contains(attachedRigidbody))
				{
					rigidbodies.Add(attachedRigidbody);
				}
			}
		}
	}

	private void SetForce()
	{
		SetColliderGizmo();
		ForceMode mode = ForceMode.Impulse;
		if (!forceByMass)
		{
			mode = ForceMode.VelocityChange;
		}
		foreach (Rigidbody rigidbody in rigidbodies)
		{
			if (rigidbody == null)
			{
				continue;
			}
			int instanceID = rigidbody.GetInstanceID();
			Random.InitState(instanceID + seed);
			rbPos = rigidbody.transform.position;
			linePoint = GetClosetLinePoint(rbPos);
			distancePerpend = Vector3.Distance(linePoint, rbPos);
			distanceBottom = bottomPlane.GetDistanceToPoint(linePoint);
			upRateNow = distanceBottom / axisDistance;
			if (!bottomPlane.GetSide(linePoint))
			{
				upRateNow = 0f - upRateNow;
			}
			localRadius = Mathf.Lerp(bottomRadius, topRadius, upRateNow);
			if (!(localRadius < distancePerpend))
			{
				upRateOwn = Random.Range(0.03f, 0.97f);
				centerRateOwn = Random.Range(eye, 0.9f);
				if (enableHeightBias)
				{
					upRateOwn = HeightBias(upRateOwn, centerRateOwn);
				}
				centerRateNow = distancePerpend / localRadius;
				upRateDif = (upRateOwn - upRateNow) * stiffness;
				centerRateDif = (centerRateOwn - centerRateNow) * stiffness;
				vectorUp = upRateDif * (stiffness + 2f) * normal;
				centerOutVector = (rbPos - linePoint).normalized;
				vectorCenter = Mathf.Abs(swirlStrength) * centerRateDif * centerOutVector;
				perpend = Vector3.Cross(normal, centerOutVector);
				vectorSwirl = swirlStrength * perpend.normalized;
				forceVector = vectorUp + vectorCenter + vectorSwirl;
				rigidbody.velocity = Vector3.zero;
				rigidbody.AddForce(forceVector, mode);
				if (enableTorque)
				{
					torqueVal = (torqueStrength + Random.Range(0f - torqueVariation, torqueVariation)) * 10f;
					rigidbody.AddTorque(torqueVal * swirlStrength * Random.Range(0f, 1f) * transForm.up, mode);
				}
			}
		}
	}

	private Vector3 GetClosetLinePoint(Vector3 worldPos)
	{
		Vector3 vector = worldPos - bot;
		Vector3 vector2 = Vector3.Project(vector, direction);
		return vector2 + bot;
	}

	private Vector3 GetParallelLinePoint(Vector3 worldPos)
	{
		Vector3 vector = worldPos - bot;
		Vector3 vector2 = Vector3.Project(vector, direction);
		return vector2 + bot;
	}

	public static bool LinePlaneIntersection(out Vector3 intersection, Vector3 linePoint, Vector3 lineVec, Vector3 planeNormal, Vector3 planePoint)
	{
		intersection = Vector3.zero;
		float num = Vector3.Dot(planePoint - linePoint, planeNormal);
		float num2 = Vector3.Dot(lineVec, planeNormal);
		if (num2 != 0f)
		{
			float size = num / num2;
			Vector3 vector = SetVectorLength(lineVec, size);
			intersection = linePoint + vector;
			return true;
		}
		return false;
	}

	private static Vector3 SetVectorLength(Vector3 vector, float size)
	{
		Vector3 vector2 = Vector3.Normalize(vector);
		return vector2 *= size;
	}

	private float HeightBias(float upRateOwnLoc, float centerRateOwnLoc)
	{
		if (biasSpread > 0f)
		{
			float num = Mathf.PerlinNoise(Time.time * biasSpeed * centerRateOwnLoc, upRateOwnLoc) * biasSpread;
			int num2 = 1;
			if ((double)Random.value >= 0.5)
			{
				num2 = -1;
			}
			float num3 = num * (float)num2;
			upRateOwnLoc += num3;
			if (upRateOwnLoc > 1f)
			{
				upRateOwnLoc = ((!(upRateOwnLoc > 2f)) ? (1f - (upRateOwnLoc - 1f)) : (upRateOwnLoc - 2f));
			}
			else if (upRateOwnLoc < 0f)
			{
				upRateOwnLoc = ((!(upRateOwnLoc < -1f)) ? (0f - upRateOwnLoc) : (upRateOwnLoc + 2f));
			}
		}
		return upRateOwnLoc;
	}
}
