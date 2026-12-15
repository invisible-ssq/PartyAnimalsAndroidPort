using UnityEngine;

public class FallingCash : MonoBehaviour
{
	public Transform myTransform;

	public Rigidbody myRigidbody;

	public float maxSpeedOnForwardDir = 0.5f;

	public float maxSpeedOnUpAndRightDir = 2f;

	public Vector3 localCenterOfMass;

	private float dirLerp;

	private float staticDur = 0f;

	private void Awake()
	{
		dirLerp = Random.Range(0.08f, 0.3f);
		myRigidbody.solverIterations = 1;
		myRigidbody.solverVelocityIterations = 1;
		myRigidbody.centerOfMass = localCenterOfMass * myTransform.lossyScale.x;
		FallingCashLut.cashLut.Add(base.gameObject, this);
	}

	public void CustomFixedUpdate(Vector3 windDir, float windStrength)
	{
		if (!(staticDur > 1f))
		{
			Vector3 velocity = myRigidbody.velocity;
			if (velocity.magnitude < 0.1f)
			{
				staticDur += Time.fixedDeltaTime;
			}
			else
			{
				staticDur = 0f;
			}
			Vector3 up = myTransform.up;
			Vector3 vector = Vector3.Project(velocity, up);
			Vector3 vector2 = Vector3.ProjectOnPlane(velocity, up);
			Vector3 vector3 = vector * Mathf.Max(0f, 1f - Mathf.Pow(vector.magnitude / maxSpeedOnForwardDir, 2f));
			Vector3 vector4 = vector2 * Mathf.Max(0f, 1f - Mathf.Pow(vector.magnitude / maxSpeedOnUpAndRightDir, 2f));
			vector4 = Vector3.Slerp(vector4.normalized, up, dirLerp) * vector4.magnitude;
			Vector3 velocity2 = vector3 + vector4;
			myRigidbody.velocity = velocity2;
			WindEffect(windDir, windStrength);
		}
	}

	private void WindEffect(Vector3 windDir, float windStrength)
	{
		myRigidbody.AddForce(windDir * windStrength, ForceMode.Force);
	}

	private void OnDestroy()
	{
		FallingCashLut.cashLut.Remove(base.gameObject);
	}
}
