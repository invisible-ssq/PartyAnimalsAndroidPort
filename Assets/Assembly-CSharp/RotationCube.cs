using UnityEngine;

public class RotationCube : MonoBehaviour
{
	private Rigidbody Cube;

	private int RotateDir;

	private Vector3 EulerAngleVelocity;

	public float RotateTime;

	private float RotateDuration;

	public float HaltTime;

	private float HaltDuration;

	private void Start()
	{
		Cube = GetComponent<Rigidbody>();
		RotateDir = Random.Range(1, 4);
		HaltDuration = HaltTime;
		RotateDuration = RotateTime;
	}

	private void Update()
	{
		switch (RotateDir)
		{
		case 1:
			EulerAngleVelocity = new Vector3(90f / RotateTime, 0f, 0f);
			break;
		case 2:
			EulerAngleVelocity = new Vector3(0f, 90f / RotateTime, 0f);
			break;
		case 3:
			EulerAngleVelocity = new Vector3(0f, 0f, 90f / RotateTime);
			break;
		}
		if (HaltDuration <= 0f && RotateDuration > 0f)
		{
			RotateDuration -= Time.deltaTime;
			Quaternion quaternion = Quaternion.Euler(EulerAngleVelocity * Time.deltaTime);
			Cube.MoveRotation(Cube.rotation * quaternion);
		}
		else if (HaltDuration <= 0f && RotateDuration <= 0f)
		{
			HaltDuration = HaltTime;
			RotateDuration = RotateTime;
			RotateDir = Random.Range(1, 4);
		}
		else if (HaltDuration > 0f)
		{
			HaltDuration -= Time.deltaTime;
		}
	}
}
