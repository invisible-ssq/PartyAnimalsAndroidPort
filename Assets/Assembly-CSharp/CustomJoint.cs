using UnityEngine;

public class CustomJoint : MonoBehaviour
{
	public float drag;

	public float spring;

	public bool limitAngle = true;

	public bool drawGizmos = true;

	public bool freezed = false;

	private Vector3 angularVelocity;

	private Vector3 tipPositionRelativeModel;

	private Vector3 tipPositionOld;

	private Vector3 tipPosition;

	private Quaternion startRotation;

	private Vector3 jointEuler;

	public Vector2 xAngleLimit;

	public Vector2 yAngleLimit;

	public Vector2 zAngleLimit;

	public Vector2 xAngleSoftRange;

	public Vector2 yAngleSoftRange;

	public Vector2 zAngleSoftRange;

	private Vector2 xAngleSoftLimit;

	private Vector2 yAngleSoftLimit;

	private Vector2 zAngleSoftLimit;

	public float softLimitDamping;

	public float gravity;

	private Quaternion rotationOld;

	private Node<CustomJoint> selfNode;

	private void Start()
	{
		startRotation = base.transform.localRotation;
		angularVelocity = Vector3.zero;
		tipPositionOld = base.transform.GetChild(0).transform.position;
		tipPositionRelativeModel = base.transform.GetChild(0).transform.localPosition;
		rotationOld = base.transform.rotation;
		CalculateSoftLimit();
	}

	private void OnEnable()
	{
		startRotation = base.transform.localRotation;
		angularVelocity = Vector3.zero;
		tipPositionOld = base.transform.GetChild(0).transform.position;
		tipPositionRelativeModel = base.transform.GetChild(0).transform.localPosition;
		rotationOld = base.transform.rotation;
		CalculateSoftLimit();
	}

	private float clamp(float x, Vector2 limit)
	{
		if (x < limit.x)
		{
			x = limit.x;
		}
		if (x > limit.y)
		{
			x = limit.y;
		}
		return x;
	}

	private float clamp(float x, Vector2 limit, Vector2 softLimit, float dt)
	{
		if (x < limit.x)
		{
			x = limit.x;
		}
		if (x > limit.y)
		{
			x = limit.y;
		}
		if (x < softLimit.x)
		{
			x += (softLimit.x - x) * softLimitDamping * dt * dt;
		}
		if (x > softLimit.y)
		{
			x -= (x - softLimit.y) * softLimitDamping * dt * dt;
		}
		return x;
	}

	private Vector3 RestrictEuler(Vector3 eulerInput)
	{
		if (eulerInput.z > 180f)
		{
			eulerInput.z -= 360f;
		}
		else if (eulerInput.z < -180f)
		{
			eulerInput.z += 360f;
		}
		if (eulerInput.y > 180f)
		{
			eulerInput.y -= 360f;
		}
		else if (eulerInput.y < -180f)
		{
			eulerInput.y += 360f;
		}
		if (eulerInput.x > 180f)
		{
			eulerInput.x -= 360f;
		}
		else if (eulerInput.x < -180f)
		{
			eulerInput.x += 360f;
		}
		return eulerInput;
	}

	private Vector3 GetAngularVel(Quaternion rotation)
	{
		float angle = 0f;
		Vector3 axis = Vector3.zero;
		rotation.ToAngleAxis(out angle, out axis);
		axis.Normalize();
		return axis * angle;
	}

	public void CustomUpdateFunc(float dt)
	{
		if (!base.enabled)
		{
			return;
		}
		if (freezed)
		{
			rotationOld = base.transform.rotation;
			tipPositionOld = base.transform.position + base.transform.rotation * tipPositionRelativeModel;
			return;
		}
		Quaternion rotation = base.transform.rotation;
		base.transform.rotation = rotationOld;
		tipPosition = base.transform.position + base.transform.rotation * tipPositionRelativeModel;
		Vector3 fromDirection = tipPosition - base.transform.position;
		Vector3 toDirection = tipPositionOld - base.transform.position;
		Quaternion quaternion = Quaternion.FromToRotation(fromDirection, toDirection);
		quaternion = Quaternion.Inverse(base.transform.rotation) * quaternion * base.transform.rotation;
		base.transform.localRotation *= quaternion;
		Quaternion rotation2 = base.transform.rotation;
		Quaternion quaternion2 = base.transform.parent.rotation * startRotation;
		Quaternion rotation3 = Quaternion.Inverse(rotation2) * quaternion2;
		Quaternion rotation4 = Quaternion.Inverse(rotation2) * rotation;
		Vector3 vector = GetAngularVel(rotation3) / dt;
		Vector3 vector2 = GetAngularVel(rotation4) / dt;
		fromDirection = base.transform.rotation * tipPositionRelativeModel;
		Vector3 vector3 = Vector3.Cross(fromDirection, new Vector3(0f, 0f - gravity, 0f));
		vector3 = Quaternion.Inverse(rotation2) * vector3;
		angularVelocity = (angularVelocity + drag * dt * vector2 + spring * dt * vector) / (1f + drag * dt + spring * dt);
		angularVelocity += vector3 * dt;
		base.transform.rotation *= Quaternion.AngleAxis(angularVelocity.magnitude * dt, angularVelocity);
		jointEuler = (Quaternion.Inverse(startRotation) * base.transform.localRotation).eulerAngles;
		if (limitAngle)
		{
			jointEuler = RestrictEuler(jointEuler);
			jointEuler.x = clamp(jointEuler.x, xAngleLimit, xAngleSoftLimit, dt);
			jointEuler.y = clamp(jointEuler.y, yAngleLimit, yAngleSoftLimit, dt);
			jointEuler.z = clamp(jointEuler.z, zAngleLimit, zAngleSoftLimit, dt);
			Quaternion quaternion3 = Quaternion.Euler(jointEuler);
			base.transform.localRotation = startRotation * quaternion3;
		}
		rotation3 = Quaternion.Inverse(rotation2) * base.transform.rotation;
		angularVelocity = GetAngularVel(rotation3) / dt;
		tipPosition = base.transform.position + base.transform.rotation * tipPositionRelativeModel;
		tipPositionOld = tipPosition;
		rotationOld = base.transform.rotation;
	}

	private void LateUpdate()
	{
	}

	public void OnValidate()
	{
		CalculateSoftLimit();
	}

	private void CalculateSoftLimit()
	{
		xAngleSoftLimit = xAngleLimit;
		xAngleSoftLimit.x += xAngleSoftRange.x;
		xAngleSoftLimit.y -= xAngleSoftRange.y;
		yAngleSoftLimit = yAngleLimit;
		yAngleSoftLimit.x += yAngleSoftRange.x;
		yAngleSoftLimit.y -= yAngleSoftRange.y;
		zAngleSoftLimit = zAngleLimit;
		zAngleSoftLimit.x += zAngleSoftRange.x;
		zAngleSoftLimit.y -= zAngleSoftRange.y;
	}
}
