#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Suyi;

public class FSM<TContext>
{
	public abstract class State
	{
		internal FSM<TContext> Parent { get; set; }

		protected TContext Context => Parent._context;

		protected void TransitionTo<TState>() where TState : State
		{
			Parent.TransitionTo<TState>();
		}

		public virtual void Init()
		{
		}

		public virtual void OnEnter()
		{
		}

		public virtual void OnExit()
		{
		}

		public virtual void Update()
		{
		}

		public virtual void FixedUpdate()
		{
		}

		public virtual void LateUpdate()
		{
		}

		public virtual void CleanUp()
		{
		}
	}

	private readonly TContext _context;

	private readonly Dictionary<Type, State> _stateCache = new Dictionary<Type, State>();

	private State _pendingState;

	public State CurrentState { get; private set; }

	public FSM(TContext context)
	{
		_context = context;
	}

	public void Update()
	{
		PerformPendingTransition();
		Debug.Assert(CurrentState != null, "Updating FSM with null current state. Did you forget to transition to a starting state?");
		CurrentState.Update();
		PerformPendingTransition();
	}

	public void FixedUpdate()
	{
		PerformPendingTransition();
		Debug.Assert(CurrentState != null, "Updating FSM with null current state. Did you forget to transition to a starting state?");
		CurrentState.FixedUpdate();
		PerformPendingTransition();
	}

	public void LateUpdate()
	{
		PerformPendingTransition();
		Debug.Assert(CurrentState != null, "Updating FSM with null current state. Did you forget to transition to a starting state?");
		CurrentState.LateUpdate();
		PerformPendingTransition();
	}

	public void TransitionTo<TState>() where TState : State
	{
		_pendingState = GetOrCreateState<TState>();
	}

	private void PerformPendingTransition()
	{
		if (_pendingState != null)
		{
			if (CurrentState != null)
			{
				CurrentState.OnExit();
			}
			CurrentState = _pendingState;
			CurrentState.OnEnter();
			_pendingState = null;
		}
	}

	private TState GetOrCreateState<TState>() where TState : State
	{
		if (_stateCache.TryGetValue(typeof(TState), out var value))
		{
			return (TState)value;
		}
		TState val = Activator.CreateInstance<TState>();
		val.Parent = this;
		val.Init();
		_stateCache[typeof(TState)] = val;
		return val;
	}
}
