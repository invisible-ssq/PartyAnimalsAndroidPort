using UnityEngine;

public class CarController : MonoBehaviour
{
	public float acceleration;

	public float rotationRate;

	public float turnRotationAngle;

	public float turnRotationSeekSpeed;

	private float rotationVelocity;

	private float groundAngleVelocity;

	private void FixedUpdate()
	{
		if (Physics.Raycast(base.transform.position, base.transform.up * -1f, 3f) || Input.GetKey(KeyCode.F))
		{
			GetComponent<Rigidbody>().drag = 1f;
			Vector3 vector = base.transform.forward * acceleration * Input.GetAxis("Vertical");
			vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
			GetComponent<Rigidbody>().AddForce(vector);
		}
		else
		{
			GetComponent<Rigidbody>().drag = 0f;
		}
		Vector3 vector2 = Vector3.up * rotationRate * Input.GetAxis("Horizontal");
		vector2 = vector2 * Time.deltaTime * GetComponent<Rigidbody>().mass;
		GetComponent<Rigidbody>().AddTorque(vector2);
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.z = Mathf.SmoothDampAngle(eulerAngles.z, Input.GetAxis("Horizontal") * (0f - turnRotationAngle), ref rotationVelocity, turnRotationSeekSpeed);
		base.transform.eulerAngles = eulerAngles;
	}
}
