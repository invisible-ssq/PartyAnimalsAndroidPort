using System.Collections.Generic;
using Character;
using UnityEngine;

namespace Ui;

public class CharacterUiRoot : MonoBehaviour
{
	private ObserverDisplay m_ObserverDisplay;

	private CharacterStatusBar m_CharacterStatusBar;

	private List<CharacterInGameStatusUiRoot> m_CharacterInGameStatusUiRoot = new List<CharacterInGameStatusUiRoot>();

	public CamTargetManager camTargetManager;

	public GameObject characterScoreUIForSolo { get; private set; }

	public CharacterScoreUIForTeam characterScoreUIForTeam { get; private set; }

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing || !SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
		{
			return;
		}
		if (camTargetManager.targetId != -2)
		{
			ChangeToObserverUi();
			DestroyCharacterInGameStatusUiRoot();
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
			{
				DestroyCharacterScoreUi();
			}
		}
		else
		{
			DestroyObserverUi();
			CreateCharacterInGameStatusUiRoot();
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
			{
				CreateCharacterScoreUi();
			}
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team && SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene != "102_SteamTrainRush")
		{
			CreateCharacterScoreUiForTeam();
		}
	}

	private void CreateCharacterInGameStatusUiRoot()
	{
		if (m_CharacterInGameStatusUiRoot.Count != 0 || SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count == 0)
		{
			return;
		}
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[i];
			CreateUiItemTask createUiItemTask = new CreateUiItemTask
			{
				assetBundleName = "ui",
				assetName = "CharacterInGameStatusUiRoot",
				parentTransform = base.transform
			};
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			CharacterInGameStatusUiRoot component = gameObject.GetComponent<CharacterInGameStatusUiRoot>();
			component.selfCharacter = mainController;
			component.camTargetManager = camTargetManager;
			string skinName = mainController.GetSkinName();
			if (AutoCreateSingleton<SkinLoadManager>.singleton.allSkinParameterDataDic.ContainsKey(skinName))
			{
				component.skinParameterData = AutoCreateSingleton<SkinLoadManager>.singleton.allSkinParameterDataDic[skinName];
			}
			m_CharacterInGameStatusUiRoot.Add(component);
			RectTransform component2 = gameObject.GetComponent<RectTransform>();
			InitCharacterInGameStatusUiRootPos(component2, i);
		}
	}

	private void DestroyCharacterInGameStatusUiRoot()
	{
		for (int i = 0; i < m_CharacterInGameStatusUiRoot.Count; i++)
		{
			CharacterInGameStatusUiRoot characterInGameStatusUiRoot = m_CharacterInGameStatusUiRoot[i];
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(characterInGameStatusUiRoot.gameObject);
		}
		m_CharacterInGameStatusUiRoot.Clear();
	}

	private static void InitCharacterInGameStatusUiRootPos(RectTransform rectTransform, int index)
	{
		Vector2 anchoredPosition = rectTransform.anchoredPosition;
		switch (index)
		{
		case 0:
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(0f, 1f);
			rectTransform.anchoredPosition = anchoredPosition;
			break;
		case 1:
			rectTransform.anchorMin = new Vector2(1f, 1f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.anchoredPosition = new Vector2(-1f * anchoredPosition.x, anchoredPosition.y);
			break;
		case 2:
			rectTransform.anchorMin = new Vector2(0f, 0f);
			rectTransform.anchorMax = new Vector2(0f, 0f);
			rectTransform.anchoredPosition = new Vector2(anchoredPosition.x, -1f * anchoredPosition.y);
			break;
		case 3:
			rectTransform.anchorMin = new Vector2(1f, 0f);
			rectTransform.anchorMax = new Vector2(1f, 0f);
			rectTransform.anchoredPosition = new Vector2(-1f * anchoredPosition.x, -1f * anchoredPosition.y);
			break;
		}
	}

	private void CreateCharacterScoreUi()
	{
		if (characterScoreUIForSolo == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask
			{
				assetBundleName = "ui",
				assetName = ((SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.RoundBaseSolo) ? "CharacterScoreUIForSolo_LastStand" : "CharacterScoreUIForSolo"),
				parentTransform = base.transform
			};
			characterScoreUIForSolo = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		}
	}

	private void CreateCharacterScoreUiForTeam()
	{
		if (characterScoreUIForTeam == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask
			{
				assetBundleName = "ui",
				assetName = "CharacterScoreUIForTeam",
				parentTransform = base.transform
			};
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			characterScoreUIForTeam = gameObject.GetComponent<CharacterScoreUIForTeam>();
		}
	}

	private void DestroyCharacterScoreUi()
	{
		if (characterScoreUIForSolo != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(characterScoreUIForSolo);
		}
		if (characterScoreUIForTeam != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(characterScoreUIForTeam.gameObject);
		}
	}

	private void ChangeToObserverUi()
	{
		if (m_ObserverDisplay == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask
			{
				assetBundleName = "ui",
				assetName = "ObserverDisplay",
				parentTransform = base.transform
			};
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_ObserverDisplay = gameObject.GetComponent<ObserverDisplay>();
			m_ObserverDisplay.camTargetManager = camTargetManager;
		}
	}

	private void DestroyObserverUi()
	{
		if (m_ObserverDisplay != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_ObserverDisplay.gameObject);
			m_ObserverDisplay = null;
		}
	}
}
