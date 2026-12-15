using Recreate.Scripts.Network.Entities;
using UnityEngine;

namespace Replay;

public class DetachedSceneObjectReplayHelper : MonoBehaviour
{
	private ReplayManager manager;

	private bool isLastFixedUpdateInReplaying;

	private bool isStarted;

	private DetachedSceneObjectNetworkEntity m_Entity;

	private void Start()
	{
		manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_Entity = GetComponent<DetachedSceneObjectNetworkEntity>();
		isStarted = true;
		if (manager == null || !manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
		}
		else if (m_Entity == null)
		{
			Debug.LogErrorFormat("DetachedSceneObjectNetworkEntity is not found in {0}", base.name);
		}
	}

	private void FixedUpdate()
	{
		if (!isStarted)
		{
			return;
		}
		if (isLastFixedUpdateInReplaying != manager.isReplaying)
		{
			if (manager.isReplaying)
			{
				m_Entity.StopSync();
			}
			else
			{
				m_Entity.StartSync();
				base.gameObject.SetActive(value: true);
			}
		}
		isLastFixedUpdateInReplaying = manager.isReplaying;
	}
}
