using UnityEngine;

public class Thurst : MonoBehaviour
{
	public GameObject FrontDrive;

	public GameObject BackDrive;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			FrontDrive.GetComponent<Rigidbody>().AddForce(FrontDrive.transform.forward * 2000f, ForceMode.Force);
			BackDrive.GetComponent<Rigidbody>().AddForce(BackDrive.transform.forward * 500f, ForceMode.Force);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			FrontDrive.GetComponent<Rigidbody>().AddForce(FrontDrive.transform.forward * 0f, ForceMode.Force);
			BackDrive.GetComponent<Rigidbody>().AddForce(BackDrive.transform.forward * 0f, ForceMode.Force);
		}
	}
}
