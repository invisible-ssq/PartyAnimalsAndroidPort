using UnityEngine;

public class Fan : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public float rotSpeedX = 0f;

	public float rotSpeedY = 0f;

	public float rotSpeedZ = 0f;

	private float rotX = 0f;

	private float rotY = 0f;

	private float rotZ = 0f;

	private void Start()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
		FanSpin();
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		rotX += rotSpeedX;
		rotY += rotSpeedY;
		rotZ += rotSpeedZ;
		if (rotX >= 360f)
		{
			rotX = 0f;
		}
		if (rotY >= 360f)
		{
			rotY = 0f;
		}
		if (rotZ >= 360f)
		{
			rotZ = 0f;
		}
		GetComponent<Rigidbody>().MoveRotation(Quaternion.Euler(rotX, rotY, rotZ));
	}

	private void FanSpin()
	{
	}
}
