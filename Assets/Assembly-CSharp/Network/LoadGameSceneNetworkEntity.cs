using System.Collections.Generic;
using ConfigData;
using I2.Loc;
using Ui;
using UnityEngine;

namespace Network;

public class LoadGameSceneNetworkEntity : MonoBehaviour, GamerInfoManager.IIsSelfOwnerCallback, IEventHandler<ClientEventId>
{
	public float changeStateAnimationTime = 0.15f;

	private LoadGameScene m_LoadGameScene;

	private bool isLocalGame;

	private void Start()
	{
		m_LoadGameScene = base.gameObject.GetComponent<LoadGameScene>();
	}

	public void Init()
	{
		isLocalGame = false;
		if (BoltNetwork.isRunning)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType == StaticGameInfo.ApplicationType.Client && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
			{
				isLocalGame = true;
			}
		}
		else
		{
			isLocalGame = true;
		}
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner)
		{
			m_LoadGameScene.Disable(disabled: false);
			m_LoadGameScene.ChangeToStartState(changeStateAnimationTime);
		}
		else
		{
			m_LoadGameScene.Disable(disabled: true);
			m_LoadGameScene.ChangeToWaitingState(changeStateAnimationTime);
		}
	}

	public void AddCallbacks()
	{
		if (!isLocalGame)
		{
			m_LoadGameScene.ClearButtonClickedAction();
			m_LoadGameScene.AddButtonClickedAction(OnButtonClicked);
			if (m_LoadGameScene.customEventEmitter != null)
			{
				m_LoadGameScene.AddButtonClickedAction(m_LoadGameScene.customEventEmitter.PlayPress);
			}
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ReadyToStartGame, this);
			SingletonMonoBehaviour<GamerInfoManager>.singleton.AddIsSelfOwnerChangeCallback(this);
		}
	}

	public void RemoveCallbacks()
	{
		if (!isLocalGame)
		{
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ReadyToStartGame, this);
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
			{
				SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveIsSelfOwnerChangeCallback(this);
			}
		}
	}

	private void OnDestroy()
	{
		RemoveCallbacks();
	}

	private static void OnButtonClicked(bool isSelected)
	{
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton == null || SingletonMonoBehaviour<NetworkInfoManager>.singleton == null || SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo != null && gamerInfo.waitingCharacterType == WaitingCharacterType.Player)
			{
				hashSet.Add(gamerInfo.teamIndex);
			}
		}
		if (hashSet.Count < 2)
		{
			if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.gameModeType))
			{
				string _2_teams_are_required_to_start_a_game = ScriptLocalization.Tips._2_teams_are_required_to_start_a_game;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(_2_teams_are_required_to_start_a_game);
			}
			else
			{
				string _2_players_are_required_to_start_a_game = ScriptLocalization.Tips._2_players_are_required_to_start_a_game;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(_2_players_are_required_to_start_a_game);
			}
		}
		else
		{
			EventSender.SendClientToServerEvent(ServerEventId.LoadGameScene);
		}
	}

	void GamerInfoManager.IIsSelfOwnerCallback.OnIsSelfOwnerChanged(bool isSelfOwner)
	{
		if (isSelfOwner)
		{
			m_LoadGameScene.Disable(disabled: false);
			m_LoadGameScene.ChangeToStartState(changeStateAnimationTime);
		}
		else
		{
			m_LoadGameScene.Disable(disabled: true);
			m_LoadGameScene.ChangeToWaitingState(changeStateAnimationTime);
		}
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ClientEventId.ReadyToStartGame)
		{
			m_LoadGameScene.Disable(disabled: true);
			m_LoadGameScene.ChangeToStartingState(changeStateAnimationTime);
			int intParam = eventTemplate.GetIntParam(0);
			SelectableScene selectableSceneBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSelectableSceneBy(intParam);
			SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(selectableSceneBy.sceneName);
			SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
			{
				EventSender.SendClientToServerEvent(ServerEventId.ReadyToStartGame);
			});
		}
	}
}
