using UnityEngine;

public class BalanceThruster : MonoBehaviour
{
	public float PowerB;

	public Transform[] thrusters;

	private void FixedUpdate()
	{
		Transform[] array = thrusters;
		foreach (Transform transform in array)
		{
			float num = 1f - thrusters[0].transform.position.y / thrusters[1].transform.position.y;
			float num2 = 1f - thrusters[2].transform.position.y / thrusters[3].transform.position.y;
			if (Input.GetKey(KeyCode.F))
			{
				if (thrusters[0].transform.position.y > thrusters[1].transform.position.y)
				{
					Vector3 vector = base.transform.up * PowerB * (0f - num);
					vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
					thrusters[1].GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Acceleration);
				}
				if (thrusters[0].transform.position.y < thrusters[1].transform.position.y)
				{
					Vector3 vector = base.transform.up * PowerB * num;
					vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
					thrusters[0].GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Acceleration);
				}
				if (thrusters[2].transform.position.y > thrusters[3].transform.position.y)
				{
					Vector3 vector = base.transform.up * PowerB * (0f - num2);
					vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
					thrusters[3].GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Acceleration);
				}
				if (thrusters[2].transform.position.y < thrusters[3].transform.position.y)
				{
					Vector3 vector = base.transform.up * PowerB * num2;
					vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
					thrusters[2].GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Acceleration);
				}
			}
		}
	}
}
