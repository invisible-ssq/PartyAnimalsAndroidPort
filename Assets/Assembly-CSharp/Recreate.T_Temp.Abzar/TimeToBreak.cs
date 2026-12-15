using UnityEngine;

namespace Recreate.T_Temp.Abzar;

public class TimeToBreak : MonoBehaviour
{
	public float forceToBreak = 1334f;

	private FixedJoint fixedJoint;

	private int timeToFall = 0;

	public ConfigurableJoint otherCJ;

	private ConfigurableJoint thisCJ;

	private SpringJoint springJoint;

	public int configurTimeToFall = 10;

	private int configurTimeToBreakSpringJoint = 3;

	private bool isSetCJAngularFree = false;

	public void Start()
	{
		fixedJoint = GetComponent<FixedJoint>();
		thisCJ = GetComponent<ConfigurableJoint>();
		springJoint = GetComponent<SpringJoint>();
	}

	public void Update()
	{
		if (Time.time % 1f <= Time.deltaTime && fixedJoint != null && SingletonMonoBehaviour<StartTriggerByPlayer>.singleton.isStratTime)
		{
			fixedJoint.breakForce -= forceToBreak;
		}
		else if (Time.time % 1f <= Time.deltaTime && fixedJoint == null && SingletonMonoBehaviour<StartTriggerByPlayer>.singleton.isStratTime)
		{
			timeToFall++;
		}
		if (fixedJoint == null && !isSetCJAngularFree)
		{
			thisCJ.angularXMotion = ConfigurableJointMotion.Free;
			otherCJ.angularXMotion = ConfigurableJointMotion.Free;
			isSetCJAngularFree = true;
		}
		if (timeToFall == configurTimeToFall && thisCJ != null)
		{
			thisCJ.breakForce = 1f;
		}
		else if (timeToFall == configurTimeToFall && otherCJ != null)
		{
			otherCJ.breakForce = 1f;
		}
		if (timeToFall == configurTimeToBreakSpringJoint && springJoint != null)
		{
			springJoint.breakForce = 1f;
		}
	}
}
