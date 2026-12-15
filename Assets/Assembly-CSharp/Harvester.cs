using Character;
using UnityEngine;

public class Harvester : MonoBehaviour
{
	private void Awake()
	{
		if (BoltNetwork.isRunning && BoltNetwork.isClient)
		{
			Object.Destroy(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!base.enabled || !(other != null))
		{
			return;
		}
		Transform parent = other.transform.parent;
		if (parent != null)
		{
			MainController component = parent.GetComponent<MainController>();
			if (component != null && !component.GetIsCharacterDead())
			{
				component.InstantKillByHarvester();
			}
		}
	}
}
