using UnityEngine;

namespace Replay;

public class ShockWaveReplayHelper : MonoBehaviour
{
	private bool isStarted;

	private bool isLastFixedUpdateInReplaying;

	private ReplayManager manager;

	private ShockWave m_ShockWave;

	private void Start()
	{
		isStarted = true;
		manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_ShockWave = GetComponent<ShockWave>();
	}

	private void Update()
	{
		if (!isStarted)
		{
			return;
		}
		if (manager == null)
		{
			manager = SingletonMonoBehaviour<ReplayManager>.singleton;
			return;
		}
		if (isLastFixedUpdateInReplaying != manager.isReplaying)
		{
			if (manager.isReplaying)
			{
				m_ShockWave.isReplaying = true;
			}
			else
			{
				m_ShockWave.isReplaying = false;
			}
		}
		isLastFixedUpdateInReplaying = manager.isReplaying;
	}
}
