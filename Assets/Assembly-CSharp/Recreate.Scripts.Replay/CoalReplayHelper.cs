using Replay;
using UnityEngine;

namespace Recreate.Scripts.Replay;

public class CoalReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private ReplayManager m_Manager;

	private Coal m_Coal;

	private float[] m_CoalColorRatio;

	private bool[] m_IsInBooster;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	protected void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void Start()
	{
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		if (m_Manager == null || !m_Manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
			return;
		}
		m_Coal = GetComponent<Coal>();
		m_CoalColorRatio = new float[GlobalVariables.kReplayFixUpdateLength];
		m_IsInBooster = new bool[GlobalVariables.kReplayFixUpdateLength];
	}

	private void GreenFixedUpdate()
	{
		if (!m_Manager.isReplaying)
		{
			m_CoalColorRatio[m_Manager.recordIdx] = m_Coal.currentColorRatio;
			m_IsInBooster[m_Manager.recordIdx] = m_Coal.isInBooster;
		}
		else
		{
			m_Coal.currentColorRatio = m_CoalColorRatio[m_Manager.replayCurIdx];
			m_Coal.isInBooster = m_IsInBooster[m_Manager.replayCurIdx];
		}
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		GreenFixedUpdate();
	}
}
