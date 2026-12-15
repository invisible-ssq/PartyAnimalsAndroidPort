using Recreate.Scripts.Network.Entities;
using UnityEngine;

namespace Replay;

public class DetachedBaseReplayHelper : MonoBehaviour
{
	private ReplayManager manager;

	private bool isLastFixedUpdateInReplaying;

	private bool isStarted;

	private DetachedBaseNetworkEntity m_Entity;

	protected virtual void Start()
	{
		manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_Entity = GetComponent<DetachedBaseNetworkEntity>();
		isStarted = true;
		if (manager == null || !manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
		}
		else if (m_Entity == null)
		{
			Debug.LogErrorFormat("DetachedBaseNetworkEntity is not found in {0}", base.name);
		}
	}

	protected virtual void FixedUpdate()
	{
		if (!isStarted)
		{
			return;
		}
		if (isLastFixedUpdateInReplaying != manager.isReplaying)
		{
			if (manager.isReplaying)
			{
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
				{
					m_Entity.StopSync();
				}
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
