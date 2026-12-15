using System.Collections.Generic;
using Character;
using UnityEngine;

namespace Ui;

public class CharacterNameUi : MonoBehaviour, CharacterListManager.ICharacterCallbacks
{
	private Dictionary<MainController, CharacterNameUiItem> m_AllCharactersUiGo = new Dictionary<MainController, CharacterNameUiItem>();

	private Dictionary<Color, Color> m_BackgroundAndNameTextColorDic = new Dictionary<Color, Color>();

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
	}

	private void Update()
	{
		foreach (KeyValuePair<MainController, CharacterNameUiItem> item in m_AllCharactersUiGo)
		{
			if (item.Value != null)
			{
				item.Value.UpdateLogic();
			}
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
		}
	}

	public Color GetNameTextColor(Color backgroundColor)
	{
		if (m_BackgroundAndNameTextColorDic.ContainsKey(backgroundColor))
		{
			return m_BackgroundAndNameTextColorDic[backgroundColor];
		}
		return Color.white;
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("ui", "CharacterNameUiItem", "CharacterNameUiItem", base.transform, delegate(GameObject go)
		{
			CharacterNameUiItem component = go.GetComponent<CharacterNameUiItem>();
			component.characterNameUi = this;
			component.SetMainController(mainController);
			m_AllCharactersUiGo.Add(mainController, component);
		}));
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		CharacterNameUiItem value = null;
		if (m_AllCharactersUiGo.TryGetValue(mainController, out value))
		{
			Object.Destroy(value.gameObject);
			m_AllCharactersUiGo.Remove(mainController);
		}
	}
}
