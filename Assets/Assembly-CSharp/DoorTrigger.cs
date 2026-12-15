using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
	public float timer = 25f;

	private void OnTriggerStay(Collider other)
	{
		if (other.name.StartsWith("door"))
		{
			timer -= Time.fixedDeltaTime / 2f;
			if (timer <= 0f)
			{
				other.GetComponent<ConstantForce>().force = new Vector3(0f, 0f, 0f);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name.StartsWith("door"))
		{
			timer = 25f;
		}
	}
}
