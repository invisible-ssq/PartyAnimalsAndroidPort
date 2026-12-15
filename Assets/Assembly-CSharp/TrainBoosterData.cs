using UnityEngine;

public class TrainBoosterData
{
	public Coal coal;

	public Transform trans;

	public override string ToString()
	{
		return coal.gameObject.name;
	}
}
