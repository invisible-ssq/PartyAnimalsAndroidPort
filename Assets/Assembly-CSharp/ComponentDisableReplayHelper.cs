using Replay;
using UnityEngine;

public class ComponentDisableReplayHelper : MonoBehaviour
{
	public Behaviour Target;

	private ReplayManager manager;

	private bool isLastFixedUpdateInReplaying;

	private bool isStarted;

	private void Start()
	{
		manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		isStarted = true;
		if (manager == null || !manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
		}
		else if (Target == null)
		{
			Debug.LogErrorFormat("Behaviours is not set");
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
				EnableOrDisableBehaviours(enable: false);
			}
			else
			{
				EnableOrDisableBehaviours(enable: true);
			}
		}
		isLastFixedUpdateInReplaying = manager.isReplaying;
	}

	private void EnableOrDisableBehaviours(bool enable)
	{
		if (Target != null)
		{
			Target.enabled = enable;
		}
	}
}
