using Replay;
using UnityEngine;

public class OceanHeightForSyncReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private OceanHeightController m_OHC;

	private float[] m_heightInNextFrames = new float[GlobalVariables.kReplayFixUpdateLength];

	private void Awake()
	{
		m_OHC = GetComponent<OceanHeightController>();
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
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			m_OHC.heightInNextFrame = m_heightInNextFrames[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx];
		}
		else
		{
			m_heightInNextFrames[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = m_OHC.heightInNextFrame;
		}
	}
}
