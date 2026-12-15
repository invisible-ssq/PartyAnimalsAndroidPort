using UnityEngine;

public class GateCtrl : MonoBehaviour
{
	public GameObject gate;

	public JointDrive jd;

	public JointDrive originJd;

	public int trigger;

	private void Start()
	{
		originJd = gate.GetComponent<ConfigurableJoint>().yDrive;
		jd.positionSpring = 80000f;
		jd.positionDamper = 20000f;
		jd.maximumForce = 3.402823E+38f;
	}

	private void Update()
	{
		if (trigger == 1)
		{
			gate.GetComponent<ConfigurableJoint>().yDrive = jd;
		}
		if (trigger == 0)
		{
			gate.GetComponent<ConfigurableJoint>().yDrive = originJd;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Switch"))
		{
			trigger = 1;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("Switch"))
		{
			trigger = 0;
		}
	}
}
