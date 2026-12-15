using UnityEngine;

public class RotationThruster : MonoBehaviour
{
	public float PowerC;

	public Transform[] thrusters;

	private void FixedUpdate()
	{
		Transform[] array = thrusters;
		foreach (Transform transform in array)
		{
			float num = 1f - thrusters[0].transform.position.z / thrusters[1].transform.position.z;
			float num2 = 1f - thrusters[2].transform.position.z / thrusters[3].transform.position.z;
			if (Input.GetKey(KeyCode.F))
			{
				if (thrusters[0].transform.rotation.z > thrusters[1].transform.position.z)
				{
					Vector3 vector = base.transform.forward * PowerC * (0f - num);
					vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
					thrusters[1].GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Force);
				}
				if (thrusters[0].transform.position.z < thrusters[1].transform.position.z)
				{
					Vector3 vector = base.transform.forward * PowerC * num;
					vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
					thrusters[0].GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Force);
				}
				if (thrusters[2].transform.position.z > thrusters[3].transform.position.z)
				{
					Vector3 vector = base.transform.forward * PowerC * (0f - num2);
					vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
					thrusters[3].GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Force);
				}
				if (thrusters[2].transform.position.z < thrusters[3].transform.position.z)
				{
					Vector3 vector = base.transform.forward * PowerC * num2;
					vector = vector * Time.deltaTime * GetComponent<Rigidbody>().mass;
					thrusters[2].GetComponent<Rigidbody>().AddForceAtPosition(vector, transform.position, ForceMode.Force);
				}
			}
		}
	}
}
