using Replay;
using UnityEngine;

public class PhysicsStateController : MonoBehaviour, ReplayManager.IIsReplayingChangedCallback
{
	private static void CheckPhysicsState()
	{
		bool flag = false;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
		{
			flag = true;
		}
		else if (SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			flag = true;
		}
		if (PhysicsDummyModeManager.IsPaused != flag)
		{
			PhysicsDummyModeManager.IsPaused = flag;
		}
	}

	private void Awake()
	{
		SingletonMonoBehaviour<ReplayManager>.singleton.AddIsReplayingChangedCallback(this);
		CheckPhysicsState();
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.RemoveIsReplayingChangedCallback(this);
		}
	}

	void ReplayManager.IIsReplayingChangedCallback.OnIsReplayingChanged(bool isReplaying)
	{
		CheckPhysicsState();
	}
}
