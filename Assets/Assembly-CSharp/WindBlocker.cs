using UnityEngine;

public class WindBlocker : MonoBehaviour, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks
{
	private WindBursting m_WindTunnel;

	private void Start()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveAdditiveSceneLoadDoneCallback(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(m_WindTunnel == null) && other.name.StartsWith("Green") && !m_WindTunnel.blockedRbs.Contains(other.attachedRigidbody))
		{
			m_WindTunnel.blockedRbs.Add(other.attachedRigidbody);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!(m_WindTunnel == null) && other.name.StartsWith("Green") && m_WindTunnel.blockedRbs.Contains(other.attachedRigidbody))
		{
			m_WindTunnel.blockedRbs.Remove(other.attachedRigidbody);
		}
	}

	void GameControllerUtility.IAdditiveSceneLoadDoneCallbacks.OnAdditiveSceneLoadDone()
	{
		m_WindTunnel = Object.FindObjectOfType<WindBursting>();
	}
}
