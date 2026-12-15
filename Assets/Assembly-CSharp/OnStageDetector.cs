using Character;
using UnityEngine;

public class OnStageDetector : MonoBehaviour
{
	private CamTargetManager m_CamTargetManager;

	private void Start()
	{
		if (BoltNetwork.isRunning && BoltNetwork.isServer)
		{
			Object.Destroy(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (m_CamTargetManager == null)
		{
			GameObject gameObject = GameObject.Find("CamHolder");
			if (gameObject != null)
			{
				m_CamTargetManager = gameObject.GetComponent<CamTargetManager>();
			}
		}
		if (other.transform.name.StartsWith("GreenHip"))
		{
			GameObject gameObject2 = other.transform.parent.gameObject;
			MainController component = gameObject2.GetComponent<MainController>();
			if ((float)component.healthForDisplay > 0f && !m_CamTargetManager.viewingList.Contains(component))
			{
				m_CamTargetManager.viewingList.Add(component);
			}
		}
	}
}
