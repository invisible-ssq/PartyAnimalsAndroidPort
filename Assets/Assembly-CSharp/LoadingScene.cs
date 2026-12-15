using System.Collections;
using System.Collections.Generic;
using Network;
using Ui;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScene : SingletonMonoBehaviour<LoadingScene>
{
	public delegate bool IsCompleted();

	public interface IShowLoadingSceneCallbacks
	{
		void OnShowLoadingScene();

		void OnSlideOutEnd();
	}

	public interface IIsLoadingChangedCallback
	{
		void OnIsLoadingChanged(LoadingScene loadingScene);
	}

	public delegate void AnimationCompleteDelegate();

	private HashSet<IShowLoadingSceneCallbacks> m_ShowLoadingSceneCallbackses = new HashSet<IShowLoadingSceneCallbacks>();

	private HashSet<IIsLoadingChangedCallback> m_IsLoadingChangedCallbacks = new HashSet<IIsLoadingChangedCallback>();

	public LoadingSceneConfig LoadingSceneConfig;

	private bool m_IsLoading = false;

	private string m_NextSceneName;

	private LoadingSceneUiRoot m_LoadingSceneUiRoot;

	private IEnumerator m_DestroyUiAsync;

	private AnimationCompleteDelegate m_AnimationCompleteDelegate;

	private AnimationCompleteDelegate m_AnimationBeginDestroyDelegate;

	private AnimationCompleteDelegate m_AnimationEndDestroyDelegate;

	private bool m_IsAnimationComplete = true;

	private float m_TimeSinceLoading;

	private const float kLoadingMaxTimeLimit = 120f;

	public bool isLoading
	{
		get
		{
			return m_IsLoading;
		}
		private set
		{
			if (m_IsLoading == value)
			{
				return;
			}
			m_IsLoading = value;
			Debug.Log($"[LoadingScene] isLoading:{m_IsLoading}");
			m_TimeSinceLoading = 0f;
			foreach (IIsLoadingChangedCallback isLoadingChangedCallback in m_IsLoadingChangedCallbacks)
			{
				isLoadingChangedCallback.OnIsLoadingChanged(this);
			}
		}
	}

	public string nextSceneName
	{
		get
		{
			return m_NextSceneName;
		}
		set
		{
			if (m_NextSceneName != value)
			{
				m_NextSceneName = value;
				Debug.LogFormat("[LoadingScene] new nextSceneName:{0}", m_NextSceneName);
			}
		}
	}

	public bool isAnimationComplete
	{
		get
		{
			return m_IsAnimationComplete;
		}
		set
		{
			if (m_IsAnimationComplete != value)
			{
				m_IsAnimationComplete = value;
			}
		}
	}

	public void AddShowLoadingSceneCallback(IShowLoadingSceneCallbacks callbacks)
	{
		m_ShowLoadingSceneCallbackses.Add(callbacks);
	}

	public void RemoveShowLoadingSceneCallback(IShowLoadingSceneCallbacks callbacks)
	{
		m_ShowLoadingSceneCallbackses.Remove(callbacks);
	}

	public void AddIsLoadingChangedCallback(IIsLoadingChangedCallback callback)
	{
		m_IsLoadingChangedCallbacks.Add(callback);
	}

	public void RemoveIsLoadingChangedCallback(IIsLoadingChangedCallback callback)
	{
		m_IsLoadingChangedCallbacks.Remove(callback);
	}

	public void UpdateLogic()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && isLoading)
		{
			m_TimeSinceLoading += Time.unscaledDeltaTime;
			if (m_TimeSinceLoading >= 120f)
			{
				DisconnectToken disconnectToken = new DisconnectToken
				{
					statusCode = StatusCode.DisconnectForLoadingTooLong_Client
				};
				ClientManager.DisconnectConnection(disconnectToken);
				m_TimeSinceLoading -= 2f;
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_ShowLoadingSceneCallbackses.Clear();
	}

	public void SetAnimationCompleteCallback(AnimationCompleteDelegate animationCompleteDelegate)
	{
		m_AnimationCompleteDelegate = animationCompleteDelegate;
	}

	public void SetAnimationBeginDestroyCallback(AnimationCompleteDelegate animationBeginDestroyDelegate)
	{
		m_AnimationBeginDestroyDelegate = animationBeginDestroyDelegate;
	}

	public void SetAnimationEndDestroyCallback(AnimationCompleteDelegate animationEndDestroyDelegate)
	{
		m_AnimationEndDestroyDelegate = animationEndDestroyDelegate;
	}

	public void AnimationComplete()
	{
		isAnimationComplete = true;
		if (m_AnimationCompleteDelegate != null)
		{
			Debug.LogFormat("[LoadingScene] AnimationComplete");
			m_AnimationCompleteDelegate();
			m_AnimationCompleteDelegate = null;
		}
	}

	public void AnimationBeginDestroy()
	{
		Debug.LogFormat("[LoadingScene] AnimationBeginDestroy");
		if (m_AnimationBeginDestroyDelegate != null)
		{
			m_AnimationBeginDestroyDelegate();
			m_AnimationBeginDestroyDelegate = null;
		}
	}

	public void AnimationEndDestroy()
	{
		Debug.LogFormat("[LoadingScene] AnimationEndDestroy");
		isLoading = false;
		foreach (IShowLoadingSceneCallbacks showLoadingSceneCallbackse in m_ShowLoadingSceneCallbackses)
		{
			showLoadingSceneCallbackse.OnSlideOutEnd();
		}
		if (m_AnimationEndDestroyDelegate != null)
		{
			m_AnimationEndDestroyDelegate();
			m_AnimationEndDestroyDelegate = null;
		}
	}

	public bool ShowLoadingSceneUi(string sceneName)
	{
		Debug.LogFormat("[LoadingScene] ShowLoadingSceneUi:{0}", sceneName);
		isLoading = true;
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.showLoadingSceneAfterEnding = false;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator != null)
		{
			SingletonMonoBehaviour<CoroutineManager>.singleton.StopCoroutine(SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator = null;
		}
		if (m_LoadingSceneUiRoot != null)
		{
			return false;
		}
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "LoadingSceneCanvas", "LoadingUICanvas");
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "LoadingScene",
			assetName = "LoadingScene",
			parentTransform = gameObject.transform
		};
		GameObject gameObject2 = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		if (gameObject2 != null)
		{
			m_LoadingSceneUiRoot = gameObject2.GetComponent<LoadingSceneUiRoot>();
			m_LoadingSceneUiRoot.mapName = sceneName;
			m_LoadingSceneUiRoot.canvasSize = gameObject.GetComponent<RectTransform>().sizeDelta;
		}
		Object.DontDestroyOnLoad(gameObject);
		SceneManager.activeSceneChanged += OnActiveSceneChanged;
		foreach (IShowLoadingSceneCallbacks showLoadingSceneCallbackse in m_ShowLoadingSceneCallbackses)
		{
			showLoadingSceneCallbackse.OnShowLoadingScene();
		}
		return true;
	}

	public void DestroyLoadingSceneUi()
	{
		Debug.LogFormat("[LoadingScene] DestroyLoadingSceneUi");
		SingletonMonoBehaviour<FullScreenTransition>.singleton.eligibleToCheck = true;
		if (m_LoadingSceneUiRoot != null)
		{
			m_LoadingSceneUiRoot.SlideOutAndDestroy();
			SceneManager.activeSceneChanged -= OnActiveSceneChanged;
		}
	}

	private IEnumerator DestroyLoadingSceneUiAsync(string sceneName)
	{
		Debug.LogFormat("[LoadingScene] DestroyLoadingSceneUiAsync sceneName:{0}", sceneName);
		while (string.IsNullOrEmpty(nextSceneName) || nextSceneName != sceneName)
		{
			yield return null;
		}
		if (HelperUtil.IsGameScene(sceneName))
		{
			while (SingletonMonoBehaviour<BaseGameController>.singleton == null)
			{
				yield return null;
			}
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			while (!SingletonMonoBehaviour<BaseGameController>.singleton.isAdditiveSceneLoaded)
			{
				yield return null;
			}
			Debug.Log("[LoadingScene] DestroyLoadingSceneUiAsync isAdditiveSceneLoaded");
		}
		if (SingletonMonoBehaviour<TutorialLevelManager>.singleton != null)
		{
			while (!SingletonMonoBehaviour<TutorialLevelManager>.singleton.isAdditiveSceneLoadedDone)
			{
				yield return null;
			}
			Debug.Log("[LoadingScene] DestroyLoadingSceneUiAsync isAdditiveSceneLoaded");
		}
		if (m_LoadingSceneUiRoot != null)
		{
			yield return new WaitUntil(() => m_LoadingSceneUiRoot.isEventDone);
		}
		Debug.Log("[LoadingScene] DestroyLoadingSceneUiAsync LoadingSceneUiRoot.isEventDone");
		yield return new WaitUntil(() => isAnimationComplete);
		Debug.Log("[LoadingScene] DestroyLoadingSceneUiAsync isAnimationComplete");
		if (HelperUtil.IsGameScene(sceneName) && SingletonMonoBehaviour<FullScreenTransition>.singleton.isSkipLobbyTransition)
		{
			while (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.Ongoing)
			{
				yield return null;
			}
		}
		Debug.Log("[LoadingScene] DestroyLoadingSceneUiAsync DestroyLoadingSceneUi Start");
		if (sceneName == "000_Tutorial")
		{
			yield return new WaitForSecondsRealtime(2f);
		}
		else if (HelperUtil.IsGameScene(sceneName) && SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.whetherLoadLobby == BaseGameController.WhetherLoadLobby.Yes)
		{
			yield return new WaitForSecondsRealtime(2f);
		}
		DestroyLoadingSceneUi();
	}

	private void OnActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		Debug.LogFormat("[LoadingScene] OnActiveSceneChanged oriScene:{0}, newScene:{1}", oriScene.name, newScene.name);
		if (m_DestroyUiAsync != null)
		{
			StopCoroutine(m_DestroyUiAsync);
		}
		m_DestroyUiAsync = DestroyLoadingSceneUiAsync(newScene.name);
		StartCoroutine(m_DestroyUiAsync);
	}
}
