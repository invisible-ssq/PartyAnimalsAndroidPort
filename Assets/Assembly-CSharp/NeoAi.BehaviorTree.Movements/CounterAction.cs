using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;

namespace NeoAi.BehaviorTree.Movements;

public class CounterAction : BehaviorDesigner.Runtime.Tasks.Action
{
	private List<Counter> m_Counters = new List<Counter>();

	public void RegisterCounter(System.Action action, float gapInSec, Counter.CountDown type = Counter.CountDown.RealTime)
	{
		Counter counter = new Counter(action, type, gapInSec, this);
		counter.Init();
		m_Counters.Add(counter);
	}

	public bool RemoveCounter(System.Action action)
	{
		Counter counter = null;
		foreach (Counter counter2 in m_Counters)
		{
			if (counter2.action == action)
			{
				counter = counter2;
			}
		}
		counter.Stop();
		return m_Counters.Remove(counter);
	}

	public bool ClearCounter()
	{
		for (int i = 0; i < m_Counters.Count; i++)
		{
			m_Counters[i].Stop();
		}
		m_Counters.Clear();
		return true;
	}

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
	}

	public override void OnBehaviorComplete()
	{
		ClearCounter();
		base.OnBehaviorComplete();
	}

	protected void UpdateCounters()
	{
		for (int i = 0; i < m_Counters.Count; i++)
		{
			m_Counters[i].Update();
		}
	}

	public override TaskStatus OnUpdate()
	{
		UpdateCounters();
		return base.OnUpdate();
	}
}
