using UnityEngine;

public class TrainFollower : MonoBehaviour
{
	protected Transform m_Train1Transform;

	protected Transform m_Train2Transform;

	private Transform m_SelfTransform;

	private Vector3 m_Offset;

	private TrainGameSceneReference m_TrainGameSceneReference;

	protected virtual void Awake()
	{
		m_SelfTransform = GetComponent<Transform>();
	}

	protected virtual void Update()
	{
		m_TrainGameSceneReference = SingletonMonoBehaviour<GameControllerUtility>.singleton.baseGameSceneReference as TrainGameSceneReference;
		if (m_TrainGameSceneReference != null && (m_Train1Transform == null || m_Train2Transform == null))
		{
			m_Train1Transform = m_TrainGameSceneReference.train1Transform;
			m_Train2Transform = m_TrainGameSceneReference.train2Transform;
			if (m_Train1Transform != null && m_Train2Transform != null)
			{
				m_Offset = (m_Train1Transform.position + m_Train2Transform.position) * 0.5f - m_SelfTransform.position;
			}
		}
		if (m_Train1Transform != null && m_Train2Transform != null)
		{
			m_SelfTransform.position = (m_Train1Transform.position + m_Train2Transform.position) * 0.5f - m_Offset;
		}
	}
}
