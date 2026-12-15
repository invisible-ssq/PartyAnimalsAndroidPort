using UnityEngine;

public class WarehouseTurnIn : MonoBehaviour
{
	public int team;

	private ShoppingBag turnedInBag;

	private WarehouseGameController controller;

	private void Start()
	{
		controller = WarehouseGameController.singleton;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.gameObject.name.Contains("Duck"))
		{
			return;
		}
		ShoppingBag component = other.gameObject.GetComponent<ShoppingBag>();
		if (component != null && turnedInBag != component)
		{
			turnedInBag = component;
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(team, 1);
			controller.AddJob(1f, delegate
			{
				controller.ResetDuck();
			});
			controller.AddJob(3f, delegate
			{
				turnedInBag = null;
			});
		}
	}
}
