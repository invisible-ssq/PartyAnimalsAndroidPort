using FMOD.Studio;
using Replay;
using UnityEngine;

namespace Network;

public class OpenHatchReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour, ReplayManager.IEnterReplayVideoCallbacks
{
	private class SoundManagerAction
	{
		public int type;

		public float percent;

		public EventInstance instance;
	}

	private bool m_IsEnteringReplay = false;

	private OpenHatch m_OpenHatch;

	private bool[] m_RedLightOn = new bool[GlobalVariables.kReplayFixUpdateLength];

	private SoundManagerAction[] m_SoundManagerAction = new SoundManagerAction[GlobalVariables.kReplayFixUpdateLength];

	private void Awake()
	{
		m_OpenHatch = GetComponent<OpenHatch>();
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.AddEnterReplayVideoCallbacks(this);
		}
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.RemoveEnterReplayVideoCallbacks(this);
		}
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			m_OpenHatch.redLightOn = m_RedLightOn[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx];
			if (m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx] != null && !m_IsEnteringReplay && SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				switch (m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx].type)
				{
				case 1:
					SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx].instance, m_OpenHatch.kOpenPercent, m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx].percent);
					break;
				case 2:
					SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx].instance, base.transform, null, m_OpenHatch.kOpenPercent, m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx].percent);
					break;
				case 3:
					SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx].instance, release: false);
					break;
				}
			}
			return;
		}
		m_RedLightOn[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = m_OpenHatch.redLightOn;
		switch (m_OpenHatch.soundManagerActionType)
		{
		case 1:
		case 2:
			m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = new SoundManagerAction
			{
				type = m_OpenHatch.soundManagerActionType,
				percent = m_OpenHatch.soundManagerActionOpenPercent,
				instance = m_OpenHatch.soundManagerActionInstance
			};
			break;
		case 3:
			m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = new SoundManagerAction
			{
				type = m_OpenHatch.soundManagerActionType,
				percent = 0f,
				instance = m_OpenHatch.soundManagerActionInstance
			};
			break;
		default:
			m_SoundManagerAction[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = null;
			break;
		}
		m_OpenHatch.soundManagerActionType = 0;
	}

	void ReplayManager.IEnterReplayVideoCallbacks.OnEnterReplayVideoStart()
	{
		m_IsEnteringReplay = true;
	}

	void ReplayManager.IEnterReplayVideoCallbacks.OnEnterReplayVideoEnd()
	{
		m_IsEnteringReplay = false;
	}
}
