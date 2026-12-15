using UnityEngine;

public class PhysicsHelperUtil
{
	public static bool printDebugLog = true;

	public static void AddForce(Rigidbody rigidbody, Vector3 force)
	{
		rigidbody.AddForce(force);
	}

	public static void AddForce(Rigidbody rigidbody, Vector3 force, ForceMode forceMode)
	{
		rigidbody.AddForce(force, forceMode);
	}

	public static void AddForceAtPosition(Rigidbody rigidbody, Vector3 force, Vector3 position, ForceMode forceMode)
	{
		rigidbody.AddForceAtPosition(force, position, forceMode);
	}

	public static void SetRigidbodyVelocity(Rigidbody rigidbody, Vector3 velocity)
	{
		rigidbody.velocity = velocity;
	}
}
