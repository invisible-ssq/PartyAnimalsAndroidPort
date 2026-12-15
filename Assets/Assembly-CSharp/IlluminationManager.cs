using System.Collections.Generic;
using DG.Tweening;
using Suyi;
using UnityEngine;

public class IlluminationManager : NetworkBehaviour
{
	private class IdleState : FSM<IlluminationManager>.State
	{
	}

	private class InitialDarkState : FSM<IlluminationManager>.State
	{
		private float timer;

		public override void Update()
		{
			base.Update();
			timer += Time.deltaTime;
			if (timer >= base.Context.InitialInterval)
			{
				TransitionTo<CompleteIlluminationState>();
			}
		}
	}

	private class CompleteIlluminationState : FSM<IlluminationManager>.State
	{
		private float timer;

		public override void OnEnter()
		{
			base.OnEnter();
			timer = 0f;
			for (int i = 0; i < base.Context.Nodes.Count; i++)
			{
				Renderer renderer = base.Context.Nodes[i];
				if (base.Context.Nodes[i].GetComponent<IlluminationNode>().IsControllableByManager)
				{
					DOTween.To(() => base.Context.IlluminationAlpha, delegate(float x)
					{
						base.Context.IlluminationAlpha = x;
					}, 0f, base.Context.ToIlluminationDuration);
				}
			}
		}

		public override void Update()
		{
			base.Update();
			timer += Time.deltaTime;
			if (timer >= base.Context.ToIlluminationDuration + base.Context.CompleteIlluminationDuration)
			{
				TransitionTo<CompleteInvisibleState>();
			}
		}
	}

	private class CompleteInvisibleState : FSM<IlluminationManager>.State
	{
		private float timer;

		public override void OnEnter()
		{
			base.OnEnter();
			timer = 0f;
			for (int i = 0; i < base.Context.Nodes.Count; i++)
			{
				Renderer renderer = base.Context.Nodes[i];
				if (base.Context.Nodes[i].GetComponent<IlluminationNode>().IsControllableByManager)
				{
					DOTween.To(() => base.Context.IlluminationAlpha, delegate(float x)
					{
						base.Context.IlluminationAlpha = x;
					}, 1f, base.Context.ToInvisibleDuration);
				}
			}
		}

		public override void Update()
		{
			base.Update();
			timer += Time.deltaTime;
			if (timer >= base.Context.ToInvisibleDuration + base.Context.CompleteInvisibleDuration)
			{
				TransitionTo<CompleteIlluminationState>();
			}
		}
	}

	private class IlluminatedState : FSM<IlluminationManager>.State
	{
		public override void OnEnter()
		{
			base.OnEnter();
			for (int i = 0; i < base.Context.Nodes.Count; i++)
			{
				Renderer renderer = base.Context.Nodes[i];
				base.Context.IlluminationAlpha = 0f;
			}
			if (base.Context.NextIlluminationManager != null)
			{
				base.Context.NextIlluminationManager.StartLifeCycle();
			}
		}
	}

	public float InitialInterval = 1f;

	public float ToIlluminationDuration = 0f;

	public float CompleteIlluminationDuration = 0.2f;

	public float ToInvisibleDuration = 0.5f;

	public float CompleteInvisibleDuration = 3f;

	public IlluminationManager NextIlluminationManager;

	public bool StartOnAwake = false;

	[SyncField]
	public float IlluminationAlpha;

	private List<Renderer> Nodes = new List<Renderer>();

	private Renderer MyRenderer;

	private FSM<IlluminationManager> IlluminationFSM;

	private void Start()
	{
		MyRenderer = GetComponent<Renderer>();
		if (MyRenderer != null)
		{
			Nodes.Add(MyRenderer);
		}
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Nodes.Add(base.transform.GetChild(i).GetComponent<Renderer>());
		}
		IlluminationFSM = new FSM<IlluminationManager>(this);
		if (StartOnAwake)
		{
			IlluminationFSM.TransitionTo<InitialDarkState>();
		}
		else
		{
			IlluminationFSM.TransitionTo<IdleState>();
		}
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			IlluminationFSM.Update();
		}
		for (int i = 0; i < Nodes.Count; i++)
		{
			Nodes[i].material.SetFloat("_CutoutOpacity", IlluminationAlpha);
		}
	}

	public void StartLifeCycle()
	{
		if (IlluminationFSM.CurrentState.GetType().Equals(typeof(IdleState)))
		{
			IlluminationFSM.TransitionTo<InitialDarkState>();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other.name.ToLower().Contains("green") && !IlluminationFSM.CurrentState.GetType().Equals(typeof(IlluminatedState)))
		{
			IlluminationFSM.TransitionTo<IlluminatedState>();
		}
	}
}
