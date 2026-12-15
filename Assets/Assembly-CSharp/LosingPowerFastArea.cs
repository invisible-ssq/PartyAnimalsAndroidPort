using System.Collections.Generic;
using Character;
using UnityEngine;

public class LosingPowerFastArea : MonoBehaviour
{
	private readonly List<MainController> mcsInsideArea = new List<MainController>();

	private void OnTriggerEnter(Collider other)
	{
		Transform parent = other.transform.parent;
		if (parent != null)
		{
			MainController component = parent.GetComponent<MainController>();
			if (component != null && component.rigidbodyHipTransform.position.y < 8.1f)
			{
				mcsInsideArea.Add(component);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Transform parent = other.transform.parent;
		if (parent != null)
		{
			MainController component = parent.GetComponent<MainController>();
			if (component != null && mcsInsideArea.Contains(component))
			{
				mcsInsideArea.Remove(component);
			}
		}
	}

	private void FixedUpdate()
	{
		foreach (MainController item in mcsInsideArea)
		{
			if (item != null)
			{
				item.physicCharacterController.ForceToUngrab();
			}
		}
	}
}
