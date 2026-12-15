using Replay;
using UnityEngine;

public class PoisonReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private PoisonSpawner m_PoisonSpawner;

	private Vector3[] m_CenterArray = new Vector3[GlobalVariables.kReplayFixUpdateLength];

	private float[] m_RadiusArray = new float[GlobalVariables.kReplayFixUpdateLength];

	private void Awake()
	{
		m_PoisonSpawner = GetComponent<PoisonSpawner>();
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				m_PoisonSpawner.center = m_CenterArray[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx];
				m_PoisonSpawner.syncRadius = m_RadiusArray[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx];
			}
			else
			{
				m_CenterArray[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = m_PoisonSpawner.center;
				m_RadiusArray[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = m_PoisonSpawner.syncRadius;
			}
		}
	}
}
