using System.Collections;
using System.Collections.Generic;
using Character;
using Recreate.Scripts.Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterSelectRoot : MonoBehaviour, MainController.ISkinChangedCallbacks, GameStateManager.IGamePhaseChangeCallBacks, MainController.IReadyToPlayChangedCallbacks
{
	public bool isMultiLocalPlayer;

	private List<MainController> m_MainControllerList = new List<MainController>();

	public List<CharacterSelectItem> characterSelectItemList = new List<CharacterSelectItem>();

	private bool m_LoadCharacterSelectItemUiDone = false;

	private Coroutine m_DisableAllItemCoroutine = null;

	private IDictionary<MainController, Coroutine> m_UpdateStateCoroutine = new Dictionary<MainController, Coroutine>();

	private readonly IList<Image> m_CharacterPortraitImageList = new List<Image>();

	public CharacterSelectItem currentSelectedItem { get; set; }

	public int MainControllerCount => (m_MainControllerList != null) ? m_MainControllerList.Count : 0;

	private void Start()
	{
		StartCoroutine(LoadCharacterSelectItemUi());
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void OnDestroy()
	{
		for (int i = 0; i < m_MainControllerList.Count; i++)
		{
			MainController mainController = m_MainControllerList[i];
			if (mainController != null)
			{
				mainController.RemoveSkinChangedCallback(this);
				mainController.RemoveReadyToPlayChangedCallback(this);
			}
		}
		m_MainControllerList.Clear();
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		if (m_DisableAllItemCoroutine != null)
		{
			StopCoroutine(m_DisableAllItemCoroutine);
		}
		foreach (KeyValuePair<MainController, Coroutine> item in m_UpdateStateCoroutine)
		{
			if (item.Value != null)
			{
				StopCoroutine(item.Value);
			}
		}
		foreach (Image characterPortraitImage in m_CharacterPortraitImageList)
		{
			AutoCreateSingleton<IconTextureTool>.singleton.ReleaseTexture(characterPortraitImage);
		}
		m_CharacterPortraitImageList.Clear();
	}

	private IEnumerator LoadCharacterSelectItemUi()
	{
		int index = 0;
		while (index < AutoCreateSingleton<SkinLoadManager>.singleton.allSkinData.Count)
		{
			SkinData skinData = AutoCreateSingleton<SkinLoadManager>.singleton.allSkinData[index];
			GameObject go = null;
			yield return SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("ui", "CharacterSelectItem", "CharacterSelectItem", base.transform, delegate(GameObject gameObj)
			{
				go = gameObj;
			});
			CharacterSelectItem characterSelectItem = go.GetComponent<CharacterSelectItem>();
			characterSelectItem.characterSelectRoot = this;
			if (skinData.getWay != 0 && !AutoCreateSingleton<ItemManager>.singleton.OwnItem(skinData.shortCode))
			{
				characterSelectItem.owned = false;
				characterSelectItem.Disable(disabled: true);
				characterSelectItem.ShowLockIcon(isShow: true);
			}
			else
			{
				characterSelectItem.owned = true;
				characterSelectItem.Disable(disabled: false);
				characterSelectItem.ShowLockIcon(isShow: false);
			}
			characterSelectItem.iconImage.sprite = null;
			m_CharacterPortraitImageList.Add(characterSelectItem.iconImage);
			yield return AutoCreateSingleton<IconTextureTool>.singleton.ChangeTextureAsync(characterSelectItem.iconImage, "portrait", skinData.name);
			characterSelectItemList.Add(characterSelectItem);
			int num = index + 1;
			index = num;
		}
		m_LoadCharacterSelectItemUiDone = true;
		for (int i = 0; i < m_MainControllerList.Count; i++)
		{
			UpdateState(m_MainControllerList[i]);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.CountingDown5 && SingletonMonoBehaviour<CharacterListManager>.singleton.IsAllControlledCharactersReadyToPlay())
		{
			DisableAllItem(disabled: true);
		}
	}

	void MainController.IReadyToPlayChangedCallbacks.OnReadyToPlayChanged(MainController mainController, bool readyToPlay)
	{
		UpdateState(mainController);
	}

	void MainController.ISkinChangedCallbacks.OnSkinChanged(MainController mainController, SkinColorData oriSkinColorData, SkinColorData newSkinColorData)
	{
		UpdateState(mainController);
	}

	private void DisableAllItem(bool disabled)
	{
		if (m_DisableAllItemCoroutine != null)
		{
			StopCoroutine(m_DisableAllItemCoroutine);
		}
		if (!m_LoadCharacterSelectItemUiDone)
		{
			m_DisableAllItemCoroutine = StartCoroutine(DisableAllItemDelay(disabled));
		}
		else
		{
			DisableAllItemImpl(disabled);
		}
	}

	private IEnumerator DisableAllItemDelay(bool disabled)
	{
		if (!m_LoadCharacterSelectItemUiDone)
		{
			yield return new WaitUntil(() => m_LoadCharacterSelectItemUiDone);
		}
		DisableAllItemImpl(disabled);
	}

	private void DisableAllItemImpl(bool disabled)
	{
		foreach (CharacterSelectItem characterSelectItem in characterSelectItemList)
		{
			if (characterSelectItem.owned)
			{
				characterSelectItem.raycastTargetImage.raycastTarget = !disabled;
			}
			else
			{
				characterSelectItem.Disable(disabled: true);
			}
		}
	}

	public void SelectItemByIndex(int localIndex, int index)
	{
		for (int i = 0; i < characterSelectItemList.Count; i++)
		{
			CharacterSelectItem characterSelectItem = characterSelectItemList[i];
			if (index == i)
			{
				characterSelectItem.UpdateState(localIndex, selected: true);
			}
			else
			{
				characterSelectItem.UpdateState(localIndex, selected: false);
			}
		}
	}

	private void HighlightPlayerIndicator(int localIndex, bool isReady, int index)
	{
		if (characterSelectItemList.Count != 0)
		{
			if (index < 0 || index >= characterSelectItemList.Count)
			{
				Debug.LogErrorFormat("[CharacterSelectRoot] HighlightPlayerIndicator index: {0} is invalid, characterSelectItemList.Count: {1}", index, characterSelectItemList.Count);
			}
			else
			{
				CharacterSelectItem characterSelectItem = characterSelectItemList[index];
				characterSelectItem.UpdatePlayerIndicator(localIndex, isReady);
			}
		}
	}

	private void UpdateState(MainController mainController)
	{
		if (!(mainController == null))
		{
			if (m_UpdateStateCoroutine.ContainsKey(mainController) && m_UpdateStateCoroutine[mainController] != null)
			{
				StopCoroutine(m_UpdateStateCoroutine[mainController]);
			}
			if (!m_LoadCharacterSelectItemUiDone)
			{
				m_UpdateStateCoroutine[mainController] = StartCoroutine(UpdateStateDelay(mainController));
			}
			else
			{
				UpdateStateImpl(mainController);
			}
		}
	}

	private IEnumerator UpdateStateDelay(MainController mainController)
	{
		if (!m_LoadCharacterSelectItemUiDone)
		{
			yield return new WaitUntil(() => m_LoadCharacterSelectItemUiDone);
		}
		UpdateStateImpl(mainController);
	}

	private void UpdateStateImpl(MainController mainController)
	{
		if (AutoCreateSingleton<SkinLoadManager>.singleton.TryGetSkinIndex(mainController.GetSkinName(), out var index))
		{
			SelectItemByIndex(mainController.localIndex, index);
		}
		HighlightPlayerIndicator(mainController.localIndex, mainController.readyToPlay, index);
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isAllControlledCharactersReadyToPlay)
		{
			DisableAllItem(disabled: true);
		}
		else
		{
			DisableAllItem(disabled: false);
		}
	}

	public void AddMainController(MainController mainController)
	{
		m_MainControllerList.Add(mainController);
		if (mainController != null)
		{
			mainController.RemoveSkinChangedCallback(this);
			mainController.RemoveReadyToPlayChangedCallback(this);
		}
		UpdateState(mainController);
		if (mainController != null)
		{
			mainController.AddSkinChangedCallback(this);
			mainController.AddReadyToPlayChangedCallback(this);
		}
	}

	public bool ContainMainController(MainController mainController)
	{
		if (mainController != null && m_MainControllerList != null)
		{
			return m_MainControllerList.Contains(mainController);
		}
		return false;
	}
}
