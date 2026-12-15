using System.Collections.Generic;
using UnityEngine;

public class GameControllerUtility : SingletonMonoBehaviour<GameControllerUtility>
{
	public interface ITeamSizeBalancedCallbacks
	{
		void OnTeamSizeBalanced();
	}

	public interface INewRoundBeginCdCallbacks
	{
		void OnNewRoundBeginCdStart();
	}

	public interface IReloadSceneCallbacks
	{
		void OnReloadSceneInvoke();
	}

	public interface IStartCountingDownTimeChangedCallbacks
	{
		void OnStartCountingDownTimeChanged(int countingDownTime);
	}

	public interface IAdditiveSceneLoadDoneCallbacks
	{
		void OnAdditiveSceneLoadDone();
	}

	public interface IOceanHeightControllerGeneratedCallbacks
	{
		void OnOceanHeightControllerGenerated(OceanHeightController oceanHeightController);
	}

	private HashSet<ITeamSizeBalancedCallbacks> m_TeamSizeBalancedCallbackses = new HashSet<ITeamSizeBalancedCallbacks>();

	private HashSet<INewRoundBeginCdCallbacks> m_NewRoundBeginCdCallbackses = new HashSet<INewRoundBeginCdCallbacks>();

	public HashSet<IReloadSceneCallbacks> reloadSceneCallbackses = new HashSet<IReloadSceneCallbacks>();

	private HashSet<IStartCountingDownTimeChangedCallbacks> m_StartCountingDownTimeChangedCallbackses = new HashSet<IStartCountingDownTimeChangedCallbacks>();

	private HashSet<IAdditiveSceneLoadDoneCallbacks> m_AdditiveSceneLoadDoneCallbackses = new HashSet<IAdditiveSceneLoadDoneCallbacks>();

	private HashSet<IOceanHeightControllerGeneratedCallbacks> m_OceanHeightControllerGeneratedCallbackses = new HashSet<IOceanHeightControllerGeneratedCallbacks>();

	public HashSet<GameObject> allArtSceneGoSet = new HashSet<GameObject>();

	private OceanHeightController m_OceanHeightController;

	public BaseGameSceneReference baseGameSceneReference { get; set; }

	public OceanHeightController oceanHeightController
	{
		get
		{
			return m_OceanHeightController;
		}
		set
		{
			if (m_OceanHeightController != value)
			{
				m_OceanHeightController = value;
				InvokeOceanHeightControllerGeneratedCallbackses(m_OceanHeightController);
			}
		}
	}

	public float oceanCameraHeightOffset
	{
		get
		{
			float result = 0f;
			if (SingletonMonoBehaviour<CameraManager>.singleton != null && SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera != null && oceanHeightController != null)
			{
				result = SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera.transform.position.y - oceanHeightController.currentHeight * 0.75f;
			}
			return result;
		}
	}

	public void AddTeamSizeBalancedCallback(ITeamSizeBalancedCallbacks callbacks)
	{
		m_TeamSizeBalancedCallbackses.Add(callbacks);
	}

	public void RemoveTeamSizeBalancedCallback(ITeamSizeBalancedCallbacks callbacks)
	{
		m_TeamSizeBalancedCallbackses.Remove(callbacks);
	}

	public void InvokeTeamSizeBalancedCallback()
	{
		foreach (ITeamSizeBalancedCallbacks teamSizeBalancedCallbackse in m_TeamSizeBalancedCallbackses)
		{
			teamSizeBalancedCallbackse.OnTeamSizeBalanced();
		}
	}

	public void AddNewRoundBeginCdCallbacks(INewRoundBeginCdCallbacks callbacks)
	{
		m_NewRoundBeginCdCallbackses.Add(callbacks);
	}

	public void RemoveNewRoundBeginCdCallback(INewRoundBeginCdCallbacks callbacks)
	{
		m_NewRoundBeginCdCallbackses.Remove(callbacks);
	}

	public void InvokeRoundBeginCdCallbacks()
	{
		foreach (INewRoundBeginCdCallbacks newRoundBeginCdCallbackse in m_NewRoundBeginCdCallbackses)
		{
			newRoundBeginCdCallbackse.OnNewRoundBeginCdStart();
		}
	}

	public void AddReloadSceneCallbacks(IReloadSceneCallbacks callbacks)
	{
		reloadSceneCallbackses.Add(callbacks);
	}

	public void RemoveReloadSceneCallback(IReloadSceneCallbacks callbacks)
	{
		reloadSceneCallbackses.Remove(callbacks);
	}

	public void InvokeReloadSceneCallbackses()
	{
		foreach (IReloadSceneCallbacks reloadSceneCallbackse in reloadSceneCallbackses)
		{
			reloadSceneCallbackse.OnReloadSceneInvoke();
		}
	}

	public void AddStartCountingDownTimeChangedCallbacks(IStartCountingDownTimeChangedCallbacks callbacks)
	{
		m_StartCountingDownTimeChangedCallbackses.Add(callbacks);
	}

	public void RemoveStartCountingDownTimeChangedCallback(IStartCountingDownTimeChangedCallbacks callbacks)
	{
		m_StartCountingDownTimeChangedCallbackses.Remove(callbacks);
	}

	public void InvokeStartCountingDownTimeChangedCallbackses(int startCountingDownTime)
	{
		foreach (IStartCountingDownTimeChangedCallbacks startCountingDownTimeChangedCallbackse in m_StartCountingDownTimeChangedCallbackses)
		{
			startCountingDownTimeChangedCallbackse.OnStartCountingDownTimeChanged(startCountingDownTime);
		}
	}

	public void AddAdditiveSceneLoadDoneCallback(IAdditiveSceneLoadDoneCallbacks callbacks)
	{
		m_AdditiveSceneLoadDoneCallbackses.Add(callbacks);
	}

	public void RemoveAdditiveSceneLoadDoneCallback(IAdditiveSceneLoadDoneCallbacks callbacks)
	{
		m_AdditiveSceneLoadDoneCallbackses.Remove(callbacks);
	}

	public void InvokeAdditiveSceneLoadDoneCallbackses()
	{
		foreach (IAdditiveSceneLoadDoneCallbacks additiveSceneLoadDoneCallbackse in m_AdditiveSceneLoadDoneCallbackses)
		{
			additiveSceneLoadDoneCallbackse.OnAdditiveSceneLoadDone();
		}
	}

	public void AddOceanHeightControllerGeneratedCallback(IOceanHeightControllerGeneratedCallbacks callbacks)
	{
		m_OceanHeightControllerGeneratedCallbackses.Add(callbacks);
	}

	public void RemoveOceanHeightControllerGeneratedCallback(IOceanHeightControllerGeneratedCallbacks callbacks)
	{
		m_OceanHeightControllerGeneratedCallbackses.Remove(callbacks);
	}

	public void InvokeOceanHeightControllerGeneratedCallbackses(OceanHeightController oceanHeightController)
	{
		foreach (IOceanHeightControllerGeneratedCallbacks oceanHeightControllerGeneratedCallbackse in m_OceanHeightControllerGeneratedCallbackses)
		{
			oceanHeightControllerGeneratedCallbackse.OnOceanHeightControllerGenerated(oceanHeightController);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_TeamSizeBalancedCallbackses.Clear();
		m_NewRoundBeginCdCallbackses.Clear();
		reloadSceneCallbackses.Clear();
		m_StartCountingDownTimeChangedCallbackses.Clear();
		m_AdditiveSceneLoadDoneCallbackses.Clear();
	}

	public void ActiveAllArtSceneGoSet(bool active)
	{
		foreach (GameObject item in allArtSceneGoSet)
		{
			item.SetActive(active);
		}
	}
}
