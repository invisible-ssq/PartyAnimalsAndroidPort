using System;
using System.Collections.Generic;
using System.IO;
using Network.Account;
using UnityEngine;

namespace Ui;

public class RequestScrollView : MonoBehaviour, PlayerFriendsManager.IMessageCallback, PlayerFriendsManager.IRefreshCallback, FriendTabRoot.ITabIndexChangedCallbacks
{
	private List<RequestMessage> m_AllRequestMessages = new List<RequestMessage>();

	private Dictionary<string, FriendItemRequest> m_SenderToMessageDic = new Dictionary<string, FriendItemRequest>();

	public Transform contentTransform;

	public GameObject noMessageIcon;

	private void Start()
	{
		if (File.Exists(NotificationManager.processedFilePathname))
		{
			try
			{
				using StreamReader streamReader = new StreamReader(NotificationManager.processedFilePathname);
				string json;
				while ((json = streamReader.ReadLine()) != null)
				{
					RequestMessage requestMessage = JsonUtility.FromJson<RequestMessage>(json);
					AddMessageToList(requestMessage);
				}
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("read RequestFriend file exception:{0}", ex.Message);
			}
		}
		AddMessageFromPendingList(PlayerFriendsManager.singleton.pendingFriendsList, RequestMessage.State.Default);
		AddMessageFromPendingList(PlayerFriendsManager.singleton.pendOvertimeFriendsList, RequestMessage.State.Outdated);
		SortRequestMessageByDate comparer = new SortRequestMessageByDate();
		m_AllRequestMessages.Sort(comparer);
		noMessageIcon.SetActive(m_AllRequestMessages.Count == 0);
		for (int i = 0; i < m_AllRequestMessages.Count; i++)
		{
			RequestMessage requestMessage2 = m_AllRequestMessages[i];
			AddItem(requestMessage2);
		}
		PlayerFriendsManager.singleton.AddMessageCallback(this);
		PlayerFriendsManager.singleton.AddRefreshCallback(this);
	}

	private void OnEnable()
	{
		SingletonMonoBehaviour<NotificationManager>.singleton.isShowFriendRequestRedTip = false;
		SingletonMonoBehaviour<NotificationManager>.singleton.ShowRedPointTip();
	}

	private void OnDestroy()
	{
		WriteAllDataToFile();
		PlayerFriendsManager.singleton.RemoveMessageCallback(this);
		PlayerFriendsManager.singleton.RemoveRefreshCallback(this);
	}

	private void AddMessageFromPendingList(List<FriendInfo> list, RequestMessage.State state)
	{
		for (int i = 0; i < list.Count; i++)
		{
			FriendInfo friendInfo = list[i];
			RequestMessage requestMessage = new RequestMessage();
			requestMessage.accountId = friendInfo.id;
			requestMessage.accountName = friendInfo.userName;
			requestMessage.displayName = friendInfo.displayName;
			requestMessage.avatar = friendInfo.avatar;
			requestMessage.specialId = friendInfo.specialId;
			requestMessage.requestDate = new SerializableDateTime(friendInfo.requestDate);
			requestMessage.state = state;
			AddMessageToList(requestMessage);
		}
	}

	private void AddMessageToList(RequestMessage requestMessage)
	{
		Debug.LogFormat("[RequestScrollView] AddMessageToList requestMessage:{0}", requestMessage);
		m_AllRequestMessages.Add(requestMessage);
	}

	public void AddItem(RequestMessage requestMessage)
	{
		if (m_SenderToMessageDic.ContainsKey(requestMessage.accountId))
		{
			if (requestMessage.state == RequestMessage.State.Default)
			{
				m_SenderToMessageDic[requestMessage.accountId].SetRequestMessage(requestMessage);
				m_SenderToMessageDic[requestMessage.accountId].transform.SetAsFirstSibling();
				ReplaceMessage(requestMessage);
			}
		}
		else
		{
			Debug.LogFormat("[RequestScrollView] AddItem requestMessage:{0}", requestMessage);
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("friendui", "FriendItemRequest", "FriendItemRequest", contentTransform);
			gameObject.transform.SetAsFirstSibling();
			FriendItemRequest component = gameObject.GetComponent<FriendItemRequest>();
			component.SetRequestMessage(requestMessage);
			m_SenderToMessageDic.Add(requestMessage.accountId, component);
		}
	}

	void PlayerFriendsManager.IMessageCallback.OnMessage(FriendMessage message)
	{
		Debug.LogFormat("[RequestScrollView] OnMessage:{0}", message);
		if (message.type == FriendMessage.Type.FRIEND_REQUEST)
		{
			RequestMessage requestMessage = new RequestMessage();
			requestMessage.accountId = message.friendInfo.id;
			requestMessage.accountName = message.friendInfo.userName;
			requestMessage.displayName = message.friendInfo.displayName;
			requestMessage.avatar = message.friendInfo.avatar;
			requestMessage.specialId = message.friendInfo.specialId;
			if (m_SenderToMessageDic.ContainsKey(requestMessage.accountId))
			{
				m_SenderToMessageDic[requestMessage.accountId].transform.SetAsFirstSibling();
				m_SenderToMessageDic[requestMessage.accountId].SetRequestMessage(requestMessage);
				ReplaceMessage(requestMessage);
			}
			else
			{
				requestMessage.requestDate = new SerializableDateTime(message.friendInfo.requestDate);
				AddMessageToList(requestMessage);
				AddItem(requestMessage);
			}
			noMessageIcon.SetActive(m_AllRequestMessages.Count == 0);
		}
	}

	private void ReplaceMessage(RequestMessage requestMessage)
	{
		for (int i = 0; i < m_AllRequestMessages.Count; i++)
		{
			RequestMessage requestMessage2 = m_AllRequestMessages[i];
			if (requestMessage2.accountId == requestMessage.accountId)
			{
				m_AllRequestMessages[i] = requestMessage;
				Debug.LogFormat("[RequestScrollView] requestMessage requestMessage:{0}", requestMessage);
				break;
			}
		}
	}

	void PlayerFriendsManager.IRefreshCallback.OnRefreshed()
	{
		for (int i = 0; i < contentTransform.childCount; i++)
		{
			Transform child = contentTransform.GetChild(i);
			FriendItemRequest component = child.GetComponent<FriendItemRequest>();
			if (component.requestMessage.state == RequestMessage.State.Default)
			{
				SetStateFromPlayerFriendsList(component, PlayerFriendsManager.singleton.friendsList, RequestMessage.State.Accepted);
				SetStateFromPlayerFriendsList(component, PlayerFriendsManager.singleton.pendOvertimeFriendsList, RequestMessage.State.Outdated);
			}
		}
	}

	private void SetStateFromPlayerFriendsList(FriendItemRequest friendItemRequest, List<FriendInfo> list, RequestMessage.State state)
	{
		for (int i = 0; i < list.Count; i++)
		{
			FriendInfo friendInfo = list[i];
			if (friendInfo.id == friendItemRequest.requestMessage.accountId)
			{
				friendItemRequest.requestMessage.state = state;
				friendItemRequest.SetState(state);
			}
		}
	}

	private void WriteAllDataToFile()
	{
		Debug.LogFormat("[RequestScrollView] WriteAllDataToFile");
		WriteRequestDataToFile(NotificationManager.processedFilePathname, RequestMessage.State.Accepted);
		WriteRequestDataToFile(NotificationManager.unprocessedFilePathname, default(RequestMessage.State));
	}

	private void WriteRequestDataToFile(string filePathName, params RequestMessage.State[] filterStateArray)
	{
		Debug.LogFormat("[RequestScrollView] WriteRequestDataToFile filePathName: {0}", filePathName);
		if (m_AllRequestMessages.Count <= 0)
		{
			return;
		}
		try
		{
			using StreamWriter streamWriter = File.CreateText(filePathName);
			for (int i = 0; i < m_AllRequestMessages.Count; i++)
			{
				RequestMessage requestMessage = m_AllRequestMessages[i];
				List<RequestMessage.State> list = new List<RequestMessage.State>(filterStateArray);
				if (list.Contains(requestMessage.state))
				{
					string value = JsonUtility.ToJson(requestMessage);
					streamWriter.WriteLine(value);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("[RequestScrollView] WriteRequestDataToFile exception:{0}", ex.Message);
		}
	}

	public void SyncNotificationToFriendItemRequest(RequestMessage requestMessage)
	{
		RequestMessage requestMessage2 = m_AllRequestMessages.Find((RequestMessage x) => x.requestDate.CompareTo(requestMessage.requestDate) == 0);
		if (requestMessage2 == null)
		{
			return;
		}
		requestMessage2.state = requestMessage.state;
		if (requestMessage2.state != 0)
		{
			FriendItemRequest friendItemRequest = GetFriendItemRequest(requestMessage);
			if (friendItemRequest != null)
			{
				friendItemRequest.SetState(requestMessage2.state);
			}
		}
	}

	public FriendItemRequest GetFriendItemRequest(RequestMessage requestMessage)
	{
		for (int i = 0; i < contentTransform.childCount; i++)
		{
			FriendItemRequest component = contentTransform.GetChild(i).GetComponent<FriendItemRequest>();
			if (component != null && component.requestMessage.requestDate.CompareTo(requestMessage.requestDate) == 0)
			{
				return component;
			}
		}
		return null;
	}

	void FriendTabRoot.ITabIndexChangedCallbacks.OnTabIndexChanged(FriendTabRoot.Tab newIndex)
	{
		Debug.LogFormat("[RequestScrollView] OnTabIndexChanged: {0}", newIndex);
		if (newIndex != 0)
		{
			SingletonMonoBehaviour<NotificationManager>.singleton.isShowFriendRequestRedTip = false;
			SingletonMonoBehaviour<NotificationManager>.singleton.ShowRedPointTip();
		}
	}
}
