using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("RayFire/Rayfire Wind")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-wind-component/")]
public class RayfireWind : MonoBehaviour
{
	public enum DirType
	{
		Directional,
		Point
	}

	[Header("Hidden")]
	private Transform transForm;

	private Collider[] colliders = null;

	private Vector3 halfExtents;

	private Vector3 center;

	private float offset;

	private float halfWidth;

	private float halfLength;

	private Vector3 windDirection;

	[Header("Gizmo")]
	public Vector3 gizmoSize = new Vector3(30f, 2f, 50f);

	[HideInInspector]
	public bool showGizmo = true;

	[HideInInspector]
	public Bounds m_Bounds = new Bounds(Vector3.zero, Vector3.one);

	[Header("Noise")]
	[Range(1f, 100f)]
	public float globalScale = 10f;

	[Range(1f, 300f)]
	public float lengthScale = 100f;

	[Range(1f, 300f)]
	public float widthScale = 100f;

	[Range(-200f, 200f)]
	public float speed = 15f;

	[HideInInspector]
	public bool showNoise = false;

	[Header("Strength")]
	[Range(-5f, 5f)]
	public float minimum = 0f;

	[Range(-5f, 5f)]
	public float maximum = 1f;

	[Range(0f, 10f)]
	public float torque = 2f;

	public bool forceByMass = true;

	[Header("Direction")]
	[Range(0f, 180f)]
	public float divergency = 120f;

	[Range(0.01f, 2f)]
	public float turbulence = 0.5f;

	[Header("Preview")]
	[Range(0.5f, 5f)]
	public float previewDensity = 1f;

	[Range(0.1f, 5f)]
	public float previewSize = 1f;

	[Header("Affected Rigid Bodies")]
	[HideInInspector]
	public List<Rigidbody> rigidbodies = new List<Rigidbody>();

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

	private IEnumerator WindForceCor()
	{
		while (base.enabled)
		{
			SetColliders();
			SetRigidBodies();
			SetForce();
			yield return new WaitForSeconds(0.05f);
		}
	}

	private void OnEnable()
	{
		StartCoroutine(WindForceCor());
	}

	private void Reset()
	{
		globalScale = 10f;
	}

	private void SetColliders()
	{
		SetColliderGizmo();
		int num = Physics.OverlapBoxNonAlloc(center, halfExtents, colliders, transForm.rotation, mask);
		if (num == colliders.Length)
		{
			colliders = new Collider[num + 30];
			Physics.OverlapBoxNonAlloc(center, halfExtents, colliders, transForm.rotation, mask);
		}
		if (colliders.Length > num + 50)
		{
			colliders = new Collider[num - 30];
			Physics.OverlapBoxNonAlloc(center, halfExtents, colliders, transForm.rotation, mask);
		}
	}

	private void SetColliderGizmo()
	{
		windDirection = base.transform.forward;
		halfWidth = widthScale / 2f;
		halfLength = lengthScale / 2f;
		halfExtents = gizmoSize / 2f;
		center = transForm.position;
		center.y += halfExtents.y;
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
		Random.InitState(1);
		SetSpeed();
		ForceMode mode = ForceMode.Acceleration;
		if (forceByMass)
		{
			mode = ForceMode.Force;
		}
		foreach (Rigidbody rigidbody in rigidbodies)
		{
			Vector3 position = rigidbody.transform.position;
			float val = PerlinFixedGlobal(position);
			float num = WindStrength(val) * 10f;
			Vector3 vectorGlobal = GetVectorGlobal(position);
			rigidbody.AddForce(vectorGlobal * num, mode);
			if (torque > 0f)
			{
				rigidbody.AddTorque(num * torque * transForm.right, mode);
			}
		}
	}

	private Vector3 GetVectorGlobal(Vector3 worldPos)
	{
		return GetVectorLocal(transForm.InverseTransformPoint(worldPos));
	}

	public Vector3 GetVectorLocal(Vector3 localPos)
	{
		Vector3 vector = base.transform.forward;
		if (divergency > 0f)
		{
			float t = PerlinCustomLocal(localPos, gizmoSize.x, gizmoSize.z, widthScale, lengthScale, globalScale * turbulence, offset + gizmoSize.z);
			float y = Mathf.Lerp(0f - divergency, divergency, t);
			vector = Quaternion.Euler(0f, y, 0f) * vector;
		}
		return vector;
	}

	private float PerlinFixedGlobal(Vector3 worldPos)
	{
		return PerlinFixedLocal(transForm.InverseTransformPoint(worldPos));
	}

	public float PerlinFixedLocal(Vector3 localPos)
	{
		localPos.z += offset;
		float x = (localPos.x + gizmoSize.x / 2f) / widthScale * globalScale;
		float y = (localPos.z + gizmoSize.z / 2f) / lengthScale * globalScale;
		return Mathf.PerlinNoise(x, y);
	}

	public float PerlinCustomGlobal(Vector3 worldPos, float SizeX, float SizeZ, float WidthScale, float LengthScale, float GlobalScale, float Offset)
	{
		return PerlinCustomLocal(transForm.InverseTransformPoint(worldPos), SizeX, SizeZ, WidthScale, LengthScale, GlobalScale, Offset);
	}

	public float PerlinCustomLocal(Vector3 localPos, float SizeX, float SizeZ, float WidthScale, float LengthScale, float GlobalScale, float Offset)
	{
		localPos.z += Offset;
		float x = (localPos.x + SizeX / 2f) / WidthScale * GlobalScale;
		float y = (localPos.z + SizeZ / 2f) / LengthScale * GlobalScale;
		return Mathf.PerlinNoise(x, y);
	}

	public float WindStrength(float val)
	{
		return Mathf.Lerp(minimum, maximum, val);
	}

	private void SetSpeed()
	{
		if (speed != 0f)
		{
			offset -= 0.015f * speed;
			if (offset < -100000f || offset > 100000f)
			{
				offset = 0f;
			}
		}
	}
}
