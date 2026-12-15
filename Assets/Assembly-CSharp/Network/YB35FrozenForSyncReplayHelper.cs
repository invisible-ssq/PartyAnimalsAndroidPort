using Replay;
using UnityEngine;

namespace Network;

public class YB35FrozenForSyncReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private YB35FrozenForSync m_YB35FrozenForSync;

	private int[] m_RadiusInts = new int[GlobalVariables.kReplayFixUpdateLength];

	private int[] m_CenterIndexs = new int[GlobalVariables.kReplayFixUpdateLength];

	private void Awake()
	{
		m_YB35FrozenForSync = GetComponent<YB35FrozenForSync>();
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
				m_YB35FrozenForSync.radiusInt = m_RadiusInts[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx];
				m_YB35FrozenForSync.centerIndex = m_CenterIndexs[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx];
			}
			else
			{
				m_RadiusInts[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = m_YB35FrozenForSync.radiusInt;
				m_CenterIndexs[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = m_YB35FrozenForSync.centerIndex;
			}
		}
	}
}
