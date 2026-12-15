using UnityEngine;

public class FreezingGunLiquidController : MonoBehaviour
{
	public bool debugMode;

	private Material liquidMat;

	public float liquidDamp = 0.9f;

	public float maxDummyAngle = 60f;

	public float gravity = 9.8f;

	public float springRadius = 1f;

	public float liquidHeight = 1f;

	private float currentDummyAngleX;

	private float currentDummyAngleZ;

	private float dummyAX;

	private float dummyAZ;

	private float dummyVX;

	private float dummyVZ;

	private Vector3 lastPosition;

	private Vector3 currentPosition;

	private Vector3 lastDummyPosition;

	private Vector3 currentDummyPosition;

	private float currentDummyVelocity = 0f;

	private float currentDummyEnergy;

	private static readonly int LiquidHeightID = Shader.PropertyToID("_LiquidHeight");

	private void Start()
	{
		liquidMat = GetComponent<MeshRenderer>().material;
		currentDummyPosition = base.transform.position + new Vector3(0f, 0f - springRadius, 0f);
		lastDummyPosition = currentDummyPosition;
	}

	private void Update()
	{
		springRadius = Mathf.Max(springRadius, 0.01f);
		currentPosition = base.transform.position;
		currentDummyPosition = currentPosition + (lastDummyPosition - currentPosition).normalized * springRadius;
		currentDummyAngleX = Mathf.Asin((currentDummyPosition.x - currentPosition.x) / springRadius);
		currentDummyAngleX = Mathf.Min(maxDummyAngle / 180f * 3.142f, currentDummyAngleX);
		currentDummyAngleZ = Mathf.Asin((currentDummyPosition.z - currentPosition.z) / springRadius);
		currentDummyAngleZ = Mathf.Min(maxDummyAngle / 180f * 3.142f, currentDummyAngleZ);
		dummyAX = Mathf.Sin(currentDummyAngleX) * gravity;
		dummyAZ = Mathf.Sin(currentDummyAngleZ) * gravity;
		float num = dummyVX * Time.deltaTime + dummyAX * Time.deltaTime * Time.deltaTime;
		float num2 = dummyVZ * Time.deltaTime + dummyAZ * Time.deltaTime * Time.deltaTime;
		float num3 = Mathf.Asin(num / (2f * springRadius)) * 2f;
		float num4 = Mathf.Asin(num2 / (2f * springRadius)) * 2f;
		Vector3 vector = currentPosition + new Vector3(Mathf.Sin(currentDummyAngleX - num3) * springRadius, (0f - Mathf.Cos(currentDummyAngleX - num3)) * springRadius, Mathf.Sin(currentDummyAngleZ - num4) * springRadius);
		currentDummyPosition = vector;
		dummyVX += dummyAX * Time.deltaTime;
		dummyVX *= liquidDamp;
		dummyVZ += dummyAZ * Time.deltaTime;
		dummyVZ *= liquidDamp;
		lastDummyPosition = currentDummyPosition;
		Vector3 vector2 = (currentPosition - currentDummyPosition).normalized;
		if (vector2.x < 0.01f && vector2.y < 0.01f && vector2.z < 0.01f)
		{
			vector2 = new Vector3(0f, 1f, 0f);
		}
		Vector3 right = base.transform.right;
		Vector3 forward = Vector3.Cross(right, vector2);
		Quaternion rotation = Quaternion.LookRotation(forward, vector2);
		base.transform.rotation = rotation;
		liquidMat.SetFloat(LiquidHeightID, liquidHeight);
	}

	private void OnDrawGizmos()
	{
		if (debugMode)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(base.transform.position, 0.1f);
			Gizmos.color = Color.magenta;
			Gizmos.DrawWireSphere(currentDummyPosition, 0.1f);
			Gizmos.color = Color.green;
			Gizmos.DrawLine(base.transform.position, currentDummyPosition);
		}
	}
}
