using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GoalController : NetworkBehaviour
{
	[SyncField]
	public int RedScore;

	[SyncField]
	public int BlueScore;

	[SyncField]
	public int YellowScore;

	[SyncField]
	public int GreenScore;

	public TMP_Text RedScoreText;

	public TMP_Text BlueScoreText;

	public TMP_Text GreenScoreText;

	public TMP_Text YellowScoreText;

	public int[] RankScore;

	private List<Transform> m_ScoredTransform = new List<Transform>();

	private int m_Rank;

	private void Start()
	{
		m_Rank = 0;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other.name.ToLower().Contains("group") && !m_ScoredTransform.Contains(other.transform))
		{
			m_ScoredTransform.Add(other.transform);
			if (other.name.ToLower().Contains("red"))
			{
				RedScore += RankScore[m_Rank++];
			}
			if (other.name.ToLower().Contains("blue"))
			{
				BlueScore += RankScore[m_Rank++];
			}
			if (other.name.ToLower().Contains("yellow"))
			{
				YellowScore += RankScore[m_Rank++];
			}
			if (other.name.ToLower().Contains("green"))
			{
				GreenScore += RankScore[m_Rank++];
			}
		}
	}

	private void Update()
	{
		RedScoreText.text = RedScore.ToString();
		BlueScoreText.text = BlueScore.ToString();
		GreenScoreText.text = GreenScore.ToString();
		YellowScoreText.text = YellowScore.ToString();
	}
}
