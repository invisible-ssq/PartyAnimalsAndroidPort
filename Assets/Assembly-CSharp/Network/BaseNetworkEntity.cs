using Bolt;
using UnityEngine;

namespace Network;

public abstract class BaseNetworkEntity<TState> : EntityEventListener<TState>, IPriorityCalculator
{
	public bool alwaysSync;

	protected bool m_IsAttached = false;

	public bool Always => alwaysSync;

	protected virtual void Awake()
	{
		if (!BoltNetwork.isRunning)
		{
			Object.Destroy(this);
		}
	}

	public override void Attached()
	{
		base.Attached();
		m_IsAttached = true;
	}

	public override void Detached()
	{
		base.Detached();
		m_IsAttached = false;
	}

	public virtual float CalculateStatePriority(BoltConnection connection, int skipped)
	{
		return 1f;
	}

	public virtual float CalculateEventPriority(BoltConnection connection, Bolt.Event evnt)
	{
		return 1f;
	}
}
public abstract class BaseNetworkEntity : EntityEventListener, IPriorityCalculator
{
	public bool alwaysSync;

	protected bool m_IsAttached = false;

	public bool Always => alwaysSync;

	protected virtual void Awake()
	{
		if (!BoltNetwork.isRunning)
		{
			Object.Destroy(this);
		}
	}

	public override void Attached()
	{
		base.Attached();
		m_IsAttached = true;
	}

	public override void Detached()
	{
		base.Detached();
		m_IsAttached = false;
	}

	public virtual float CalculateStatePriority(BoltConnection connection, int skipped)
	{
		return 1f;
	}

	public virtual float CalculateEventPriority(BoltConnection connection, Bolt.Event evnt)
	{
		return 1f;
	}
}
