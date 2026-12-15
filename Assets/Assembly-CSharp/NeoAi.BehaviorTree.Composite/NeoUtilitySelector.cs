using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite;

[TaskCategory("NeoAi")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class NeoUtilitySelector : UtilitySelector
{
	protected float m_UnUpdateingInSec = 0f;

	protected float m_UpdateingInSec = 0f;

	protected bool m_IsUpdating = false;

	[UnityEngine.Tooltip("The context of the agent")]
	public SharedGameObject PlayerInterfacesWrapper;

	private IPlayerContext m_IPlayerContext = null;

	private IHostedCtrlPlayer m_IPlayerCtrl;

	private INormalizedUtility m_INormalizedUtility;

	[UnityEngine.Tooltip("The context of the scene")]
	public SharedGameObject SceneInterfacesWrapper;

	private ISceneContext m_ISceneContext;

	private List<Counter> m_Counters = new List<Counter>();

	protected const float c_CheckUpdatingGap = 0.2f;

	[SerializeField]
	protected float m_ActionUtilityValue = 0f;

	protected float m_ActionUtilityBouns = 0f;

	protected float m_ActionCoolDownInSec = 0f;

	protected float[] m_ChildBehaviorTypes = new float[2];

	public bool IsRunning => m_IsUpdating;

	protected IPlayerContext curPlayerContext
	{
		get
		{
			if (m_IPlayerContext == null && PlayerInterfacesWrapper.Value != null)
			{
				m_IPlayerContext = PlayerInterfacesWrapper.Value.GetComponent<PlayerAiInterfacesWrapper>().Context;
			}
			return m_IPlayerContext;
		}
	}

	protected IHostedCtrlPlayer curPlayerCtrl
	{
		get
		{
			if (m_IPlayerCtrl == null && PlayerInterfacesWrapper.Value != null)
			{
				m_IPlayerCtrl = PlayerInterfacesWrapper.Value.GetComponent<PlayerAiInterfacesWrapper>().Controller;
			}
			return m_IPlayerCtrl;
		}
	}

	protected INormalizedUtility curUntilityCounter
	{
		get
		{
			if (m_INormalizedUtility == null && PlayerInterfacesWrapper.Value != null)
			{
				m_INormalizedUtility = PlayerInterfacesWrapper.Value.GetComponent<PlayerAiInterfacesWrapper>().UntilityCounter;
			}
			return m_INormalizedUtility;
		}
	}

	protected ISceneContext curSceneContext
	{
		get
		{
			if (m_ISceneContext == null && SceneInterfacesWrapper.Value != null)
			{
				m_ISceneContext = SceneInterfacesWrapper.Value.GetComponent<SceneContextWrapper>().Context;
			}
			return m_ISceneContext;
		}
	}

	public virtual BehaviorType Behavior => BehaviorType.Invalid;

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

	public override bool OnReevaluationStarted()
	{
		UpdateCounters();
		return base.OnReevaluationStarted();
	}

	public override void OnAwake()
	{
		curPlayerContext.AddAction(HandleCounter_UnActiveRecord, 0.2f);
		RegisterCounter(HandleCounter_ActiveRecord, 0.2f, Counter.CountDown.UpdateTime);
		base.OnAwake();
	}

	public override void OnStart()
	{
		base.OnStart();
		m_UnUpdateingInSec = 0f;
		m_UpdateingInSec = 0f;
		m_IsUpdating = true;
		curUntilityCounter.CacheDurationUtility(Behavior, isUsing: true, m_UpdateingInSec);
	}

	private void HandleCounter_UnActiveRecord()
	{
		if (curUntilityCounter != null)
		{
			if (!m_IsUpdating)
			{
				m_UnUpdateingInSec += 0.2f;
			}
			if (m_ActionCoolDownInSec > 0f)
			{
				m_ActionCoolDownInSec -= 0.2f;
			}
			if (!m_IsUpdating)
			{
				curUntilityCounter.CacheDurationUtility(Behavior, isUsing: false, m_UnUpdateingInSec);
			}
		}
	}

	private void HandleCounter_ActiveRecord()
	{
		if (curUntilityCounter != null)
		{
			if (m_IsUpdating)
			{
				m_UpdateingInSec += 0.2f;
			}
			if (m_IsUpdating)
			{
				curUntilityCounter.CacheDurationUtility(Behavior, isUsing: true, m_UpdateingInSec);
			}
		}
	}

	public override float GetUtility()
	{
		if (!curSceneContext.IsBehaviorValidInActionMap(curPlayerContext, Behavior))
		{
			m_ActionCoolDownInSec = 3f;
		}
		if (m_ActionCoolDownInSec > 0f)
		{
			m_ActionUtilityValue = 0f;
		}
		return m_ActionUtilityValue + m_ActionUtilityBouns;
	}

	public override bool IsOverlapUtilityAvailable()
	{
		if (!IsRunning)
		{
			return false;
		}
		float num = UtilityMovement.Uti_ActiveDuration(curUntilityCounter, Behavior);
		if (num > 0.9f)
		{
			return false;
		}
		return true;
	}

	public override void OnReevaluationEnded(TaskStatus status)
	{
		reevaluating = false;
		if (m_ChildBehaviorTypes.Length != availableChildren.Count)
		{
			m_ChildBehaviorTypes = new float[availableChildren.Count];
		}
		int num = currentChildIndex;
		highestUtility = float.MinValue;
		for (int i = 0; i < availableChildren.Count; i++)
		{
			float utility = children[availableChildren[i]].GetUtility();
			m_ChildBehaviorTypes[i] = utility;
			if (utility > highestUtility)
			{
				highestUtility = utility;
				currentChildIndex = availableChildren[i];
			}
		}
		if (curPlayerContext.GetDifficultyContext() == null || children[currentChildIndex].IsOverlapUtilityAvailable())
		{
		}
		if (num != currentChildIndex)
		{
			BehaviorManager.instance.Interrupt(base.Owner, children[num], this);
			children[num].OnInterrupt(children[currentChildIndex]);
			children[currentChildIndex].InterruptTask(children[num]);
			executionStatus = TaskStatus.Inactive;
		}
		m_ActionUtilityBouns = TransferHierarchyUtilityBouns(children[currentChildIndex].GetActiveHierarchyUtility());
	}

	protected float TransferHierarchyUtilityBouns(UtiltyBouns utityBouns)
	{
		return 2.5f * (float)utityBouns;
	}

	public override void InterruptTask(Task runTask)
	{
		m_UnUpdateingInSec = 0f;
		m_UpdateingInSec = 0f;
		m_IsUpdating = true;
		curUntilityCounter.CacheDurationUtility(Behavior, isUsing: true, m_UpdateingInSec);
	}

	public override void OnInterrupt(Task runTask)
	{
		curUntilityCounter.CacheDurationUtility(Behavior, isUsing: false, m_UpdateingInSec);
		m_UpdateingInSec = 0f;
		m_IsUpdating = false;
		children[currentChildIndex].OnInterrupt(runTask);
	}
}
