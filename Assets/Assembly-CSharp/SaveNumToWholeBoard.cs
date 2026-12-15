using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SaveNumToWholeBoard : MonoBehaviour
{
	private List<ConfigurableJoint> _configurableJointsGroup;

	private List<ConfigurableJoint> _boardJointsGroup;

	private int _randomSeed;

	private float _boardOneSideTotalForceTimes = 0f;

	private float _boardIndexNum = 0f;

	private float _oneSideTotalBreakForce;

	private float _boardOneSideTotalNumber = 0f;

	private void Start()
	{
		_configurableJointsGroup = new List<ConfigurableJoint>(Object.FindObjectsOfType<ConfigurableJoint>());
		_boardJointsGroup = new List<ConfigurableJoint>();
		for (int i = 0; i < _configurableJointsGroup.Count; i++)
		{
			if (_configurableJointsGroup[i].name.StartsWith("Board"))
			{
				_boardJointsGroup.Add(_configurableJointsGroup[i]);
			}
		}
		_boardJointsGroup = _boardJointsGroup.OrderBy((ConfigurableJoint go) => go.name).ToList();
		_randomSeed = Random.Range(2, _boardJointsGroup.Count - 3);
		LeftForceSave();
		RightForceSave();
		if (_randomSeed % 2 != 0)
		{
			_boardJointsGroup[_randomSeed].breakForce = float.PositiveInfinity;
			_boardJointsGroup[_randomSeed - 1].breakForce = float.PositiveInfinity;
		}
		else
		{
			_boardJointsGroup[_randomSeed].breakForce = float.PositiveInfinity;
			_boardJointsGroup[_randomSeed + 1].breakForce = float.PositiveInfinity;
		}
	}

	private void LeftForceSave()
	{
		if (_randomSeed % 2 == 0)
		{
			_boardOneSideTotalNumber = _randomSeed / 2;
		}
		else
		{
			_boardOneSideTotalNumber = (_randomSeed - 1) / 2;
		}
		for (int i = 1; (float)i <= _boardOneSideTotalNumber; i++)
		{
			_boardOneSideTotalForceTimes += i;
		}
		_oneSideTotalBreakForce = 100000f / _boardOneSideTotalNumber * _boardOneSideTotalForceTimes;
		for (int j = 0; j <= _randomSeed - 1; j++)
		{
			if (j % 2 != 0 && j != 0)
			{
				_boardJointsGroup[j].breakForce = _boardJointsGroup[j - 1].breakForce;
			}
			else if (j != _randomSeed - 1)
			{
				_boardIndexNum += 1f;
				_boardJointsGroup[j].breakForce = _oneSideTotalBreakForce / _boardOneSideTotalForceTimes * _boardIndexNum;
			}
		}
		_boardOneSideTotalForceTimes = 0f;
		_boardIndexNum = 0f;
	}

	private void RightForceSave()
	{
		if (_randomSeed % 2 == 0)
		{
			_boardOneSideTotalNumber = (_boardJointsGroup.Count - _randomSeed - 2) / 2;
		}
		else
		{
			_boardOneSideTotalNumber = (_boardJointsGroup.Count - _randomSeed - 1) / 2;
		}
		for (int i = 1; (float)i <= _boardOneSideTotalNumber; i++)
		{
			_boardOneSideTotalForceTimes += i;
		}
		_oneSideTotalBreakForce = 100000f / _boardOneSideTotalNumber * _boardOneSideTotalForceTimes;
		for (int num = _boardJointsGroup.Count - 1; num >= _randomSeed + 1; num--)
		{
			if (num % 2 == 0 && num != _boardJointsGroup.Count - 1)
			{
				_boardJointsGroup[num].breakForce = _boardJointsGroup[num + 1].breakForce;
			}
			else if (num != _randomSeed + 1)
			{
				_boardIndexNum += 1f;
				_boardJointsGroup[num].breakForce = _oneSideTotalBreakForce / _boardOneSideTotalForceTimes * _boardIndexNum;
			}
		}
		_boardOneSideTotalForceTimes = 0f;
		_boardIndexNum = 0f;
	}
}
