using UnityEngine;

public class RotatingGround : MonoBehaviour
{
	private Rigidbody rb;

	public Vector3 EulerAngleVelocity;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		Quaternion rot = Quaternion.Euler(base.transform.rotation.eulerAngles + EulerAngleVelocity + new Vector3(0f, Mathf.Sin(Time.timeSinceLevelLoad / 7f) * 0.003f, 0f));
		rb.MoveRotation(rot);
	}
}
