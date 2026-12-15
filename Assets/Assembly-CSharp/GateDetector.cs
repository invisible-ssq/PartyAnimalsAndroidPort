using UnityEngine;

public class GateDetector : MonoBehaviour
{
	private int m_LuggageCounter;

	public ConfigurableJoint doorJoint1;

	public ConfigurableJoint doorJoint2;

	public GameObject greenLight;

	public GameObject redLight;

	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponent<ShoppingBag>() != null)
		{
			m_LuggageCounter++;
			doorJoint1.massScale = 100f;
			doorJoint2.massScale = 100f;
			redLight.SetActive(value: true);
			greenLight.SetActive(value: false);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.GetComponent<ShoppingBag>() != null)
		{
			m_LuggageCounter--;
			if (m_LuggageCounter == 0)
			{
				doorJoint1.massScale = 1f;
				doorJoint2.massScale = 1f;
				redLight.SetActive(value: false);
				greenLight.SetActive(value: true);
			}
		}
	}
}
