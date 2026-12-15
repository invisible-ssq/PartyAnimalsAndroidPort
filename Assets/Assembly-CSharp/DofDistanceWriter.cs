using BeautifyEffect;
using Character;
using UnityEngine;

public class DofDistanceWriter : MonoBehaviour
{
	private CamTargetManager m_Manager;

	private Beautify m_Beautify;

	private void Start()
	{
		m_Manager = Object.FindObjectOfType<CamTargetManager>();
		m_Beautify = GetComponent<Beautify>();
	}

	private void Update()
	{
		Quaternion rotation = m_Manager.cameraItem.unityCamera.transform.rotation;
		Quaternion quaternion = Quaternion.Inverse(rotation);
		Vector3 vector = quaternion * m_Manager.cameraItem.unityCamera.transform.position;
		float num = float.NegativeInfinity;
		float num2 = float.PositiveInfinity;
		if (m_Manager.observing.Count == 1)
		{
			MainController mainController = m_Manager.observing[0];
			if (mainController != null)
			{
				float num3 = m_Manager.ProcessPos(mainController, rotation).z - vector.z;
				num = num3;
				num2 = num3;
				num2 = Mathf.Clamp(num2, 8f, 23f);
				num = Mathf.Clamp(num, 8f, 23f);
			}
		}
		else
		{
			foreach (MainController item in m_Manager.observing)
			{
				if (item != null)
				{
					float a = m_Manager.ProcessPos(item, rotation).z - vector.z;
					num = Mathf.Max(a, num);
					num2 = Mathf.Min(a, num2);
				}
			}
		}
		if (!float.IsInfinity(num) && !float.IsInfinity(num2))
		{
			m_Beautify.depthOfFieldDistance = Mathf.Lerp(m_Beautify.depthOfFieldDistance, num, 0.2f);
			m_Beautify.depthOfFieldForegroundDistance = Mathf.Lerp(m_Beautify.depthOfFieldForegroundDistance, num2, 0.2f);
		}
	}
}
