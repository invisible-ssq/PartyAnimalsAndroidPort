using System.Collections;
using FMODUnity;
using UnityEngine;

public class StudioBankLoadHandler : MonoBehaviour
{
	private StudioBankLoader m_StudioBankLoader;

	private void Awake()
	{
		m_StudioBankLoader = GetComponent<StudioBankLoader>();
		if (m_StudioBankLoader == null)
		{
			Debug.LogErrorFormat("[StudioBankLoaderHandler] StudioBankLoader is required !");
		}
		else
		{
			StartCoroutine(GetInfoDelay());
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.loadedGameSceneName = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene;
			Debug.LogFormat("[StudioBankLoadHandler] loadedGameSceneName: {0}", SingletonMonoBehaviour<SoundManager>.singleton.loadedGameSceneName);
		}
	}

	private IEnumerator GetInfoDelay()
	{
		while (SingletonMonoBehaviour<StaticGameInfo>.singleton == null || SingletonMonoBehaviour<SoundManager>.singleton == null)
		{
			yield return null;
		}
		SingletonMonoBehaviour<SoundManager>.singleton.loadedGameSceneBankNames.Clear();
		for (int i = 0; i < m_StudioBankLoader.Banks.Count; i++)
		{
			string bankName = m_StudioBankLoader.Banks[i];
			SingletonMonoBehaviour<SoundManager>.singleton.loadedGameSceneBankNames.Add(bankName);
			Debug.LogFormat("[StudioBankLoadHandler] currentGameSceneBankNames bankName: {0}", bankName);
		}
	}
}
