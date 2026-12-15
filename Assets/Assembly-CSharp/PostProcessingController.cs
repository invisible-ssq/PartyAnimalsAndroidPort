using Replay;
using UnityEngine;

public class PostProcessingController : MonoBehaviour
{
	private float m_TargetPostExposure;

	private void Start()
	{
	}

	public void Fog(float percentage)
	{
	}

	public void CrimsonEffect(float percentage)
	{
	}

	public void DeathEffect()
	{
		m_TargetPostExposure = -2f;
	}

	public void ResetPpEffect()
	{
	}

	public void EnergeticEffect()
	{
		ReplayManagerNetworkEntity replayManagerEntity = ReplayManagerNetworkEntity.GetReplayManagerEntity();
		if (replayManagerEntity != null && !replayManagerEntity.isServerReplaying)
		{
		}
	}

	public void SetExposure(float ev)
	{
		m_TargetPostExposure = ev;
	}

	public void InstantSetExposure(float ev)
	{
		m_TargetPostExposure = ev;
	}

	public void OriginalEffect()
	{
	}

	public void ResoreEffect()
	{
	}

	private void LateUpdate()
	{
	}

	public float GetExposure()
	{
		return m_TargetPostExposure;
	}
}
