using System;
using System.Collections;
using Recreate.Scripts.Core.Managers;
using Replay;
using UnityEngine;

[DisallowMultipleComponent]
public class BaseRecycleMonitor : PropGrabMonitor
{
	protected const string kDissolvePhase = "_DissolvePhase";

	protected Renderer[] m_Renderers;

	public Action onDissolveEffectFinished;

	public bool waitingToRecycle { get; protected set; }

	public bool isDisabled { get; set; }

	public Vector3 recyclePos { get; protected set; }

	public float matPhase { get; protected set; } = 1f;


	protected static float m_EffectSpeed
	{
		get
		{
			if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton != null)
			{
				return Time.deltaTime / 2f * SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed;
			}
			return Time.deltaTime / 2f;
		}
	}

	public virtual void Awake()
	{
		m_Renderers = GetComponentsInChildren<Renderer>();
	}

	public virtual void InitMatPhase()
	{
		if (m_Renderers != null && m_Renderers.Length != 0)
		{
			matPhase = m_Renderers[0].material.GetFloat("_DissolvePhase");
		}
	}

	protected virtual void MoveToRecyclePos()
	{
		base.transform.position = recyclePos;
	}

	public void PlayDissolveEffect()
	{
		if (!waitingToRecycle)
		{
			waitingToRecycle = true;
			StartCoroutine(DissolvingOut());
		}
	}

	protected virtual IEnumerator DissolvingOut()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			MoveToRecyclePos();
			float countDown = 2f;
			while (countDown > 0f)
			{
				countDown -= Time.deltaTime;
				yield return new WaitUntil(() => SingletonMonoBehaviour<ReplayManager>.singleton == null || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying);
			}
		}
		else
		{
			if (m_Renderers != null && m_Renderers.Length != 0)
			{
				Material mat = m_Renderers[0].material;
				float currentPhase = mat.GetFloat("_DissolvePhase");
				while (currentPhase > 0f)
				{
					SetMatPhaseForAllRenderer(currentPhase - m_EffectSpeed);
					currentPhase = mat.GetFloat("_DissolvePhase");
					yield return new WaitUntil(() => SingletonMonoBehaviour<ReplayManager>.singleton == null || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying);
				}
			}
			MoveToRecyclePos();
		}
		yield return null;
		onDissolveEffectFinished?.Invoke();
		waitingToRecycle = false;
	}

	public void PlayAppearEffect()
	{
		StartCoroutine(FormingUp());
	}

	private IEnumerator FormingUp()
	{
		if (m_Renderers == null || m_Renderers.Length == 0)
		{
			yield break;
		}
		Renderer[] renderers = m_Renderers;
		foreach (Renderer renderer3 in renderers)
		{
			Material[] materials = renderer3.materials;
			foreach (Material subMat in materials)
			{
				subMat.SetFloat("_DissolvePhase", 0f);
			}
		}
		Renderer[] renderers2 = m_Renderers;
		foreach (Renderer renderer2 in renderers2)
		{
			renderer2.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
		}
		Material mat = m_Renderers[0].material;
		float currentPhase = mat.GetFloat("_DissolvePhase");
		while (currentPhase < 1f)
		{
			SetMatPhaseForAllRenderer(currentPhase + m_EffectSpeed);
			currentPhase = mat.GetFloat("_DissolvePhase");
			yield return new WaitUntil(() => SingletonMonoBehaviour<ReplayManager>.singleton == null || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying);
		}
		Renderer[] renderers3 = m_Renderers;
		foreach (Renderer renderer in renderers3)
		{
			renderer.motionVectorGenerationMode = MotionVectorGenerationMode.Object;
		}
	}

	public void SetMatPhaseForAllRenderer(float newPhase)
	{
		matPhase = newPhase;
		Renderer[] renderers = m_Renderers;
		foreach (Renderer renderer in renderers)
		{
			Material[] materials = renderer.materials;
			foreach (Material material in materials)
			{
				material.SetFloat("_DissolvePhase", newPhase);
			}
		}
	}
}
