using Character;

public class WarehouseGameController : BaseGameController
{
	public enum Team
	{
		Unknown,
		Team1,
		Team2
	}

	protected bool m_GameShouldEnd = false;

	public ShoppingBag duck;

	public ShoppingBag cart;

	public float respawnTime = 10f;

	public new static WarehouseGameController singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as WarehouseGameController;

	protected override void Start()
	{
		base.Start();
		base.gameTimeDefault = 900f;
	}

	protected override void OnDestroy()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Clear();
		base.OnDestroy();
	}

	protected override void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient || base.isSleeping)
		{
			return;
		}
		base.Update();
		if (m_DeadPlayerListInLastFrame.Count > 0)
		{
			foreach (MainController mainController in m_DeadPlayerListInLastFrame)
			{
				AddJob(respawnTime, delegate
				{
					AllocatePlayersPosition(mainController);
					mainController.ComeBackToLife();
				});
			}
			m_DeadPlayerListInLastFrame.Clear();
		}
		if (base.gameTimePassed > base.gameTimeDefault)
		{
			ForceEndGame();
		}
	}

	public void ResetDuck()
	{
		duck.transform.position = duck.respawnPosition;
		duck.transform.rotation = duck.respawnRotation;
		cart.transform.position = cart.respawnPosition;
		cart.transform.rotation = cart.respawnRotation;
	}
}
