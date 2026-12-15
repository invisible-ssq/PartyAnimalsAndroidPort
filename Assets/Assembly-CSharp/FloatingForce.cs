using System.Collections.Generic;
using AssetBundles;
using Character;
using UnityEngine;

public class FloatingForce : MonoBehaviour
{
	private Dictionary<MainController, List<Rigidbody>> m_MainConToRbDic = new Dictionary<MainController, List<Rigidbody>>();

	private RedOctoberMechanicsConfig config;

	private Bounds colliderBound;

	private void Start()
	{
		colliderBound = GetComponent<Collider>().bounds;
		config = AssetBundleManager.LoadAssetFromFile<RedOctoberMechanicsConfig>("mechanicsconfig", "RedOctoberMechanicsConfig");
	}

	private void FixedUpdate()
	{
		if (m_MainConToRbDic.Count == 0)
		{
			return;
		}
		foreach (MainController key in m_MainConToRbDic.Keys)
		{
			if (key != null)
			{
				float num = 2f;
				if (key.skinParameterData != null)
				{
					num *= (float)key.skinParameterData.powerConsumptionSpeed / 100f;
				}
				if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
				{
					num *= SingletonMonoBehaviour<BaseGameController>.singleton.powerConsumptionRatio;
				}
			}
			foreach (Rigidbody item in m_MainConToRbDic[key])
			{
				if (item != null)
				{
					Vector3 vector = item.velocity + config.waterVelocity;
					float num2 = ((key.powerForDisplay == 0) ? 0.5f : 1f);
					if (item.name.Contains("Chest") || item.name.Contains("Waist") || item.name.Contains("Hip"))
					{
						item.AddForce(new Vector3(0f, config.floatingForce * num2, 0f));
						item.AddForce(-vector.normalized * Mathf.Pow(vector.magnitude, 2f) * config.waterResistance);
					}
					else if (item.name.Contains("Head") && colliderBound.Contains(item.position))
					{
						item.AddForce(new Vector3(0f, 12f * num2, 0f));
						item.AddForce(-vector.normalized * Mathf.Pow(vector.magnitude, 2f) * config.waterResistance);
					}
				}
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		Rigidbody attachedRigidbody = other.attachedRigidbody;
		if (!(attachedRigidbody != null) || !attachedRigidbody.name.Contains("Green"))
		{
			return;
		}
		MainController component = attachedRigidbody.transform.parent.GetComponent<MainController>();
		if (component != null)
		{
			if (!m_MainConToRbDic.ContainsKey(component))
			{
				m_MainConToRbDic.Add(component, new List<Rigidbody>());
			}
			m_MainConToRbDic[component].Add(attachedRigidbody);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Rigidbody attachedRigidbody = other.attachedRigidbody;
		if (!(attachedRigidbody != null) || !attachedRigidbody.name.Contains("Green"))
		{
			return;
		}
		MainController component = attachedRigidbody.transform.parent.GetComponent<MainController>();
		if (!(component != null) || !m_MainConToRbDic.ContainsKey(component))
		{
			return;
		}
		m_MainConToRbDic[component].Remove(attachedRigidbody);
		if (m_MainConToRbDic[component].Count == 0)
		{
			float num = 1f;
			if (component.skinParameterData != null)
			{
				num *= (float)component.skinParameterData.powerConsumptionSpeed / 100f;
			}
			if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
			{
				num *= SingletonMonoBehaviour<BaseGameController>.singleton.powerConsumptionRatio;
			}
			m_MainConToRbDic.Remove(component);
		}
	}
}
