using System;
using System.Collections;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree;

public class Counter
{
	public enum CountDown
	{
		RealTime,
		UpdateTime
	}

	private CountDown m_Type;

	public System.Action action = null;

	private Coroutine m_Coroutine = null;

	private YieldInstruction m_YieldInstruct = null;

	private float m_GapTimeInSec = 0f;

	private readonly float m_GapTimeTotal;

	private Task m_Owner;

	public CountDown CounterType => m_Type;

	public Counter(System.Action action, CountDown type, float GapTimeInSec, Task owner = null)
	{
		this.action = action;
		m_Type = type;
		m_GapTimeInSec = GapTimeInSec;
		m_GapTimeTotal = GapTimeInSec;
		m_Owner = owner;
	}

	public void Init()
	{
		if (m_Type == CountDown.RealTime && m_Owner != null)
		{
			m_Coroutine = m_Owner.StartCoroutine(CounterRoutine());
			m_YieldInstruct = new WaitForSeconds(m_GapTimeInSec);
		}
	}

	public void Update()
	{
		if (m_Type == CountDown.UpdateTime)
		{
			m_GapTimeInSec -= BehaviorManager.instance.deltaTime;
			if (m_GapTimeInSec < 0f)
			{
				action();
				m_GapTimeInSec = m_GapTimeTotal;
			}
		}
	}

	public void Stop()
	{
		if (m_Type == CountDown.RealTime)
		{
			m_Owner.StopCoroutine(m_Coroutine);
		}
	}

	private IEnumerator CounterRoutine()
	{
		while (true)
		{
			yield return m_YieldInstruct;
			action();
		}
	}
}
