using System.Collections.Generic;
using Character;
using UnityEngine;

namespace Ui;

public class CharacterReadyToPlayUi : MonoBehaviour, CharacterListManager.ICharacterCallbacks
{
	private Dictionary<MainController, GameObject> m_AllCharacterReadyToPlayUiItemGo = new Dictionary<MainController, GameObject>();

	private bool m_IsMarkDestroy = false;

	private void Start()
	{
		if (BoltNetwork.isServer || SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
		{
			DestroySelf();
		}
		else
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		}
	}

	private void Update()
	{
		if (!m_IsMarkDestroy && !(SingletonMonoBehaviour<CharacterListManager>.singleton == null) && (SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame() || (SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard)))
		{
			DestroySelf();
		}
	}

	private void OnDestroy()
	{
		foreach (KeyValuePair<MainController, GameObject> item in m_AllCharacterReadyToPlayUiItemGo)
		{
			if (item.Value != null)
			{
				Object.Destroy(item.Value);
			}
		}
		m_AllCharacterReadyToPlayUiItemGo.Clear();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
		}
	}

	private void DestroySelf()
	{
		Debug.LogFormat("[CharacterReadyToPlayUi] DestroySelf");
		Object.Destroy(base.gameObject);
		foreach (KeyValuePair<MainController, GameObject> item in m_AllCharacterReadyToPlayUiItemGo)
		{
			if (item.Value != null)
			{
				Object.Destroy(item.Value);
			}
		}
		m_AllCharacterReadyToPlayUiItemGo.Clear();
		m_IsMarkDestroy = true;
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		if (!m_IsMarkDestroy)
		{
			Debug.LogFormat("[CharacterReadyToPlayUi] OnCharacterAdded mainController:{0}", mainController);
			StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("ui", "CharacterReadyToPlayUiItem", "CharacterReadyToPlayUiItem", base.transform, delegate(GameObject go)
			{
				CharacterReadyToPlayUiItem component = go.GetComponent<CharacterReadyToPlayUiItem>();
				component.SetMainController(mainController);
				m_AllCharacterReadyToPlayUiItemGo.Add(mainController, go);
			}));
		}
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		GameObject value = null;
		if (m_AllCharacterReadyToPlayUiItemGo.TryGetValue(mainController, out value))
		{
			Object.Destroy(value);
			m_AllCharacterReadyToPlayUiItemGo.Remove(mainController);
			Debug.LogFormat("[CharacterReadyToPlayUi] OnCharacterRemoved mainController:{0}", mainController);
		}
	}
}
