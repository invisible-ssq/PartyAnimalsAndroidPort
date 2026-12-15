using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DG.Tweening;
using Network.Account;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ui;

public class NotificationManager : SingletonMonoBehaviour<NotificationManager>, PlayerFriendsManager.IMessageCallback, AccountManager.IOnlineStatusChangedCallback, PlayerFriendsManager.IRefreshCallback, IEventHandler<ClientEventId>, StaticGameInfo.IEnterRoomTipChangedCallbacks
{
	public interface IFriendInvitationAcceptCallbacks
	{
		void OnFriendInvitationAccept();
	}

	private HashSet<IFriendInvitationAcceptCallbacks> m_FriendInvitationAcceptCallbackses = new HashSet<IFriendInvitationAcceptCallbacks>();

	private bool m_NeedCheckNewRequest = true;

	private static string m_ProcessedFilePathName;

	private static string m_UnprocessedFilePathName;

	private GameObject m_NotificationBG;

	private bool m_IsShowingInvitation;

	private bool m_IsShowingRequest;

	private bool m_IsSlidingUp;

	private NotificationDataBase m_FriendRequestData;

	private Coroutine m_FriendInvitationCoroutine;

	private const float kMinInvitationInterval = 0.5f;

	public const float kInvitationDuration = 15f;

	private const float kRequestDuration = 5f;

	private bool m_IsDisabled;

	private Queue<NotificationDataBase> m_NotificationQueue = new Queue<NotificationDataBase>();

	private bool m_IsNotificationActive;

	private bool m_IsShowFriendRequestRedTip;

	private NotificationType m_FirstPosType;

	private Vector2 m_NewShowPos;

	private Tweener m_SlideUpTweener;

	private bool m_IsSuspending;

	public bool needCheckNewRequest
	{
		get
		{
			return m_NeedCheckNewRequest;
		}
		set
		{
			if (m_NeedCheckNewRequest != value)
			{
				m_NeedCheckNewRequest = value;
				Debug.LogFormat("[NotificationManager] m_NeedCheckNewRequest: {0}", m_NeedCheckNewRequest);
			}
		}
	}

	public static string processedFilePathname
	{
		get
		{
			if (string.IsNullOrEmpty(m_ProcessedFilePathName))
			{
				m_ProcessedFilePathName = Path.Combine(Application.persistentDataPath, $"RequestFriend_{AccountManager.singleton.accountInfo.id}.txt");
			}
			return m_ProcessedFilePathName;
		}
	}

	public static string unprocessedFilePathname
	{
		get
		{
			if (string.IsNullOrEmpty(m_UnprocessedFilePathName))
			{
				m_UnprocessedFilePathName = Path.Combine(Application.persistentDataPath, $"RequestFriend_UnProcessed{AccountManager.singleton.accountInfo.id}.txt");
			}
			return m_UnprocessedFilePathName;
		}
	}

	public FriendUiRoot friendUiRoot { get; set; }

	public GameObject currentFriendInvitationGO { get; set; }

	public GameObject currentFriendRequestGO { get; set; }

	public bool isShowingInvitation
	{
		get
		{
			return m_IsShowingInvitation;
		}
		set
		{
			if (m_IsShowingInvitation == value)
			{
				return;
			}
			m_IsShowingInvitation = value;
			Debug.LogFormat("[NotificationManager] isShowingInvitation: {0}", m_IsShowingInvitation);
			if (m_IsShowingInvitation)
			{
				return;
			}
			m_FriendInvitationCoroutine = null;
			DestroyNotificationBackground();
			if (firstPosType == NotificationType.FriendInvitation)
			{
				firstPosType = NotificationType.None;
				if (isShowingRequest)
				{
					firstPosType = NotificationType.FriendRequest;
					SlideUpNotification(currentFriendRequestGO);
				}
			}
		}
	}

	public bool isShowingRequest
	{
		get
		{
			return m_IsShowingRequest;
		}
		set
		{
			if (m_IsShowingRequest == value)
			{
				return;
			}
			m_IsShowingRequest = value;
			Debug.LogFormat("[NotificationManager] isShowingRequest: {0}", m_IsShowingRequest);
			if (m_IsShowingRequest)
			{
				return;
			}
			DestroyNotificationBackground();
			if (firstPosType == NotificationType.FriendRequest)
			{
				firstPosType = NotificationType.None;
				if (isShowingInvitation)
				{
					firstPosType = NotificationType.FriendInvitation;
					SlideUpNotification(currentFriendInvitationGO);
				}
			}
		}
	}

	public bool isSlidingUp
	{
		get
		{
			return m_IsSlidingUp;
		}
		set
		{
			if (m_IsSlidingUp != value)
			{
				m_IsSlidingUp = value;
				Debug.LogFormat("[NotificationManager] m_IsSlidingUp: {0}", m_IsSlidingUp);
			}
		}
	}

	public bool isDisabled
	{
		get
		{
			return m_IsDisabled;
		}
		set
		{
			if (m_IsDisabled != value)
			{
				m_IsDisabled = value;
			}
		}
	}

	public bool isNotificationActive
	{
		get
		{
			Scene activeScene = SceneManager.GetActiveScene();
			if (activeScene.name == "Menu" || activeScene.name == "HallScene" || activeScene.name == "NetworkDefaultScene" || activeScene.name == "VoteScene" || activeScene.name == "RoomScene")
			{
				return true;
			}
			return false;
		}
	}

	public bool isShowFriendRequestRedTip
	{
		get
		{
			return m_IsShowFriendRequestRedTip;
		}
		set
		{
			if (m_IsShowFriendRequestRedTip != value)
			{
				m_IsShowFriendRequestRedTip = value;
				Debug.LogFormat("[NotificationManager] m_IsShowFriendRequestRedTip: {0}", m_IsShowFriendRequestRedTip);
			}
		}
	}

	public NotificationType firstPosType
	{
		get
		{
			return m_FirstPosType;
		}
		set
		{
			if (m_FirstPosType != value)
			{
				m_FirstPosType = value;
				Debug.LogFormat("[NotificationManager] m_FirstPosType: {0}", m_FirstPosType);
			}
		}
	}

	public Vector2 newShowPos
	{
		get
		{
			return m_NewShowPos;
		}
		set
		{
			if (m_NewShowPos != value)
			{
				m_NewShowPos = value;
				Debug.LogFormat("[NotificationManager] m_NewShowPos: {0}", m_NewShowPos);
			}
		}
	}

	public GameObject redPointOnSelfAccount { get; set; }

	public bool isSuspending
	{
		get
		{
			return m_IsSuspending;
		}
		set
		{
			if (m_IsSuspending != value)
			{
				m_IsSuspending = value;
				Debug.LogFormat("[NotificationManager] isSuspending: {0}", isSuspending);
			}
		}
	}

	public void AddFriendInvitationAcceptCallback(IFriendInvitationAcceptCallbacks callbacks)
	{
		m_FriendInvitationAcceptCallbackses.Add(callbacks);
	}

	public void RemoveFriendInvitationAcceptCallback(IFriendInvitationAcceptCallbacks callbacks)
	{
		m_FriendInvitationAcceptCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		SceneManager.activeSceneChanged += OnActiveSceneChanged;
		PlayerFriendsManager.singleton.AddMessageCallback(this);
		PlayerFriendsManager.singleton.AddRefreshCallback(this);
		AccountManager.singleton.AddOnlineStatusChangedCallback(this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	private void Start()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddEnterRoomTipChangedCallback(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_SlideUpTweener);
		PlayerFriendsManager.singleton.RemoveMessageCallback(this);
		PlayerFriendsManager.singleton.RemoveRefreshCallback(this);
		AccountManager.singleton.RemoveOnlineStatusChangedCallback(this);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveEnterRoomTipChangedCallback(this);
		}
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	private void OnActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		if (!isNotificationActive)
		{
			ClearAllNotifications();
		}
	}

	public void InvokeFriendInvitationAcceptCallbacks()
	{
		foreach (IFriendInvitationAcceptCallbacks friendInvitationAcceptCallbackse in m_FriendInvitationAcceptCallbackses)
		{
			friendInvitationAcceptCallbackse.OnFriendInvitationAccept();
		}
	}

	private void SlideUpNotification(GameObject go)
	{
		if (!(go == null))
		{
			isSlidingUp = true;
			RectTransform target = (RectTransform)go.transform.GetChild(0);
			m_SlideUpTweener = target.DOAnchorPosY(SingletonMonoBehaviour<UiAnimationConfig>.singleton.firstNotificationPos.y, SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInNotificationTweenTime).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInNotificationEase).OnComplete(delegate
			{
				isSlidingUp = false;
			});
		}
	}

	private void ShowNotificationBackground()
	{
		if (m_NotificationBG == null)
		{
			Debug.LogFormat("[NotificationManager] ShowNotificationBackground");
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "NotificationBackground";
			createUiItemTask.dontDestroyOnLoad = true;
			m_NotificationBG = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		}
	}

	private void DestroyNotificationBackground()
	{
		Debug.LogFormat("DestroyNotificationBackground m_NotificationBG != null: {0}, isShowingInvitation: {1}, isShowingRequest: {2}", m_NotificationBG != null, isShowingInvitation, isShowingRequest);
		if (m_NotificationBG != null && !isShowingInvitation && !isShowingRequest)
		{
			Debug.LogFormat("[NotificationManager] DestroyNotificationBackground Destroy");
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_NotificationBG);
		}
	}

	private bool IsDuplicateData(NotificationDataBase data)
	{
		if (data.type == NotificationType.FriendInvitation)
		{
			List<NotificationDataBase> list = new List<NotificationDataBase>(m_NotificationQueue.ToList());
			int num = list.FindIndex((NotificationDataBase x) => ((NotificationFriendInvitationData)x).IsSame((NotificationFriendInvitationData)data));
			Debug.LogFormat("[NotificationManager] IsDuplicateData : {0}, redundantIndex: {1}", num >= 0, num);
			return num >= 0;
		}
		return true;
	}

	private void UpdateChildAnchoredPosition(GameObject go)
	{
		Transform child = go.transform.GetChild(0);
		if (child != null)
		{
			((RectTransform)child).anchoredPosition = newShowPos;
		}
	}

	public void SendFriendRequest(NotificationDataBase data)
	{
		Debug.LogFormat("[NotificationManager] SendFriendRequest isOnline: {0}, isNotificationActive: {1}", AccountManager.singleton.accountInfo.isOnline, isNotificationActive);
		if (AccountManager.singleton.accountInfo.isOnline && SingletonMonoBehaviour<MenuUiRoot>.singleton.acceptUserAgreement == 1)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isShowEnterRoomTip || isSuspending)
			{
				isShowingRequest = true;
				isShowFriendRequestRedTip = true;
				ShowRedPointTip();
			}
			else if (!isNotificationActive)
			{
				ClearFriendRequest();
			}
			else
			{
				m_FriendRequestData = data;
				CloseCurrentNotification(currentFriendRequestGO, isFade: true, ShowFriendRequest);
			}
		}
	}

	public void ShowFriendRequest()
	{
		ShowNotificationBackground();
		Debug.LogFormat("[NotificationManager] ShowFriendRequest");
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "NotificationFriendRequest";
		createUiItemTask.dontDestroyOnLoad = true;
		createUiItemTask.createUiDelegateAfterCreate = UpdateChildAnchoredPosition;
		if (firstPosType == NotificationType.FriendInvitation)
		{
			newShowPos = SingletonMonoBehaviour<UiAnimationConfig>.singleton.secondPosWithInvitationOnTop;
		}
		else
		{
			newShowPos = SingletonMonoBehaviour<UiAnimationConfig>.singleton.firstNotificationPos;
			firstPosType = NotificationType.FriendRequest;
		}
		Debug.LogFormat("[NotificationManager] ShowFriendRequest newShowPos: {0}, firstPosType: {1}", newShowPos, firstPosType);
		currentFriendRequestGO = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		NotificationBase component = currentFriendRequestGO.GetComponent<NotificationFriendRequest>();
		((NotificationFriendRequest)component).SetNotification(m_FriendRequestData, 5f);
		isShowingRequest = true;
		isShowFriendRequestRedTip = true;
		ShowRedPointTip();
	}

	public void SendFriendInvitation(NotificationDataBase data)
	{
		Debug.LogFormat("[NotificationManager] SendFriendRequest isOnline: {0}, isNotificationActive: {1}, isShowingInvitation: {2}", AccountManager.singleton.accountInfo.isOnline, isNotificationActive, isShowingInvitation);
		if (!AccountManager.singleton.accountInfo.isOnline || SingletonMonoBehaviour<StaticGameInfo>.singleton.isShowEnterRoomTip || SingletonMonoBehaviour<MenuUiRoot>.singleton.acceptUserAgreement != 1)
		{
			return;
		}
		if (!isNotificationActive)
		{
			ClearAllFriendInvitations();
		}
		else if (!IsDuplicateData(data))
		{
			data.createTime = Time.realtimeSinceStartup;
			m_NotificationQueue.Enqueue(data);
			if (!isShowingInvitation && m_FriendInvitationCoroutine == null)
			{
				m_FriendInvitationCoroutine = StartCoroutine(SendFriendInvitationIEnumerator());
			}
		}
	}

	private IEnumerator SendFriendInvitationIEnumerator()
	{
		yield return new WaitUntil(() => !isSlidingUp);
		ShowFriendInvitation();
	}

	public void ShowFriendInvitation()
	{
		Debug.LogFormat("[NotificationManager] ShowFriendInvitation isNotificationActive: {0}", isNotificationActive);
		if (!isNotificationActive)
		{
			ClearAllFriendInvitations();
		}
		else if (isSuspending)
		{
			Debug.LogFormat("ShowFriendInvitation isSuspending return: {0}", true);
		}
		else if (m_NotificationQueue != null && m_NotificationQueue.Count > 0)
		{
			ShowNotificationBackground();
			NotificationDataBase notificationDataBase = m_NotificationQueue.Peek();
			if (notificationDataBase != null)
			{
				float num = 15f - (Time.realtimeSinceStartup - notificationDataBase.createTime);
				Debug.LogFormat("[NotificationManager] ShowFriendInvitation remainTime: {0}", num);
				if (num > 0.5f)
				{
					CreateUiItemTask createUiItemTask = new CreateUiItemTask();
					createUiItemTask.assetBundleName = "ui";
					createUiItemTask.assetName = "NotificationFriendInvitation";
					createUiItemTask.dontDestroyOnLoad = true;
					createUiItemTask.createUiDelegateAfterCreate = UpdateChildAnchoredPosition;
					if (firstPosType == NotificationType.FriendRequest)
					{
						newShowPos = SingletonMonoBehaviour<UiAnimationConfig>.singleton.secondPosWithRequestOnTop;
					}
					else
					{
						newShowPos = SingletonMonoBehaviour<UiAnimationConfig>.singleton.firstNotificationPos;
						firstPosType = NotificationType.FriendInvitation;
					}
					Debug.LogFormat("[NotificationManager] ShowFriendInvitation newShowPos: {0}, firstPosType: {1}", newShowPos, firstPosType);
					currentFriendInvitationGO = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
					NotificationBase component = currentFriendInvitationGO.GetComponent<NotificationFriendInvitation>();
					((NotificationFriendInvitation)component).SetNotification(notificationDataBase, num);
				}
			}
			else
			{
				ShowNextInvitation();
			}
			isShowingInvitation = true;
		}
		else
		{
			isShowingInvitation = false;
		}
	}

	public void ShowNextInvitation()
	{
		Debug.LogFormat("[NotificationManager] ShowNextInvitation isNotificationActive: {0}", isNotificationActive);
		if (!isNotificationActive)
		{
			ClearAllFriendInvitations();
		}
		else
		{
			ClearCurrentFriendInvitation(isFade: true, ShowFriendInvitation);
		}
	}

	public void ClearAllNotifications()
	{
		ClearAllFriendInvitations();
		ClearFriendRequest();
	}

	public float SuspendNotification()
	{
		isSuspending = true;
		CloseCurrentNotification(currentFriendRequestGO, isFade: true);
		return HideCurrentInvitation();
	}

	public void ResumeNotification(bool accept)
	{
		isSuspending = false;
		if (!accept)
		{
			ShowNextInvitation();
		}
	}

	private float HideCurrentInvitation()
	{
		Debug.LogFormat("[NotificationManager] HideCurrentInvitation");
		if (currentFriendInvitationGO != null)
		{
			currentFriendInvitationGO.SetActive(value: false);
			float remainTime = currentFriendInvitationGO.GetComponent<NotificationFriendInvitation>().remainTime;
			Debug.LogFormat("HideCurrentInvitation remainTime: {0}", remainTime);
			return remainTime;
		}
		return 0f;
	}

	public void ClearAllFriendInvitations()
	{
		Debug.LogFormat("[NotificationManager] ClearAllFriendInvitations");
		CloseCurrentNotification(currentFriendInvitationGO, isFade: false, delegate
		{
			isShowingInvitation = false;
		});
		m_NotificationQueue.Clear();
	}

	public void ClearCurrentFriendInvitation(bool isFade, Action action)
	{
		Debug.LogFormat("[NotificationManager] ClearCurrentFriendInvitation");
		if (isSlidingUp)
		{
			isSlidingUp = false;
			if (m_SlideUpTweener != null && m_SlideUpTweener.active)
			{
				m_SlideUpTweener.Kill();
			}
			m_SlideUpTweener = null;
		}
		CloseCurrentNotification(currentFriendInvitationGO, isFade, delegate
		{
			if (m_NotificationQueue != null && m_NotificationQueue.Count > 0)
			{
				m_NotificationQueue.Dequeue();
			}
			if (action != null)
			{
				action();
			}
		});
	}

	public void ClearFriendRequest(bool isFade = false)
	{
		Debug.LogFormat("[NotificationManager] ClearFriendRequest: {0}", isSlidingUp);
		if (isSlidingUp)
		{
			isSlidingUp = false;
			if (m_SlideUpTweener != null && m_SlideUpTweener.active)
			{
				m_SlideUpTweener.Kill();
			}
			m_SlideUpTweener = null;
		}
		CloseCurrentNotification(currentFriendRequestGO, isFade, delegate
		{
			isShowingRequest = false;
		});
	}

	private void CloseCurrentNotification(GameObject go, bool isFade, Action action = null)
	{
		Debug.LogFormat("[NotificationManager] CloseCurrentNotification");
		if (go != null)
		{
			Debug.LogFormat("[NotificationManager] go: {0}, isFade: {1}", go.name, isFade);
			if (isFade)
			{
				HideUiItemTask hideUiItemTask = default(HideUiItemTask);
				hideUiItemTask.go = go;
				hideUiItemTask.completeAction = action;
				hideUiItemTask.needDestroy = true;
				hideUiItemTask.animationType = UiBaseAnimation.UiAnimationType.All;
				AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(hideUiItemTask);
			}
			else
			{
				UnityEngine.Object.Destroy(go);
				action?.Invoke();
			}
		}
		else
		{
			action?.Invoke();
		}
	}

	void PlayerFriendsManager.IMessageCallback.OnMessage(FriendMessage message)
	{
		Debug.LogFormat("[NotificationManager] OnMessage");
		if (!isNotificationActive && message.type == FriendMessage.Type.FRIEND_REQUEST)
		{
			isShowFriendRequestRedTip = true;
		}
	}

	public void CheckNewFriendRequest()
	{
		Debug.LogFormat("[NotificationManager] CheckNewFriendRequest needCheckNewRequest: {0}", needCheckNewRequest);
		if (!needCheckNewRequest)
		{
			return;
		}
		List<RequestMessage> list = new List<RequestMessage>();
		if (File.Exists(unprocessedFilePathname))
		{
			try
			{
				using StreamReader streamReader = new StreamReader(unprocessedFilePathname);
				string json;
				while ((json = streamReader.ReadLine()) != null)
				{
					RequestMessage item = JsonUtility.FromJson<RequestMessage>(json);
					list.Add(item);
				}
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("read RequestFriend file exception:{0}", ex.Message);
			}
		}
		int count = list.Count;
		int count2 = PlayerFriendsManager.singleton.pendingFriendsList.Count;
		Debug.LogFormat("[NotificationManager] CheckNewFriendRequest pendingFriendsList.Count: {0}, requestMessageList.Count: {1}", count2, count);
		if (count2 > count)
		{
			isShowFriendRequestRedTip = true;
		}
		else if (count2 < count)
		{
			isShowFriendRequestRedTip = false;
			WritePendingRequestDataToFile();
		}
		else
		{
			isShowFriendRequestRedTip = false;
		}
		needCheckNewRequest = false;
	}

	private void WritePendingRequestDataToFile()
	{
		Debug.Log("[NotificationManager] WritePendingRequestDataToFile");
		List<RequestMessage> list = new List<RequestMessage>();
		if (!File.Exists(unprocessedFilePathname))
		{
			return;
		}
		try
		{
			using StreamReader streamReader = new StreamReader(unprocessedFilePathname);
			string json;
			while ((json = streamReader.ReadLine()) != null)
			{
				RequestMessage item = JsonUtility.FromJson<RequestMessage>(json);
				list.Add(item);
			}
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("[NotificationManager] read unprocessedRequestMessages file exception:{0}", ex.Message);
		}
		if (list.Count <= 0)
		{
			return;
		}
		List<string> list2 = PlayerFriendsManager.singleton.pendingFriendsList.Select((FriendInfo x) => x.id).ToList();
		Debug.LogFormat("[NotificationManager] unprocessedRequestMessages.Count: {0}, pendingFriendIds.Count: {1}", list.Count, list2.Count);
		List<RequestMessage> list3 = new List<RequestMessage>();
		for (int i = 0; i < list.Count; i++)
		{
			RequestMessage requestMessage = list[i];
			if (list2.Contains(requestMessage.accountId))
			{
				list3.Add(requestMessage);
			}
		}
		Debug.LogFormat("[NotificationManager] newUnprocessedRequestMessages: {0}", list3.Count);
		try
		{
			using StreamWriter streamWriter = File.CreateText(unprocessedFilePathname);
			for (int j = 0; j < list3.Count; j++)
			{
				RequestMessage obj = list3[j];
				string value = JsonUtility.ToJson(obj);
				streamWriter.WriteLine(value);
			}
		}
		catch (Exception ex2)
		{
			Debug.LogErrorFormat("[NotificationManager] WritePendingRequestDataToFile exception:{0}", ex2.Message);
		}
	}

	public void SetNotificationGoAsLastSibling()
	{
		if (currentFriendInvitationGO != null)
		{
			currentFriendInvitationGO.transform.SetAsLastSibling();
		}
		if (currentFriendRequestGO != null)
		{
			currentFriendRequestGO.transform.SetAsLastSibling();
		}
	}

	public void ShowRedPointTip()
	{
		if (redPointOnSelfAccount != null)
		{
			redPointOnSelfAccount.SetActive(isShowFriendRequestRedTip);
		}
	}

	void AccountManager.IOnlineStatusChangedCallback.OnOnlineStatusChanged(bool isOnline)
	{
		Debug.LogFormat("[NotificationManager] OnOnlineStatusChanged: {0}", isOnline);
		if (!isOnline)
		{
			needCheckNewRequest = true;
		}
	}

	void PlayerFriendsManager.IRefreshCallback.OnRefreshed()
	{
		CheckNewFriendRequest();
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ClientEventId.ReadyToStartGame)
		{
			ClearAllNotifications();
		}
	}

	void StaticGameInfo.IEnterRoomTipChangedCallbacks.OnEnterRoomTipChanged(bool show)
	{
		Debug.LogFormat("[NotificationManager] OnEnterRoomTipChanged show: {0}", show);
		if (show)
		{
			ClearAllNotifications();
		}
	}
}
