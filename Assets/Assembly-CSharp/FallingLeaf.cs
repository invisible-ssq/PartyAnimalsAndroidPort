using UnityEngine;

public class FallingLeaf : MonoBehaviour
{
	public Transform selfTransform;

	public Rigidbody selfRigidbody;

	public float maxSpeedOnForwardDir = 0.5f;

	public float maxSpeedOnUpAndRightDir = 2f;

	private float dirLerp;

	private Vector3 bornPos;

	private float timeSinceReset;

	private float stillDuration;

	private Vector3 localCenterOfMass = Vector3.up * 0.0435f - Vector3.forward * 0.012f;

	private Vector3 initialScale;

	private float shrinkingDur = 0f;

	private bool isShrinking = false;

	private void Start()
	{
		dirLerp = Random.Range(0.08f, 0.3f);
		selfRigidbody.maxAngularVelocity = 20f;
		selfRigidbody.centerOfMass = localCenterOfMass * selfTransform.lossyScale.x;
		selfRigidbody.solverIterations = 1;
		selfRigidbody.solverVelocityIterations = 1;
		bornPos = selfTransform.position;
		initialScale = selfTransform.localScale;
	}

	public void CustomFixedUpdate(Vector3 windDir, float windStrength, Vector3 windZoneMax, Vector3 windZoneMin, Vector3 notResetZoneMax, Vector3 notResetZoneMin)
	{
		if (timeSinceReset < 6f)
		{
			timeSinceReset += Time.fixedDeltaTime;
		}
		Vector3 velocity = selfRigidbody.velocity;
		Vector3 position = selfRigidbody.transform.position;
		if (!IsInsideNotResetZone(position, notResetZoneMax, notResetZoneMin))
		{
			ResetPosition();
		}
		else if (velocity.magnitude > 0.2f)
		{
			Vector3 forward = selfTransform.forward;
			Vector3 vector = Vector3.Project(velocity, forward);
			Vector3 vector2 = Vector3.ProjectOnPlane(velocity, forward);
			Vector3 vector3 = vector * Mathf.Max(0f, 1f - Mathf.Pow(vector.magnitude / maxSpeedOnForwardDir, 2f));
			Vector3 vector4 = vector2 * Mathf.Max(0f, 1f - Mathf.Pow(vector.magnitude / maxSpeedOnUpAndRightDir, 2f));
			vector4 = Vector3.Slerp(vector4.normalized, forward, dirLerp) * vector4.magnitude;
			Vector3 velocity2 = vector3 + vector4;
			selfRigidbody.velocity = velocity2;
			stillDuration = 0f;
		}
		else
		{
			stillDuration += Time.fixedDeltaTime;
			if (timeSinceReset > 5f && stillDuration > 2f && !isShrinking)
			{
				StartShrinking();
			}
		}
		if (isShrinking)
		{
			if (shrinkingDur > 0f)
			{
				selfTransform.localScale = initialScale * (shrinkingDur / 2f);
				shrinkingDur -= Time.fixedDeltaTime;
			}
			else
			{
				isShrinking = false;
				ResetPosition();
				ResetScale();
			}
		}
		if (IsInsideWindZone(position, windZoneMax, windZoneMin))
		{
			WindEffect(windDir, windStrength);
		}
	}

	private void ResetScale()
	{
		selfTransform.localScale = initialScale;
	}

	private void StartShrinking()
	{
		isShrinking = true;
		shrinkingDur = 2f;
	}

	private void ResetPosition()
	{
		timeSinceReset = 0f;
		selfRigidbody.velocity = Vector3.zero;
		selfRigidbody.angularVelocity = Random.insideUnitSphere * 3f;
		selfRigidbody.position = bornPos;
		selfTransform.position = bornPos;
		selfRigidbody.rotation = Quaternion.Euler(Random.insideUnitSphere * 180f);
	}

	private void WindEffect(Vector3 windDir, float windStrength)
	{
		selfRigidbody.AddForce(windDir * windStrength, ForceMode.Force);
	}

	private bool IsInsideWindZone(Vector3 pos, Vector3 windZoneMax, Vector3 windZoneMin)
	{
		return pos.x < windZoneMax.x && pos.y < windZoneMax.y && pos.z < windZoneMax.z && pos.x > windZoneMin.x && pos.y > windZoneMin.y && pos.z > windZoneMin.z;
	}

	private bool IsInsideNotResetZone(Vector3 pos, Vector3 notResetZoneMax, Vector3 notResetZoneMin)
	{
		return pos.x < notResetZoneMax.x && pos.y < notResetZoneMax.y && pos.z < notResetZoneMax.z && pos.x > notResetZoneMin.x && pos.y > notResetZoneMin.y && pos.z > notResetZoneMin.z;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
	}
}
