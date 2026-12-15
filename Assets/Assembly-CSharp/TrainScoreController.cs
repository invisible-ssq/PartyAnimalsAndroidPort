using System.Collections.Generic;
using Character;
using UnityEngine;

public class TrainScoreController : SingletonMonoBehaviour<TrainScoreController>
{
	private Transform m_Train1Transform;

	private Transform m_Train2Transform;

	private TrainGameSceneReference m_TrainGameSceneReference;

	private Dictionary<MainController, float> m_CharacterScoreDic = new Dictionary<MainController, float>();

	protected override void Awake()
	{
		base.Awake();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Update()
	{
		if (m_Train1Transform == null)
		{
			if (m_TrainGameSceneReference == null)
			{
				m_TrainGameSceneReference = SingletonMonoBehaviour<GameControllerUtility>.singleton.baseGameSceneReference as TrainGameSceneReference;
			}
			if (m_TrainGameSceneReference != null)
			{
				m_Train1Transform = m_TrainGameSceneReference.train1Transform;
			}
		}
		if (m_Train2Transform == null)
		{
			if (m_TrainGameSceneReference == null)
			{
				m_TrainGameSceneReference = SingletonMonoBehaviour<GameControllerUtility>.singleton.baseGameSceneReference as TrainGameSceneReference;
			}
			if (m_TrainGameSceneReference != null)
			{
				m_Train2Transform = m_TrainGameSceneReference.train2Transform;
			}
		}
		if (!(m_Train1Transform == null) && !(m_Train2Transform == null))
		{
			if (m_Train1Transform.position.x < m_Train2Transform.position.x)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.SetTeamScore(1, 2);
				SingletonMonoBehaviour<TeamScoreManager>.singleton.SetTeamScore(2, 1);
			}
			else if (m_Train1Transform.position.x == m_Train2Transform.position.x)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.SetTeamScore(1, 1);
				SingletonMonoBehaviour<TeamScoreManager>.singleton.SetTeamScore(2, 1);
			}
			else
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.SetTeamScore(1, 1);
				SingletonMonoBehaviour<TeamScoreManager>.singleton.SetTeamScore(2, 2);
			}
		}
	}

	public void AddScorePoint(MainController mainController, float point)
	{
		if (!(mainController == null))
		{
			point = Mathf.Abs(point);
			if (!m_CharacterScoreDic.ContainsKey(mainController))
			{
				m_CharacterScoreDic.Add(mainController, 0f);
			}
			m_CharacterScoreDic[mainController] += point;
			mainController.score = Mathf.CeilToInt(m_CharacterScoreDic[mainController]);
		}
	}
}
