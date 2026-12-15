using UnityEngine;

public class RecyclePointReporter : MonoBehaviour
{
	private Transform m_SelfTransform;

	private void Awake()
	{
		m_SelfTransform = GetComponent<Transform>();
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.recyclePointTransform = m_SelfTransform;
		}
	}
}
