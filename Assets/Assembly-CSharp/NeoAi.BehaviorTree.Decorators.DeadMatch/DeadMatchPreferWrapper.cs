using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Decorators.DeadMatch;

[TaskCategory("NeoAi/DeadMatch")]
public abstract class DeadMatchPreferWrapper : NeoDecorator
{
	[SerializeField]
	protected float m_ActionUtilityValue = 0f;

	protected IDeadMatchDispositionContext m_IDispositionContext = null;

	private List<Counter> m_Counters = new List<Counter>();

	protected IDeadMatchDispositionContext curDispositionContext
	{
		get
		{
			if (m_IDispositionContext == null && PlayerInterfacesWrapper.Value != null)
			{
				m_IDispositionContext = PlayerInterfacesWrapper.Value.GetComponent<DeadMatchPlayerAiWrapper>().DispositionContext;
			}
			return m_IDispositionContext;
		}
	}

	public override bool CanExecute()
	{
		return true;
	}

	public override bool CanReevaluate()
	{
		return true;
	}

	public override void OnInterrupt(Task runTask)
	{
		m_ActionUtilityValue = 0f;
		children[0].OnInterrupt(runTask);
	}

	public override void InterruptTask(Task runTask)
	{
		children[0].InterruptTask(runTask);
	}

	public override float GetUtility()
	{
		return 0f;
	}

	public void RegisterCounter(System.Action action, float gapInSec, Counter.CountDown type = Counter.CountDown.RealTime)
	{
		Counter counter = new Counter(action, type, gapInSec, this);
		counter.Init();
		m_Counters.Add(counter);
	}

	public bool RemoveCounter(Counter counter)
	{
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
