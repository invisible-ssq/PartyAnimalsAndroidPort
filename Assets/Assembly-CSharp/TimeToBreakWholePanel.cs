using System.Collections.Generic;
using System.Linq;
using Recreate.T_Temp.Abzar;
using UnityEngine;

public class TimeToBreakWholePanel : MonoBehaviour
{
	public List<ConfigurableJoint> boardConfigurableJoints;

	private int _randomSeed1;

	private int _randomSeed2;

	public float configurableBreakTime = 1334f;

	private bool isSetCJAngularFree = false;

	private float _timer = 0f;

	private void Start()
	{
		boardConfigurableJoints = new List<ConfigurableJoint>(GetComponents<ConfigurableJoint>());
		boardConfigurableJoints = boardConfigurableJoints.OrderBy((ConfigurableJoint go) => go.name).ToList();
		_randomSeed1 = Random.Range(1, 100);
		_randomSeed2 = Random.Range(1, 100);
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<StartTriggerByPlayer>.singleton.isStratTime && Time.time % 1f < Time.deltaTime && boardConfigurableJoints[0] != null && boardConfigurableJoints[1] != null)
		{
			if (_randomSeed1 % 2 == 0)
			{
				boardConfigurableJoints[1].breakForce -= configurableBreakTime;
				if (boardConfigurableJoints[1].breakForce <= 15000f && !isSetCJAngularFree)
				{
					boardConfigurableJoints[0].angularXMotion = ConfigurableJointMotion.Free;
					boardConfigurableJoints[1].yMotion = ConfigurableJointMotion.Limited;
					isSetCJAngularFree = true;
				}
			}
			else
			{
				boardConfigurableJoints[0].breakForce -= configurableBreakTime;
				if (boardConfigurableJoints[0].breakForce <= 15000f && !isSetCJAngularFree)
				{
					boardConfigurableJoints[1].angularXMotion = ConfigurableJointMotion.Free;
					boardConfigurableJoints[0].yMotion = ConfigurableJointMotion.Limited;
					isSetCJAngularFree = true;
				}
			}
		}
		if (boardConfigurableJoints[0] != null || boardConfigurableJoints[1] != null)
		{
			if (_randomSeed2 % 2 == 0 && boardConfigurableJoints[0] == null)
			{
				boardConfigurableJoints[1].breakForce = 100f;
			}
			if (_randomSeed2 % 2 != 0 && boardConfigurableJoints[1] == null)
			{
				boardConfigurableJoints[0].breakForce = 100f;
			}
		}
	}
}
