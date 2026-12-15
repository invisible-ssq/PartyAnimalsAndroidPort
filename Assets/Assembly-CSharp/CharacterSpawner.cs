using System.Collections.Generic;
using Character;
using UnityEngine;

public class CharacterSpawner : SingletonMonoBehaviour<CharacterSpawner>, GamerInfoManager.IGamerInfoCallbacks, GamerInfoManager.IAiGamerInfoGeneratedCallback, IEventHandler<ServerEventId>
{
	public interface IPlayerCallbacks
	{
		void OnCharacterConnected(MainController mainController);
	}

	public delegate GameObject SpawnCharacterDelegate(string clientId, Vector3 position, Quaternion rotation);

	public HashSet<IPlayerCallbacks> playerCallbacks = new HashSet<IPlayerCallbacks>();

	private SpawnCharacterDelegate m_SpawnCharacterDelegate;

	public bool isDisabled = false;

	public void AddPlayerCallbacks(IPlayerCallbacks callbacks)
	{
		playerCallbacks.Add(callbacks);
	}

	public void RemovePlayerCallback(IPlayerCallbacks callbacks)
	{
		playerCallbacks.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		Debug.LogFormat("[CharacterSpawner] Awake");
	}

	private void Start()
	{
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddGamerInfoCallback(this);
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddAiGamerInfoGeneratedCallback(this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.GameSceneLoadDone, this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveGamerInfoCallback(this);
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveAiGamerInfoGeneratedCallback(this);
		}
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.GameSceneLoadDone, this);
	}

	public void SetSpawnCharacterDelegate(SpawnCharacterDelegate spawnCharacterDelegate)
	{
		m_SpawnCharacterDelegate = spawnCharacterDelegate;
	}

	private void SpawnAllCharacters()
	{
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			MainController mainController = SpawnCharacter(gamerInfo);
			mainController.isInMainLobby = true;
			mainController.isSelfControlled = true;
			if (gamerInfo.accountId == "LocalClientId")
			{
				SingletonMonoBehaviour<CharacterListManager>.singleton.AddControlledCharacter(mainController);
			}
		}
	}

	public MainController SpawnCharacter(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[CharacterSpawner] SpawnCharacter gamerInfo:{0}", gamerInfo);
		Vector3 position = Vector3.zero;
		Quaternion rotation = Quaternion.identity;
		int nextSpawnPointTransform = GetNextSpawnPointTransform(out position, out rotation);
		GameObject gameObject = null;
		gameObject = ((m_SpawnCharacterDelegate != null) ? m_SpawnCharacterDelegate(gamerInfo.accountId, position, rotation) : SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform("character", "character", position, rotation));
		MainController component = gameObject.GetComponent<MainController>();
		component.index = gamerInfo.index;
		component.gamerInfo = gamerInfo;
		SetCharacterPositionIndex(component, nextSpawnPointTransform);
		InvokeCharacterConnectedCallback(component);
		return component;
	}

	private int GetNextSpawnPointTransform(out Vector3 position, out Quaternion rotation)
	{
		return SingletonMonoBehaviour<LobbyColliderRoot>.singleton.GetNextValidTransform(out position, out rotation);
	}

	private void SetCharacterPositionIndex(MainController mainController, int index)
	{
		SingletonMonoBehaviour<LobbyColliderRoot>.singleton.SetCharacterPositionIndex(mainController, index);
	}

	private void DestroyCharacter(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[CharacterSpawner] DestroyCharacter gamerInfo:{0}", gamerInfo);
		if (!(SingletonMonoBehaviour<CharacterListManager>.singleton != null))
		{
			return;
		}
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (mainController != null && mainController.gamerInfo == gamerInfo)
			{
				DestroyCharacter(mainController);
				break;
			}
		}
	}

	private void DestroyCharacter(MainController mainController)
	{
		Debug.LogFormat("[CharacterSpawner] DestroyCharacter mainController:{0}", mainController);
		ReleasePosition(mainController);
		Object.Destroy(mainController.gameObject);
	}

	private static void DestroyObserver(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[CharacterSpawner] DestroyObserver gamerInfo:{0}", gamerInfo);
		if (!(SingletonMonoBehaviour<CharacterListManager>.singleton != null))
		{
			return;
		}
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allObserverList.Count; i++)
		{
			CharacterObserver characterObserver = SingletonMonoBehaviour<CharacterListManager>.singleton.allObserverList[i];
			if (characterObserver != null && characterObserver.gamerInfo == gamerInfo)
			{
				DestroyObserver(characterObserver);
				break;
			}
		}
	}

	private static void DestroyObserver(CharacterObserver characterObserver)
	{
		Debug.LogFormat("[CharacterSpawner] DestroyObserver characterObserver:{0}", characterObserver);
		Object.Destroy(characterObserver.gameObject);
	}

	private static void ReleasePosition(MainController mainController)
	{
		if (SingletonMonoBehaviour<LobbyColliderRoot>.singleton != null)
		{
			SingletonMonoBehaviour<LobbyColliderRoot>.singleton.ReleasePosition(mainController);
		}
	}

	private void InvokeCharacterConnectedCallback(MainController mainController)
	{
		foreach (IPlayerCallbacks playerCallback in playerCallbacks)
		{
			playerCallback.OnCharacterConnected(mainController);
		}
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoCreated(GamerInfo gamerInfo)
	{
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoDeleted(GamerInfo gamerInfo)
	{
		DestroyCharacter(gamerInfo);
		DestroyObserver(gamerInfo);
	}

	void GamerInfoManager.IAiGamerInfoGeneratedCallback.OnAiGamerInfoGenerated(GamerInfo gamerInfo)
	{
		MainController mainController = SpawnCharacter(gamerInfo);
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.CountingDown15)
		{
			mainController.isInMainLobby = true;
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ServerEventId.GameSceneLoadDone)
		{
			SpawnAllCharacters();
		}
	}
}
