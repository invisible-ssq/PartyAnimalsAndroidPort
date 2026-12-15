using System.Collections.Generic;
using Character;
using UnityEngine;

public class WaterParkPool : MonoBehaviour
{
	private List<MainController> m_CharInPool = new List<MainController>();

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("GreenHip"))
		{
			m_CharInPool.Add(other.GetComponentInParent<MainController>());
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name.StartsWith("GreenHip"))
		{
			MainController componentInParent = other.GetComponentInParent<MainController>();
			m_CharInPool.Remove(componentInParent);
			componentInParent.PowerRegenSpeedMultiByEnvir = 1f;
			componentInParent.PowerConsumptionSpeedMultiByEnvir = 1f;
		}
	}

	private void Update()
	{
		foreach (MainController item in m_CharInPool)
		{
			if (SingletonMonoBehaviour<Wave>.singleton.m_Timer < 120f)
			{
				item.PowerConsumptionSpeedMultiByEnvir = 1.5f;
				if (HasAnyInput(item.inputData))
				{
					item.PowerRegenSpeedMultiByEnvir = 0.1f;
				}
				else
				{
					item.PowerRegenSpeedMultiByEnvir = 0.25f;
				}
			}
			else
			{
				item.PowerConsumptionSpeedMultiByEnvir = 2f;
				if (HasAnyInput(item.inputData))
				{
					item.PowerRegenSpeedMultiByEnvir = 0f;
				}
				else
				{
					item.PowerRegenSpeedMultiByEnvir = 0.1f;
				}
			}
		}
	}

	private bool HasAnyInput(MainController.InputData inputData)
	{
		if (inputData.grab || inputData.headbutt || inputData.jump || inputData.kick || inputData.punch || inputData.moveX != 0f || inputData.moveY != 0f)
		{
			return true;
		}
		return false;
	}
}
