using System;
using System.Collections.Generic;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network.Account;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.Account;

public class ItemManager : AutoCreateSingleton<ItemManager>
{
	public interface IPortraitChangedCallback
	{
		void OnPortraitChanged(Item portrait);
	}

	public interface IItemRefreshedCallback
	{
		void OnItemRefreshed();
	}

	public interface IItemAddedCallback
	{
		void OnItemAdded(List<Item> items);
	}

	public interface IItemDeletedCallback
	{
		void OnItemDeleted(List<Item> items);
	}

	private HashSet<IPortraitChangedCallback> m_PortraitChangedCallbackses = new HashSet<IPortraitChangedCallback>();

	private bool m_IsDefinitionListReady = false;

	private List<Item> m_DefinitionList = new List<Item>();

	private List<Item> m_List = new List<Item>();

	private Item m_CurrentAvatar;

	private Dictionary<string, Item> m_DefinitionMap = new Dictionary<string, Item>();

	private Action<bool> m_TempRefreshCallback;

	protected HashSet<IItemRefreshedCallback> m_ItemRefreshedCallbacks = new HashSet<IItemRefreshedCallback>();

	protected HashSet<IItemAddedCallback> m_ItemAddedCallbacks = new HashSet<IItemAddedCallback>();

	protected HashSet<IItemDeletedCallback> m_ItemDeletedCallbacks = new HashSet<IItemDeletedCallback>();

	public List<Item> list => m_List;

	public List<Item> definitionList => m_DefinitionList;

	public Item currentAvatar
	{
		get
		{
			return m_CurrentAvatar;
		}
		set
		{
			if (m_CurrentAvatar == value)
			{
				return;
			}
			m_CurrentAvatar = value;
			Debug.LogFormat("[ItemManager] new currentAvatar:{0}", m_CurrentAvatar);
			foreach (IPortraitChangedCallback portraitChangedCallbackse in m_PortraitChangedCallbackses)
			{
				portraitChangedCallbackse.OnPortraitChanged(m_CurrentAvatar);
			}
		}
	}

	public void AddPortraitChangedCallback(IPortraitChangedCallback callbacks)
	{
		m_PortraitChangedCallbackses.Add(callbacks);
	}

	public void RemovePortraitChangedCallback(IPortraitChangedCallback callbacks)
	{
		m_PortraitChangedCallbackses.Remove(callbacks);
	}

	public void AddItemRefreshedCallback(IItemRefreshedCallback callback)
	{
		m_ItemRefreshedCallbacks.Add(callback);
	}

	public void RemoveItemRefreshedCallback(IItemRefreshedCallback callback)
	{
		m_ItemRefreshedCallbacks.Remove(callback);
	}

	public void AddItemAddedCallback(IItemAddedCallback callback)
	{
		m_ItemAddedCallbacks.Add(callback);
	}

	public void RemoveAchievementEarnedCallback(IItemAddedCallback callback)
	{
		m_ItemAddedCallbacks.Remove(callback);
	}

	public void AddItemDeletedCallback(IItemDeletedCallback callback)
	{
		m_ItemDeletedCallbacks.Add(callback);
	}

	public void RemoveAchievementRefreshedCallback(IItemDeletedCallback callback)
	{
		m_ItemDeletedCallbacks.Remove(callback);
	}

	private void GetItemDefinitions()
	{
	}

	private void DefinitionListReadyHandler()
	{
		GetItemsFromServer(m_TempRefreshCallback, needCurrentAvatar: true);
	}

	private void GetItemsFromServer(Action<bool> callback, bool needCurrentAvatar = false)
	{
	}

	public void Refresh(Action<bool> callback)
	{
		if (!m_IsDefinitionListReady)
		{
			m_TempRefreshCallback = callback;
			GetItemDefinitions();
		}
		else
		{
			GetItemsFromServer(callback);
		}
	}

	public void SelectAvatar(string shortCode, Action<SelectAvatarResult> callback)
	{
		AwsLambdaClient.singleton.ChangeAvatar(int.Parse(shortCode), delegate(JObject result)
		{
			HandleSelectAvatarCallback(result, shortCode, callback);
		});
	}

	private void HandleSelectAvatarCallback(JObject result, string shortCode, Action<SelectAvatarResult> callback)
	{
		if (result == null || AwsLambdaResponseErrorChecker.HasError((string)result["code"]))
		{
			Debug.LogErrorFormat("ItemManager.HandleSelectAvatarCallback: error = {0}", result);
			callback?.Invoke(new SelectAvatarResult(SelectAvatarResult.ResultCode.Error));
			return;
		}
		FillCurrentAvatar(shortCode);
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			PlayerFriendsManager.singleton.SetPlayerInfoOnPlatform("Avatar", shortCode);
		}
		callback?.Invoke(new SelectAvatarResult(SelectAvatarResult.ResultCode.Success));
	}

	private void FillData(List<string> data, Action<bool> callback)
	{
		m_List.Clear();
		foreach (string datum in data)
		{
			if (m_DefinitionMap.ContainsKey(datum))
			{
				Item item = new Item(m_DefinitionMap[datum]);
				m_List.Add(item);
			}
			else
			{
				Debug.LogWarningFormat("ItemManager.FillData: unknown item shortCode = {0}", datum);
			}
		}
		callback?.Invoke(obj: true);
		CallRefreshedCallbacks();
	}

	private void FillCurrentAvatar(string shortCode)
	{
		currentAvatar = new Item
		{
			shortCode = shortCode,
			type = Item.Type.Avatar
		};
	}

	private void CallRefreshedCallbacks()
	{
		foreach (IItemRefreshedCallback itemRefreshedCallback in m_ItemRefreshedCallbacks)
		{
			itemRefreshedCallback.OnItemRefreshed();
		}
	}

	public void GetItemsForPlayers(List<string> playerIds, Action<Dictionary<string, List<Item>>> callback)
	{
	}

	public bool TryGetItem(string shortCode, out Item item)
	{
		item = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].shortCode == shortCode)
			{
				item = list[i];
				return true;
			}
		}
		return false;
	}

	public bool OwnItem(string shortCode)
	{
		for (int i = 0; i < list.Count; i++)
		{
			Item item = list[i];
			if (item.shortCode == shortCode)
			{
				return true;
			}
		}
		return false;
	}
}
