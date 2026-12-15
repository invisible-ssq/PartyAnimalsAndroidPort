using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
	public HingeJoint fanLeafHinge;

	public GameObject fanForce;

	public float fanLeafVelovity = 1000f;

	public float fanLeafForce = 4000f;

	private void Start()
	{
	}

	private void Update()
	{
		if (GetComponent<ElectricStates>().IsElectrified)
		{
			JointMotor motor = fanLeafHinge.motor;
			motor.force = fanLeafForce;
			motor.targetVelocity = fanLeafVelovity;
			motor.freeSpin = false;
			fanLeafHinge.motor = motor;
			fanLeafHinge.useMotor = true;
		}
		else
		{
			JointMotor motor2 = fanLeafHinge.motor;
			motor2.force = fanLeafForce;
			motor2.targetVelocity = 0f;
			motor2.freeSpin = false;
			fanLeafHinge.motor = motor2;
			fanLeafHinge.useMotor = true;
		}
	}
}
