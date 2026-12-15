using System.Collections.Generic;
using Network;
using UnityEngine;

public class AccountInfoInGameManager : SingletonMonoBehaviour<AccountInfoInGameManager>, ServerManager.IClientConnectionCallbacks
{
	public Dictionary<string, AccountInfoInGame> allAccountInfoInGame = new Dictionary<string, AccountInfoInGame>();

	private void Start()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			return;
		}
		foreach (KeyValuePair<string, BoltConnection> item in ServerManager.singleton.clientIdToConnectionDic)
		{
			BoltEntity boltEntity = BoltNetwork.Instantiate(BoltPrefabs.AccountInfoInGame);
			boltEntity.SetScope(item.Value, inScope: true);
			AccountInfoInGame component = boltEntity.GetComponent<AccountInfoInGame>();
			component.accountId = item.Key;
			component.skinSource = ((!SingletonMonoBehaviour<MapsLoopController>.singleton.alreadyHasSkinAccountIdSet.Contains(component.accountId)) ? AccountInfoInGame.SkinSourceType.NewSkin : AccountInfoInGame.SkinSourceType.OldSkin);
		}
		ServerManager.singleton.AddClientConnectionCallbacks(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (ServerManager.singleton != null)
		{
			ServerManager.singleton.RemoveClientConnectionCallback(this);
		}
	}

	public void AddAccountInfoInGame(AccountInfoInGame accountInfoInGame)
	{
		Debug.Log("[AccountInfoInGameManager] AddAccountInfoInGame:" + accountInfoInGame.accountId);
		allAccountInfoInGame.Add(accountInfoInGame.accountId, accountInfoInGame);
	}

	public void RemoveAccountInfoInGame(AccountInfoInGame accountInfoInGame)
	{
		Debug.Log("[AccountInfoInGameManager] RemoveAccountInfoInGame:" + accountInfoInGame.accountId);
		allAccountInfoInGame.Remove(accountInfoInGame.accountId);
	}

	public AccountInfoInGame GetAccountInfoInGame(string accountId)
	{
		return allAccountInfoInGame.ContainsKey(accountId) ? allAccountInfoInGame[accountId] : null;
	}

	void ServerManager.IClientConnectionCallbacks.OnClientConnected(BoltConnection boltConnection)
	{
		LoginToken loginToken = (LoginToken)boltConnection.AcceptToken;
		string playerId = loginToken.playerId;
		Debug.Log("[AccountInfoInGameManager] OnClientConnected accountId:" + playerId);
		BoltEntity boltEntity = BoltNetwork.Instantiate(BoltPrefabs.AccountInfoInGame);
		boltEntity.SetScope(boltConnection, inScope: true);
		AccountInfoInGame component = boltEntity.GetComponent<AccountInfoInGame>();
		component.accountId = playerId;
		component.skinSource = ((!SingletonMonoBehaviour<MapsLoopController>.singleton.alreadyHasSkinAccountIdSet.Contains(component.accountId)) ? AccountInfoInGame.SkinSourceType.NewSkin : AccountInfoInGame.SkinSourceType.OldSkin);
	}

	void ServerManager.IClientConnectionCallbacks.OnClientDisconnected(BoltConnection boltConnection)
	{
		LoginToken loginToken = (LoginToken)boltConnection.AcceptToken;
		string playerId = loginToken.playerId;
		if (allAccountInfoInGame.TryGetValue(playerId, out var value))
		{
			if (value != null)
			{
				Object.Destroy(value.gameObject);
			}
			allAccountInfoInGame.Remove(playerId);
		}
	}
}
