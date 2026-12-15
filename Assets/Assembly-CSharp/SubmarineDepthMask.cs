using UnityEngine;

public class SubmarineDepthMask : MonoBehaviour
{
	private Vector3 m_NormalPosition = new Vector3(0f, -3.2f, 0f);

	private Vector3 m_RisePosition = new Vector3(0f, -0.65f, 0f);

	private Transform m_SelfTransform;

	private OceanHeightController m_OceanHeightController;

	private void Start()
	{
		m_SelfTransform = base.transform;
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			m_OceanHeightController = SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController;
		}
		bool flag = m_OceanHeightController != null && m_OceanHeightController.currentHeight > 0f && SingletonMonoBehaviour<MissileController>.singleton != null && !SingletonMonoBehaviour<MissileController>.singleton.missileSystemInLaunch;
		m_SelfTransform.position = (flag ? m_RisePosition : m_NormalPosition);
	}
}
