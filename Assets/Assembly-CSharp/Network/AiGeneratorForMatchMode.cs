using NeoAi;
using UnityEngine;

namespace Network;

public class AiGeneratorForMatchMode : MonoBehaviour
{
	private const int kDesGamerInfoNum = 6;

	private float m_NextCountDownTimeToGenerateAi = 5f;

	private void Update()
	{
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count > 6)
		{
			DestroyAi();
		}
		else
		{
			if (!(SingletonMonoBehaviour<GameStateManager>.singleton != null) || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated || SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count <= SingletonMonoBehaviour<GamerInfoManager>.singleton.allAiGamerInfo.Count || !(m_NextCountDownTimeToGenerateAi > 0f))
			{
				return;
			}
			m_NextCountDownTimeToGenerateAi -= Time.deltaTime;
			if (m_NextCountDownTimeToGenerateAi <= 0f)
			{
				m_NextCountDownTimeToGenerateAi = Random.Range(1, 5);
				if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count < 6)
				{
					GenerateAi();
				}
			}
		}
	}

	private void DestroyAi()
	{
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allAiGamerInfo.Count <= 0)
		{
			return;
		}
		GamerInfo gamerInfo = null;
		if (HelperUtil.IsTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType))
		{
			int num = 0;
			int num2 = 0;
			GamerInfo gamerInfo2 = null;
			GamerInfo gamerInfo3 = null;
			for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo4 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
				if (gamerInfo4.teamIndex == 1)
				{
					num++;
					if (gamerInfo2 == null && gamerInfo4.accountId == "AiClientId")
					{
						gamerInfo2 = gamerInfo4;
					}
				}
				else if (gamerInfo4.teamIndex == 2)
				{
					num2++;
					if (gamerInfo3 == null && gamerInfo4.accountId == "AiClientId")
					{
						gamerInfo3 = gamerInfo4;
					}
				}
			}
			gamerInfo = ((num < num2) ? gamerInfo3 : gamerInfo2);
		}
		else
		{
			gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allAiGamerInfo[0];
		}
		Debug.LogFormat("[AiGeneratorForMatchMode] destroy ai gamer:{0}", gamerInfo);
		ServerManager.singleton.DestroyGamer(gamerInfo);
	}

	private void GenerateAi()
	{
		int nextValidLocalId = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetNextValidLocalId("AiClientId");
		GamerInfo gamerInfo = ServerManager.singleton.CreateNewGamerInfo("AiClientId", nextValidLocalId, 0);
		gamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedAi;
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AssignTeamToGamerInfo(gamerInfo);
		Debug.LogFormat("[AiGeneratorForMatchMode] GenerateAi gamerInfo:{0}", gamerInfo);
	}
}
