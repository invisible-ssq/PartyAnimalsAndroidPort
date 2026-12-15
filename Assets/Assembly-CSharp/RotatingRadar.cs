using UnityEngine;

public class RotatingRadar : MonoBehaviour
{
	public Rigidbody myRigidbody;

	public ConfigurableJoint joint;

	public float rotateSpeed = 1f;

	private Vector3 targetRotation = Vector3.zero;

	public GameObject myColliderGameObject;

	public GameObject gameObjectToIgnoreCollision;

	private void Start()
	{
		myRigidbody.maxAngularVelocity = 40f;
		Collider[] components = gameObjectToIgnoreCollision.GetComponents<Collider>();
		Collider[] components2 = myColliderGameObject.GetComponents<Collider>();
		Collider[] array = components2;
		foreach (Collider collider in array)
		{
			Collider[] array2 = components;
			foreach (Collider collider2 in array2)
			{
				Physics.IgnoreCollision(collider2, collider);
			}
		}
	}

	private void FixedUpdate()
	{
		targetRotation.y += Time.fixedDeltaTime * 360f * rotateSpeed;
		joint.targetRotation = Quaternion.Euler(targetRotation);
	}
}
