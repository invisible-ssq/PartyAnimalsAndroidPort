using UnityEngine;

public class RiseWithOcean : MonoBehaviour, GameControllerUtility.IOceanHeightControllerGeneratedCallbacks
{
	private OceanHeightController m_OceanHeightController;

	private void Awake()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null && SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController != null)
		{
			m_OceanHeightController = SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController;
			m_OceanHeightController.AddToRiseWithOceanSet(base.transform);
		}
		else
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.AddOceanHeightControllerGeneratedCallback(this);
		}
	}

	void GameControllerUtility.IOceanHeightControllerGeneratedCallbacks.OnOceanHeightControllerGenerated(OceanHeightController oceanHeightController)
	{
		m_OceanHeightController = oceanHeightController;
		m_OceanHeightController.AddToRiseWithOceanSet(base.transform);
	}
}
