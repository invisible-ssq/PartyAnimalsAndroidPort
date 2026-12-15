using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ui;

public class LocalGame : SbBehaviour
{
	private MainMenuButton3D m_CustomGameMenu3D;

	protected override void Awake()
	{
		base.Awake();
		m_CustomGameMenu3D = GetComponent<MainMenuButton3D>();
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (!m_CustomGameMenu3D.isInInterval)
		{
			m_CustomGameMenu3D.isInInterval = true;
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(m_CustomGameMenu3D.ButtonClickInterval());
			SetModeAndMapsRoot setModeAndMapsRoot = SingletonMonoBehaviour<RootCanvas>.singleton.ShowSetModeAndMapsRoot(SetModeAndMapsRoot.UiPurposeType.Create);
			setModeAndMapsRoot.ShowMode();
			setModeAndMapsRoot.SetConfigResultCallback(ConfigDone);
		}
	}

	private void ConfigDone(GameMapConfigData gameMapConfigData)
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = gameMapConfigData.gameModeType;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.reselectCharacterEveryGame = true;
		if (gameMapConfigData.gameModeType == GlobalVariables.GameModeType.RandomSolo || gameMapConfigData.gameModeType == GlobalVariables.GameModeType.RandomTeam)
		{
			int[] mapIndexList = HelperUtil.GenerateRandomMapList(gameMapConfigData.gameModeType);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(HelperUtil.MapIndexListToStr(mapIndexList));
		}
		else
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(HelperUtil.ShuffleMapIndexListStr(gameMapConfigData.mapIndexListStr));
		}
		GameObject gameObject = new GameObject("OfflineManager");
		gameObject.AddComponent<OfflineManager>();
		Object.DontDestroyOnLoad(gameObject);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.isInitMenuUiInRoomSceneDone = false;
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ResetUiByGameModeType();
		SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.MainMenuToLocalGame(delegate
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd = true;
			SceneManager.LoadSceneAsync("RoomScene");
		});
	}
}
