using Replay;
using UnityEngine;

namespace Network;

public class JellyDropReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour, ReplayManager.IIsReplayingChangedCallback
{
	private ShoppingBag m_ShoppingBag;

	private float[] m_MatPhase = new float[GlobalVariables.kReplayFixUpdateLength];

	private void Awake()
	{
		m_ShoppingBag = GetComponent<ShoppingBag>();
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.AddIsReplayingChangedCallback(this);
		}
		m_ShoppingBag.InitMatPhase();
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.RemoveIsReplayingChangedCallback(this);
		}
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		if (!(SingletonMonoBehaviour<ReplayManager>.singleton == null))
		{
			if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				m_ShoppingBag.SetMatPhaseForAllRenderer(m_MatPhase[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx]);
			}
			else
			{
				m_MatPhase[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = m_ShoppingBag.matPhase;
			}
		}
	}

	void ReplayManager.IIsReplayingChangedCallback.OnIsReplayingChanged(bool isReplaying)
	{
		if (!isReplaying)
		{
			m_ShoppingBag.SetMatPhaseForAllRenderer(m_MatPhase[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx]);
		}
	}
}
