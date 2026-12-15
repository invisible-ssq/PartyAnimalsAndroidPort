using UnityEngine;

public class CheckPointGate : MonoBehaviour
{
	public GameObject LeftGate;

	public GameObject RightGate;

	public GameObject PassLight;

	public GameObject BanLight;

	public ConfigurableJoint LeftJoint;

	public ConfigurableJoint RightJoint;

	public JointDrive LeftDrive;

	public JointDrive RightDrive;

	private void Start()
	{
		LeftJoint = LeftGate.GetComponent<ConfigurableJoint>();
		RightJoint = RightGate.GetComponent<ConfigurableJoint>();
		LeftDrive = LeftGate.GetComponent<ConfigurableJoint>().angularYZDrive;
		RightDrive = RightGate.GetComponent<ConfigurableJoint>().angularYZDrive;
		PassLight.SetActive(value: true);
		BanLight.SetActive(value: false);
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && (other.name.StartsWith("Parcel") || other.name.StartsWith("Props")))
		{
			LeftDrive.positionSpring = 10000f;
			LeftJoint.angularYZDrive = LeftDrive;
			RightDrive.positionSpring = 10000f;
			RightJoint.angularYZDrive = LeftDrive;
			PassLight.SetActive(value: false);
			BanLight.SetActive(value: true);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && (other.name.StartsWith("Parcel") || other.name.StartsWith("Props")))
		{
			LeftDrive.positionSpring = 50f;
			LeftJoint.angularYZDrive = LeftDrive;
			RightDrive.positionSpring = 50f;
			RightJoint.angularYZDrive = LeftDrive;
			PassLight.SetActive(value: true);
			BanLight.SetActive(value: false);
		}
	}
}
