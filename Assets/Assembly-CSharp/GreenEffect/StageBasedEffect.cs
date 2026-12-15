using UnityEngine;

namespace GreenEffect;

public abstract class StageBasedEffect : EffectTargetBase
{
	protected float m_PhaseTimeCurrent;

	public float startPhaseDuration = 1f;

	public float endPhaseDuration = 1f;

	protected bool m_StartPhaseStarted = false;

	protected bool m_EndPhaseStarted = false;

	protected int m_StageFlag = 0;

	protected const int defaultPhase = 0;

	protected const int startPhase = 1;

	protected const int endPhase = 3;

	protected const int middlePhase = 2;

	protected virtual void HnadleStageUpdate(float deltaTime)
	{
		if (isPlaying)
		{
			m_EndPhaseStarted = false;
			if (!m_StartPhaseStarted && m_StageFlag != 2)
			{
				m_StageFlag = 1;
				m_StartPhaseStarted = true;
				m_PhaseTimeCurrent = 0f;
			}
		}
		else if (m_StageFlag != 0)
		{
			m_StartPhaseStarted = false;
			if (!m_EndPhaseStarted)
			{
				m_StageFlag = 3;
				m_EndPhaseStarted = true;
				m_PhaseTimeCurrent = 0f;
			}
		}
		if (m_EndPhaseStarted && m_StartPhaseStarted)
		{
			m_StartPhaseStarted = false;
			Debug.LogError("Incorrect State ! Force Stop StartPhase");
		}
		if (isPlaying)
		{
			if (m_StageFlag == 1)
			{
				if (startPhaseDuration <= 0f)
				{
					OnStartPhaseUpdate(0f);
					OnStartPhaseUpdate(1f);
					m_StageFlag = 2;
				}
				else
				{
					if (m_PhaseTimeCurrent > startPhaseDuration)
					{
						m_PhaseTimeCurrent = startPhaseDuration;
						OnStartPhaseUpdate(m_PhaseTimeCurrent / startPhaseDuration);
						m_StageFlag = 2;
						m_StartPhaseStarted = false;
						return;
					}
					OnStartPhaseUpdate(m_PhaseTimeCurrent / startPhaseDuration);
					m_PhaseTimeCurrent += deltaTime;
				}
			}
			if (m_StageFlag == 2)
			{
				OnWaitingEndPhase();
			}
		}
		else if (m_StageFlag == 3)
		{
			if (endPhaseDuration <= 0f)
			{
				OnEndPhaseUpdate(0f);
				OnEndPhaseUpdate(1f);
				m_StageFlag = 0;
				m_EndPhaseStarted = false;
			}
			else if (m_PhaseTimeCurrent > endPhaseDuration)
			{
				m_PhaseTimeCurrent = endPhaseDuration;
				OnEndPhaseUpdate(m_PhaseTimeCurrent / endPhaseDuration);
				m_StageFlag = 0;
				m_EndPhaseStarted = false;
			}
			else
			{
				OnEndPhaseUpdate(m_PhaseTimeCurrent / endPhaseDuration);
				m_PhaseTimeCurrent += deltaTime;
			}
		}
	}

	public abstract void Stop();

	protected abstract void OnStartPhaseUpdate(float progress01);

	protected abstract void OnWaitingEndPhase();

	protected abstract void OnEndPhaseUpdate(float progress01);
}
