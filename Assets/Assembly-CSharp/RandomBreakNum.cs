using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RandomBreakNum : MonoBehaviour
{
	private List<FixedJoint> _fixedJoints;

	private List<FixedJoint> _oddFixedJoints;

	private List<FixedJoint> _evenFixedJoints;

	public float configurableWaitingBreakForce = 13340f;

	private int _randomSeed1;

	private int _randomSeed2;

	private int _randomPivot;

	private int _randomTimes = 0;

	private void Start()
	{
		_fixedJoints = new List<FixedJoint>(Object.FindObjectsOfType<FixedJoint>());
		List<FixedJoint> list = _fixedJoints.OrderBy((FixedJoint go) => go.name).ToList();
		_evenFixedJoints = new List<FixedJoint>();
		_oddFixedJoints = new List<FixedJoint>();
		for (int i = 0; i <= list.Count - 1; i++)
		{
			if ((i + 1) % 2 == 0)
			{
				_evenFixedJoints.Add(list[i]);
			}
			else
			{
				_oddFixedJoints.Add(list[i]);
			}
		}
		_randomSeed1 = Random.Range(1, 100);
		if (_randomSeed1 % 2 == 0)
		{
			_fixedJoints = _evenFixedJoints;
		}
		else
		{
			_fixedJoints = _oddFixedJoints;
		}
		_randomSeed2 = Random.Range(1, _fixedJoints.Count - 1);
		Debug.Log(_randomSeed2);
		_randomPivot = _randomSeed2;
		_evenFixedJoints[_randomSeed2].breakForce = configurableWaitingBreakForce;
		_randomSeed2 = Random.Range(1, _fixedJoints.Count - 1);
		JudgeRandomSeedSame(_randomPivot, _randomSeed2, _fixedJoints);
	}

	private void JudgeRandomSeedSame(int randomPivot, int randomSeed, List<FixedJoint> fixedJoints)
	{
		if (randomPivot == randomSeed)
		{
			randomSeed = Random.Range(1, fixedJoints.Count - 1);
			_randomTimes++;
			JudgeRandomSeedSame(randomPivot, randomSeed, fixedJoints);
		}
		else if (_randomTimes >= 10)
		{
			if (fixedJoints[_randomPivot + 1] != null)
			{
				fixedJoints[_randomPivot + 1].breakForce = configurableWaitingBreakForce;
			}
			else
			{
				fixedJoints[_randomPivot - 1].breakForce = configurableWaitingBreakForce;
			}
			_randomTimes = 0;
		}
		else
		{
			fixedJoints[randomSeed].breakForce = configurableWaitingBreakForce;
		}
	}
}
