using System.Collections.Generic;
using UnityEngine;

public class TrainTele : NetworkBehaviour
{
	[SyncField]
	public bool trainSwitch = true;

	public List<GameObject> trainComponents;

	public Color trainColorR;

	public Color trainColorB;

	public GameObject score;

	private void Update()
	{
		if (trainSwitch)
		{
			score.GetComponent<SubwayScore>().teamIndex = 2;
			{
				foreach (GameObject trainComponent in trainComponents)
				{
					trainComponent.GetComponent<MeshRenderer>().material.color = trainColorB;
				}
				return;
			}
		}
		if (trainSwitch)
		{
			return;
		}
		score.GetComponent<SubwayScore>().teamIndex = 1;
		foreach (GameObject trainComponent2 in trainComponents)
		{
			trainComponent2.GetComponent<MeshRenderer>().material.color = trainColorR;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name == "openkey" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			trainSwitch = !trainSwitch;
		}
	}
}
