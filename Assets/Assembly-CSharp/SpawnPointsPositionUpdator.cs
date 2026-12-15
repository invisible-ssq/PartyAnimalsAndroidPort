using UnityEngine;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class SpawnPointsPositionUpdator : MonoBehaviour, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks
{
	private Vector3 m_LastPosition;

	private bool m_TargetFound;

	public bool isFollowingTarget = true;

	private void Update()
	{
		if (!m_TargetFound && isFollowingTarget && !(SingletonMonoBehaviour<BaseGameController>.singleton == null))
		{
			if (SingletonMonoBehaviour<BaseGameController>.singleton.isAdditiveSceneLoaded)
			{
				FindFollowTarget();
			}
			else
			{
				SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
			}
			m_TargetFound = true;
		}
	}

	void GameControllerUtility.IAdditiveSceneLoadDoneCallbacks.OnAdditiveSceneLoadDone()
	{
		FindFollowTarget();
	}

	private void FindFollowTarget()
	{
		Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			Vector3 origin = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);
			if (Physics.Raycast(origin, Vector3.down, out var hitInfo))
			{
				transform.SetParent(hitInfo.transform);
			}
		}
		Object.Destroy(this);
	}
}
