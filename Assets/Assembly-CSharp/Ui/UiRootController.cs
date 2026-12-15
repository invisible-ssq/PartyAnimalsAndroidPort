using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ui;

public class UiRootController : AutoCreateSingleton<UiRootController>
{
	public delegate void DestroyUiDelegate(GameObject go);

	public delegate void CreateUiDelegate(GameObject go);

	private class DestroyUiData
	{
		public readonly GameObject go;

		public float animTime;

		public readonly float maxTweenTime;

		public DestroyUiData(GameObject go, float animTime, float maxTweenTime)
		{
			this.go = go;
			this.animTime = animTime;
			this.maxTweenTime = maxTweenTime;
		}
	}

	private FriendUiRoot m_FriendUiRoot;

	private const float kMaxTweenTimeDelay = 1f;

	private readonly List<DestroyUiData> m_DestroyUiDataList = new List<DestroyUiData>();

	private HashSet<GameObject> m_IsBeingDestroyedGoSet = new HashSet<GameObject>();

	public void UpdateLogic()
	{
		for (int i = 0; i < m_DestroyUiDataList.Count; i++)
		{
			DestroyUiData destroyUiData = m_DestroyUiDataList[i];
			if (destroyUiData == null)
			{
				continue;
			}
			if (destroyUiData.go == null)
			{
				m_DestroyUiDataList.RemoveAt(i);
				i--;
				continue;
			}
			destroyUiData.animTime += Time.unscaledDeltaTime;
			if (destroyUiData.animTime > destroyUiData.maxTweenTime)
			{
				Debug.LogErrorFormat("[UiRootController] Destroy ui item exception. Game object name: {0}, maxTweenTime: {1}", destroyUiData.go.name, destroyUiData.maxTweenTime);
				Object.Destroy(destroyUiData.go);
			}
		}
		if (m_IsBeingDestroyedGoSet.Count > 0)
		{
			m_IsBeingDestroyedGoSet.RemoveWhere((GameObject x) => x == null);
		}
	}

	public GameObject ShowUiItem(CreateUiItemTask createUiItemTask)
	{
		if (string.IsNullOrEmpty(createUiItemTask.assetBundleName) || string.IsNullOrEmpty(createUiItemTask.assetName))
		{
			return null;
		}
		Transform transform = createUiItemTask.parentTransform;
		if (transform == null)
		{
			if (SingletonMonoBehaviour<RootCanvas>.singleton == null)
			{
				Debug.LogErrorFormat("[UiRootController] ShowUiItem ui parent is null.");
				return null;
			}
			transform = (createUiItemTask.dontDestroyOnLoad ? ((createUiItemTask.uiType != 0) ? SingletonMonoBehaviour<RootCanvas>.singleton.canvas3D : SingletonMonoBehaviour<RootCanvas>.singleton.canvas2D) : ((createUiItemTask.uiType != 0) ? SingletonMonoBehaviour<RootCanvas>.singleton.destroyOnLoad3D : SingletonMonoBehaviour<RootCanvas>.singleton.destroyOnLoad2D));
		}
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject(createUiItemTask.assetBundleName, createUiItemTask.assetName, createUiItemTask.assetName, transform);
		FinishShowUiItemTask(gameObject, createUiItemTask);
		return gameObject;
	}

	private void FinishShowUiItemTask(GameObject go, CreateUiItemTask createUiItemTask)
	{
		if (createUiItemTask.createUiDelegateAfterCreate != null)
		{
			createUiItemTask.createUiDelegateAfterCreate(go);
		}
		ShowUiItem(go, createUiItemTask);
	}

	public void ShowUiItem(GameObject go, CreateUiItemTask createUiItemTask, bool slideAnimOnly = false)
	{
		UiBaseAnimation[] array = go.GetComponents<UiBaseAnimation>();
		if (slideAnimOnly)
		{
			array = array.Where((UiBaseAnimation x) => x.uiAnimationType == UiBaseAnimation.UiAnimationType.Slide).ToArray();
		}
		foreach (UiBaseAnimation uiBaseAnimation in array)
		{
			uiBaseAnimation.StopAnimation();
		}
		UiShowBaseAnimation[] array2 = go.GetComponents<UiShowBaseAnimation>();
		if (slideAnimOnly)
		{
			array2 = array2.Where((UiShowBaseAnimation x) => x.uiAnimationType == UiBaseAnimation.UiAnimationType.Slide).ToArray();
		}
		if (array2 == null || array2.Length == 0)
		{
			return;
		}
		float num = 0f;
		UiShowBaseAnimation uiShowBaseAnimation = null;
		foreach (UiShowBaseAnimation uiShowBaseAnimation2 in array2)
		{
			float animationTime = uiShowBaseAnimation2.GetAnimationTime();
			if (animationTime > num)
			{
				num = animationTime;
				uiShowBaseAnimation = uiShowBaseAnimation2;
			}
		}
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.IgnoreHoverSound(num);
		}
		foreach (UiShowBaseAnimation uiShowBaseAnimation3 in array2)
		{
			if (uiShowBaseAnimation3 == uiShowBaseAnimation && createUiItemTask != null)
			{
				uiShowBaseAnimation3.StartShowAnimation(createUiItemTask.createUiDelegateAfterUiAnimation);
			}
			else
			{
				uiShowBaseAnimation3.StartShowAnimation(null);
			}
		}
	}

	private void DestroyGameObject(GameObject go)
	{
		Object.Destroy(go);
	}

	public void DestroyUiItem(HideUiItemTask hideUiItemTask)
	{
		if (hideUiItemTask.go == null)
		{
			if (hideUiItemTask.completeAction != null)
			{
				hideUiItemTask.completeAction();
			}
		}
		else if (!m_IsBeingDestroyedGoSet.Contains(hideUiItemTask.go))
		{
			m_IsBeingDestroyedGoSet.Add(hideUiItemTask.go);
			HideUiItem(hideUiItemTask);
		}
	}

	public void HideUiItem(HideUiItemTask hideUiItemTask)
	{
		UiBaseAnimation[] components = hideUiItemTask.go.GetComponents<UiBaseAnimation>();
		foreach (UiBaseAnimation uiBaseAnimation in components)
		{
			if ((uiBaseAnimation.uiAnimationType & hideUiItemTask.animationType) != 0)
			{
				uiBaseAnimation.StopAnimation();
			}
		}
		UiHideBaseAnimation[] components2 = hideUiItemTask.go.GetComponents<UiHideBaseAnimation>();
		if (components2 != null && components2.Length != 0)
		{
			float num = 0f;
			UiHideBaseAnimation uiHideBaseAnimation = null;
			foreach (UiHideBaseAnimation uiHideBaseAnimation2 in components2)
			{
				if ((uiHideBaseAnimation2.uiAnimationType & hideUiItemTask.animationType) != 0)
				{
					float animationTime = uiHideBaseAnimation2.GetAnimationTime();
					if (animationTime > num)
					{
						num = animationTime;
						uiHideBaseAnimation = uiHideBaseAnimation2;
					}
				}
			}
			if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.IgnoreHoverSound(num);
			}
			if (hideUiItemTask.needDestroy)
			{
				m_DestroyUiDataList.Add(new DestroyUiData(hideUiItemTask.go, 0f, num + 1f));
			}
			foreach (UiHideBaseAnimation uiHideBaseAnimation3 in components2)
			{
				if ((uiHideBaseAnimation3.uiAnimationType & hideUiItemTask.animationType) == 0)
				{
					continue;
				}
				if (uiHideBaseAnimation3 == uiHideBaseAnimation)
				{
					if (hideUiItemTask.needDestroy)
					{
						DestroyUiDelegate destroyUiDelegate = DestroyGameObject;
						uiHideBaseAnimation3.StartHideAnimation(destroyUiDelegate, hideUiItemTask.completeAction);
					}
					else
					{
						uiHideBaseAnimation3.StartHideAnimation(null, hideUiItemTask.completeAction);
					}
				}
				else
				{
					uiHideBaseAnimation3.StartHideAnimation(null, null);
				}
			}
		}
		else
		{
			if (hideUiItemTask.needDestroy)
			{
				DestroyGameObject(hideUiItemTask.go);
			}
			if (hideUiItemTask.completeAction != null)
			{
				hideUiItemTask.completeAction();
			}
		}
	}

	public void DestroyUiItem(GameObject go)
	{
		if (go != null)
		{
			IntroOutroSound component = go.GetComponent<IntroOutroSound>();
			if (component != null)
			{
				component.PlayOutroSound();
			}
		}
		HideUiItemTask hideUiItemTask = new HideUiItemTask(go);
		DestroyUiItem(hideUiItemTask);
	}
}
