using UnityEngine;

public class RotorController : MonoBehaviour
{
	public Rigidbody innerRotor;

	public Rigidbody outerRotor;

	public Transform innerJoint;

	public Transform outerJoint;

	public Vector3 rotSpeed = new Vector3(20f, 0f, 0f);

	public void UpdateRotorRotation()
	{
		innerRotor.MovePosition(innerJoint.position);
		outerRotor.MovePosition(outerJoint.position);
		innerJoint.Rotate(rotSpeed * GreenUtility.DeltaTime);
		outerJoint.Rotate(-rotSpeed * GreenUtility.DeltaTime);
		innerRotor.MoveRotation(innerJoint.rotation);
		outerRotor.MoveRotation(outerJoint.rotation);
	}
}
