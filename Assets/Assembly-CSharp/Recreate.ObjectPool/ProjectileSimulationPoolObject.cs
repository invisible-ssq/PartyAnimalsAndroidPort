using Recreate.Scripts.Core.Managers;
using Replay;
using UnityEngine;

namespace Recreate.ObjectPool;

public class ProjectileSimulationPoolObject : ProjectilePoolObject
{
	private Renderer[] m_Renderers;

	private MaterialPropertyBlock[] m_MaterialPropertyBlocks;

	private static readonly int s_DissolvePhase = Shader.PropertyToID("_DissolvePhase");

	public float dissolvePhase { get; private set; } = 1f;


	private float m_ScaledDeltaTime
	{
		get
		{
			if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton != null)
			{
				return Time.deltaTime * SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed;
			}
			return Time.deltaTime;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_Renderers = GetComponentsInChildren<Renderer>();
		m_MaterialPropertyBlocks = new MaterialPropertyBlock[m_Renderers.Length];
		for (int i = 0; i < m_Renderers.Length; i++)
		{
			m_MaterialPropertyBlocks[i] = new MaterialPropertyBlock();
			m_Renderers[i].GetPropertyBlock(m_MaterialPropertyBlocks[i]);
		}
	}

	protected override void Update()
	{
		if ((SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying) || m_IsRecycled)
		{
			return;
		}
		if (m_Transform.position.y < m_RecycleHeight)
		{
			PoolManager.singleton.Recycle(category, base.gameObject);
			return;
		}
		m_ReuseTime += m_ScaledDeltaTime;
		if (m_ReuseTime > maxTime - 2f)
		{
			SetDissolveRatioPhase(1f - (m_ReuseTime - (maxTime - 2f)) * 0.5f);
		}
		if (m_ReuseTime > maxTime)
		{
			PoolManager.singleton.Recycle(category, base.gameObject);
		}
	}

	public override void OnBeforeReuse()
	{
		base.OnBeforeReuse();
		SetDissolveRatioPhase(1f);
	}

	public void SetDissolveRatioPhase(float phase)
	{
		dissolvePhase = phase;
		phase = Mathf.Clamp01(phase);
		if (m_Renderers == null)
		{
			return;
		}
		for (int i = 0; i < m_Renderers.Length; i++)
		{
			if (Mathf.Abs(phase - 1f) < 0.01f)
			{
				m_Renderers[i].SetPropertyBlock(null);
				continue;
			}
			m_MaterialPropertyBlocks[i].SetFloat(s_DissolvePhase, phase);
			m_Renderers[i].SetPropertyBlock(m_MaterialPropertyBlocks[i]);
		}
	}
}
