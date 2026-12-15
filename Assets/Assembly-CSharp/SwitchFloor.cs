using UnityEngine;

public class SwitchFloor : MonoBehaviour
{
	public static bool switchOn = false;

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.name == "Plane")
		{
			switchOn = true;
		}
		Debug.Log(switchOn);
	}

	private void Update()
	{
		switchOn = false;
	}
}
