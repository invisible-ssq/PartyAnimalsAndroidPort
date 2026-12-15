using UnityEngine;

namespace Recreate.T_Temp.Abzar;

public class FinalBridgeRopeToBreak : MonoBehaviour
{
	public ConfigurableJoint cJ1;

	public ConfigurableJoint cJ2;

	public ConfigurableJoint cJ3;

	public ConfigurableJoint cJ4;

	private int timeToBreak = 0;

	private int randomSeed1;

	private int randomSeed2;

	public int configurableBreakTime = 90;

	private void Start()
	{
		randomSeed1 = Random.Range(1, 100);
		randomSeed2 = Random.Range(1, 100);
	}

	private void Update()
	{
		if (!(Time.time % 1f <= Time.deltaTime) || !(cJ1 != null) || !(cJ2 != null) || !(cJ3 != null) || !(cJ4 != null) || !SingletonMonoBehaviour<StartTriggerByPlayer>.singleton.isStratTime)
		{
			return;
		}
		timeToBreak++;
		if (timeToBreak >= configurableBreakTime)
		{
			if (randomSeed1 % 2 == 0 && randomSeed2 % 2 == 0)
			{
				cJ1.breakForce = 1f;
				cJ2.breakForce = 2f;
			}
			if (randomSeed1 % 2 == 0 && randomSeed2 % 2 != 0)
			{
				cJ1.breakForce = 1f;
				cJ3.breakForce = 2f;
			}
			if (randomSeed1 % 2 != 0 && randomSeed2 % 2 == 0)
			{
				cJ2.breakForce = 1f;
				cJ4.breakForce = 2f;
			}
			if (randomSeed1 % 2 != 0 && randomSeed2 % 2 != 0)
			{
				cJ3.breakForce = 1f;
				cJ4.breakForce = 2f;
			}
		}
	}
}
