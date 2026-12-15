using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using ConfigData;
using DG.Tweening;
using I2.Loc;
using Network;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class OnlineMenu : MonoBehaviour, ConnectRoomHelper.IConnectResultCallbacks, MenuUiRoot.IMenuUiInitCallbacks
{
	public enum HideRoomReasontype
	{
		GamerNumEqualsZero,
		GameModeTypeFilter,
		AvailableFilter,
		InRoomFilter,
		PublicFilter
	}

	public OnlineRoomLoading loadingAnimation;

	public Transform colorMaskAlphaTrans;

	public CanvasGroup noMatchFoundIconGroup;

	public CanvasGroup mottoIconGroup;

	private Tweener m_NoMatchFoundIconFadeTweener;

	private Tweener m_MottoIconFadeTweener;

	private float m_AnimationTime = 0.15f;

	public SearchBoxScript searchBoxScript;

	private static bool s_FakeData = false;

	[HideInInspector]
	public float waitForRoomDestroyTime = 3f;

	[HideInInspector]
	public float normalDelayTime = 1.5f;

	[HideInInspector]
	public float insertItemDelay = 0.5f;

	[HideInInspector]
	public float minRefreshInterval = 10f;

	public RoomItemScrollView roomItemScrollView;

	public QuickJoin quickJoin;

	public HeoScrollbar heoScrollbar;

	private bool m_RoomRefreshed;

	private readonly object m_ListRoomLock = new object();

	private string m_Token;

	private bool m_ShouldListRoom = true;

	private bool m_IsConnectingRoom;

	private PasswordInput m_PasswordInput;

	private List<HeoGameProperty> m_ListedRooms = new List<HeoGameProperty>();

	private Dictionary<string, HeoGameProperty> m_QuickJoinRoomSet = new Dictionary<string, HeoGameProperty>();

	private List<HeoGameProperty> m_QuickJoinRoomList = new List<HeoGameProperty>();

	private Dictionary<string, HeoGameProperty> m_ValidRoomSet = new Dictionary<string, HeoGameProperty>();

	private Dictionary<string, HeoGameProperty> m_IncrementalRoomSetAfterFilter = new Dictionary<string, HeoGameProperty>();

	private RoomFilterMenu.RoomFilter m_RoomFilter = new RoomFilterMenu.RoomFilter();

	private string m_Keyword = string.Empty;

	private bool m_IsRequestingServerData;

	public float firstReceiveRoomDelay;

	public float secondReceiveRoomDelay;

	public float thirdReceiveRoomDelay;

	public float endReceiveRoomDelay;

	public string noRoomFoundLocalizeKey;

	public string noRoomFound2LocalizeKey;

	public Text noRoomFoundText;

	private Localize m_NoRoomFoundLocalize;

	private HeoGameProperty.SortRoomPropertyByPing m_SortRoomPropertyByPing = new HeoGameProperty.SortRoomPropertyByPing();

	private HeoGameProperty.SortRoomPropertyByOccupancyRate m_SortRoomPropertyByOccupancyRate = new HeoGameProperty.SortRoomPropertyByOccupancyRate();

	private IEnumerator m_QuickJoinIEnumerator;

	private bool m_IsQuickJoining = false;

	private int m_QuickJoinRoomIndex = -1;

	private int m_NextQuickJoinRoomIndex = 0;

	private HeoGameProperty m_RoomProperty;

	private LoginToken m_LoginToken;

	private int m_NewRoomsReceivedTimes;

	private bool m_IsRefreshingScrollView;

	private float m_LastRefreshTime = float.MinValue;

	private bool m_IsRefreshTerminate;

	private int m_DestroyInvalidRoomNum;

	private const int kRefreshReminderMaxTimes = 3;

	private bool m_FakeDataRequest;

	private CanvasGroup m_ContentCanvasGroup;

	public bool shouldListRoom
	{
		get
		{
			return m_ShouldListRoom;
		}
		set
		{
			if (m_ShouldListRoom != value)
			{
				m_ShouldListRoom = value;
				if (!m_ShouldListRoom)
				{
					RefreshTermination();
				}
				Debug.LogFormat("[OnlineMenu] new shouldListRoom:{0}", m_ShouldListRoom);
			}
		}
	}

	public bool isConnectingRoom
	{
		get
		{
			return m_IsConnectingRoom;
		}
		set
		{
			if (m_IsConnectingRoom != value)
			{
				m_IsConnectingRoom = value;
				Debug.LogFormat("[OnlineMenu] new isConnectingRoom: {0}", m_IsConnectingRoom);
			}
		}
	}

	public List<HeoGameProperty> listedRooms => m_ListedRooms;

	public RoomFilterMenu.RoomFilter roomFilter
	{
		get
		{
			return m_RoomFilter;
		}
		set
		{
			if (value != null && !m_RoomFilter.IsSameAs(value))
			{
				m_RoomFilter.CloneValues(value);
				m_ListedRooms = FilterRooms(m_ValidRoomSet);
				m_RoomRefreshed = true;
			}
		}
	}

	public bool isRequestingServerData
	{
		get
		{
			return m_IsRequestingServerData;
		}
		set
		{
			if (m_IsRequestingServerData != value)
			{
				m_IsRequestingServerData = value;
				Debug.LogFormat("[OnlineMenu] new isRequestingServerData:{0}", m_IsRequestingServerData);
			}
		}
	}

	public bool isSearching => searchBoxScript.contentText.text != string.Empty;

	public int newRoomsReceivedTimes
	{
		get
		{
			return m_NewRoomsReceivedTimes;
		}
		set
		{
			m_NewRoomsReceivedTimes = value;
		}
	}

	public bool isRefreshingEnd => !m_IsRequestingServerData && !m_RoomRefreshed && !m_IsRefreshingScrollView && Time.realtimeSinceStartup - m_LastRefreshTime > minRefreshInterval;

	public bool isRefreshTerminate
	{
		get
		{
			return m_IsRefreshTerminate;
		}
		set
		{
			if (m_IsRefreshTerminate != value)
			{
				m_IsRefreshTerminate = value;
				Debug.LogFormat("[OnlineMenu] new isRefreshTerminate:{0}", m_IsRefreshTerminate);
			}
		}
	}

	private void Awake()
	{
		m_ContentCanvasGroup = roomItemScrollView.GetComponent<CanvasGroup>();
		m_NoRoomFoundLocalize = noRoomFoundText.GetComponent<Localize>();
		FadeOutNoMatchFoundIcon(0f);
		FadeOutMottoIcon(0f);
		m_IsRefreshingScrollView = false;
		SingletonMonoBehaviour<MenuUiRoot>.singleton.onlineMenu = this;
		s_FakeData = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("RoomListFakeData", defaultValue: false);
		minRefreshInterval = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("MinOnlineMenuRefreshInterval", 10);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.AddMenuUiInitCallbacks(this);
		AutoCreateSingleton<ConnectRoomHelper>.singleton.AddConnectResultCallback(this);
	}

	private void OnEnable()
	{
		Debug.Log("[OnlineMenu] Restore All Filter Menus");
		roomFilter = new RoomFilterMenu.RoomFilter();
	}

	private void OnDisable()
	{
		m_DestroyInvalidRoomNum = 0;
	}

	private void OnDestroy()
	{
		shouldListRoom = false;
		HelperUtil.KillTween(m_NoMatchFoundIconFadeTweener);
		HelperUtil.KillTween(m_MottoIconFadeTweener);
		AutoCreateSingleton<ConnectRoomHelper>.singleton.RemoveConnectResultCallback(this);
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null)
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.RemoveMenuUiInitCallbacks(this);
		}
	}

	private void Init()
	{
		Debug.LogFormat("[OnlineMenu] Init activeSelf: {0}", base.gameObject.activeSelf);
		if (base.gameObject.activeSelf && SingletonMonoBehaviour<MenuUiRoot>.singleton.IsNeedRefreshOnlineMenu())
		{
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(RefreshRoomListDelay());
		}
	}

	private void ListRoom(object state)
	{
		Debug.LogFormat("[OnlineMenu] ListRoom shouldListRoom: {0}", shouldListRoom);
		if (shouldListRoom)
		{
			Debug.LogFormat("[OnlineMenu] Start List Room");
			if (s_FakeData && (SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanDebugMode || SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode))
			{
				m_FakeDataRequest = true;
			}
			else
			{
				ClientAgent.singleton.ListRooms(2000, OnNewRoomsReceived);
			}
		}
		else
		{
			isRefreshTerminate = true;
			Debug.Log("[OnlineMenu] ListRoom refresh terminate");
		}
	}

	private void UpdateIcon()
	{
		Debug.LogFormat("[OnlineMenu] UpdateIcon m_ListedRooms.Count: {0}, searchBoxScript.isSearchValid: {1}", m_ListedRooms.Count, searchBoxScript.isSearchValid);
		if (m_ListedRooms.Count <= 0)
		{
			FadeInNoMatchFoundIcon(m_AnimationTime);
			FadeOutMottoIcon(m_AnimationTime);
		}
		else if (searchBoxScript.isSearchValid && m_ListedRooms.Count > 0 && m_ListedRooms.Count <= 5)
		{
			FadeOutNoMatchFoundIcon(m_AnimationTime);
			FadeInMottoIcon(m_AnimationTime);
		}
		else
		{
			FadeOutNoMatchFoundIcon(m_AnimationTime);
			FadeOutMottoIcon(m_AnimationTime);
		}
	}

	private void RefreshTermination()
	{
		Debug.LogFormat("[OnlineMenu] RefreshTermination");
		EndLoadingAnim();
		RefreshEnd();
		isRefreshTerminate = false;
	}

	private void RefreshEnd()
	{
		Debug.LogFormat("[OnlineMenu] Refresh End");
		isRequestingServerData = false;
		quickJoin.Disable(m_ListedRooms.Count <= 0);
		if (m_ListedRooms.Count <= 0)
		{
			heoScrollbar.FadeOut();
		}
		else
		{
			heoScrollbar.FadeIn();
		}
		UpdateIcon();
	}

	private void AddRoomExclusive(HeoGameProperty newHeoGameProperty, List<HeoGameProperty> roomList)
	{
		int num = roomList.FindIndex((HeoGameProperty x) => x.guid == newHeoGameProperty.guid);
		if (num >= 0)
		{
			HeoGameProperty heoGameProperty = roomList[num];
			Debug.LogFormat("[OnlineMenu] AddRoomExclusive newRoomsReceivedTimes: {0}, exist HeoGameProperty: {1}, new HeoGameProperty: {2}", newRoomsReceivedTimes, heoGameProperty, newHeoGameProperty);
			if (newHeoGameProperty.createTime > heoGameProperty.createTime)
			{
				roomList[num] = newHeoGameProperty;
			}
		}
		else
		{
			roomList.Add(newHeoGameProperty);
		}
	}

	private void AddRoomToSetExclusive(HeoGameProperty heoGameProperty, Dictionary<string, HeoGameProperty> roomSet)
	{
		HeoGameProperty value = null;
		if (roomSet.TryGetValue(heoGameProperty.guid, out value))
		{
			if (heoGameProperty.createTime > value.createTime)
			{
				roomSet[heoGameProperty.guid] = heoGameProperty;
			}
		}
		else
		{
			roomSet.Add(heoGameProperty.guid, heoGameProperty);
		}
	}

	private void OnNewRoomsReceived(List<HeoGameProperty> newRoomList)
	{
		if (newRoomList != null)
		{
			Debug.Log($"[OnlineMenu] OnNewRoomsReceived newRoomList:{newRoomList.Count}");
		}
		newRoomsReceivedTimes++;
		Debug.LogFormat("[OnlineMenu] OnNewRoomsReceived newRoomsReceivedTimes: {0}", newRoomsReceivedTimes);
		if (newRoomsReceivedTimes == 1)
		{
			EndLoadingAnim();
		}
		if (newRoomList == null)
		{
			RefreshEnd();
			return;
		}
		Debug.LogFormat("[OnlineMenu] OnNewRoomsReceived newRoomList count:{0}", newRoomList.Count);
		Dictionary<string, HeoGameProperty> dictionary = new Dictionary<string, HeoGameProperty>();
		Dictionary<string, HeoGameProperty> dictionary2 = new Dictionary<string, HeoGameProperty>();
		foreach (HeoGameProperty newRoom in newRoomList)
		{
			AddRoomToSetExclusive(newRoom, m_ValidRoomSet);
			if (newRoomsReceivedTimes == 1)
			{
				AddRoomToSetExclusive(newRoom, dictionary);
			}
			else
			{
				AddRoomToSetExclusive(newRoom, dictionary2);
			}
		}
		if (newRoomsReceivedTimes == 1)
		{
			List<HeoGameProperty> list = FilterRooms(dictionary);
			if (list != null && list.Count > 0)
			{
				Debug.LogFormat("[OnlineMenu] OnNewRoomsReceived first RoomListAfterFilter count:{0}, Time.frameCount: {1}", list.Count, Time.frameCount);
				m_RoomRefreshed = true;
				for (int i = 0; i < list.Count; i++)
				{
					HeoGameProperty newHeoGameProperty = list[i];
					AddRoomExclusive(newHeoGameProperty, m_ListedRooms);
				}
			}
		}
		else
		{
			List<HeoGameProperty> list2 = FilterRooms(dictionary2);
			if (list2 != null && list2.Count > 0)
			{
				Debug.LogFormat("[OnlineMenu] OnNewRoomsReceived incremental RoomListAfterFilter count:{0}, Time.frameCount: {1}", list2.Count, Time.frameCount);
				if (m_IncrementalRoomSetAfterFilter.Count == 0)
				{
					m_RoomRefreshed = true;
				}
				for (int j = 0; j < list2.Count; j++)
				{
					HeoGameProperty heoGameProperty = list2[j];
					AddRoomToSetExclusive(heoGameProperty, m_IncrementalRoomSetAfterFilter);
				}
			}
		}
		quickJoin.Disable(m_ListedRooms.Count <= 0);
		if (m_ListedRooms.Count <= 0)
		{
			heoScrollbar.FadeOut();
		}
		else
		{
			heoScrollbar.FadeIn();
		}
	}

	private IEnumerator RefreshRoomListDelay()
	{
		Debug.LogFormat("[OnlineMenu] RefreshRoomListDelay isRefreshingEnd: {0}", isRefreshingEnd);
		if (isRefreshingEnd)
		{
			m_LastRefreshTime = Time.realtimeSinceStartup;
			isRequestingServerData = true;
			newRoomsReceivedTimes = 0;
			m_ValidRoomSet.Clear();
			m_ListedRooms.Clear();
			m_IncrementalRoomSetAfterFilter.Clear();
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(BlockOnlineMenuRaycastsForFadeItem());
			StartLoadingAnim();
			ClearScrollView();
			quickJoin.Disable(disabled: true);
			heoScrollbar.FadeOut();
			if (SingletonMonoBehaviour<MenuUiRoot>.singleton.needExtraDelay)
			{
				SingletonMonoBehaviour<MenuUiRoot>.singleton.needExtraDelay = false;
				yield return new WaitForSeconds(SingletonMonoBehaviour<MenuUiRoot>.singleton.extraDelay);
			}
			else if (SingletonMonoBehaviour<MenuUiRoot>.singleton.lastMenuName == "WaitingSceneUiRoot3D_OnlineGame")
			{
				yield return new WaitForSeconds(waitForRoomDestroyTime);
			}
			else
			{
				yield return new WaitForSeconds(normalDelayTime);
			}
			ThreadPool.QueueUserWorkItem(ListRoom);
		}
	}

	private void ClearQuickJonRooms()
	{
		Debug.LogFormat("[OnlineMenu] ClearQuickJonRooms");
		m_QuickJoinRoomSet.Clear();
		m_QuickJoinRoomList.Clear();
	}

	private bool AddQuickJoinRooms(List<HeoGameProperty> heoGameProperties)
	{
		Debug.LogFormat("[OnlineMenu] AddQuickJoinRooms");
		if (heoGameProperties == null || heoGameProperties.Count == 0)
		{
			return false;
		}
		Debug.LogFormat("[OnlineMenu] AddQuickJoinRooms heoGameProperties.Count:{0}", heoGameProperties.Count);
		for (int i = 0; i < heoGameProperties.Count; i++)
		{
			HeoGameProperty heoGameProperty = heoGameProperties[i];
			m_QuickJoinRoomSet.Add(heoGameProperty.guid, heoGameProperty);
			m_QuickJoinRoomList.Add(heoGameProperty);
		}
		m_QuickJoinRoomList.Sort(m_SortRoomPropertyByOccupancyRate);
		return true;
	}

	private void StartLoadingAnim()
	{
		Debug.Log("[OnlineMenu] StartLoadingAnim");
		FadeOutNoMatchFoundIcon(m_AnimationTime);
		FadeOutMottoIcon(m_AnimationTime);
		loadingAnimation.transform.parent.gameObject.SetActive(value: true);
		loadingAnimation.FadeIn();
	}

	private void EndLoadingAnim()
	{
		Debug.Log("[OnlineMenu] EndLoadingAnim");
		if (!(loadingAnimation != null))
		{
			return;
		}
		loadingAnimation.FadeOut(delegate
		{
			if (loadingAnimation != null && loadingAnimation.transform != null && loadingAnimation.transform.parent != null && loadingAnimation.transform.parent.gameObject != null)
			{
				loadingAnimation.transform.parent.gameObject.SetActive(value: false);
			}
		});
	}

	public void RefreshRoomList()
	{
		Debug.Log("[OnlineMenu] RefreshRoomList");
		SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(RefreshRoomListDelay());
	}

	private void Update()
	{
		if (s_FakeData && (SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanDebugMode || SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode) && m_FakeDataRequest)
		{
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(OnNewRoomsReceivedIEnumerator());
			m_FakeDataRequest = false;
		}
		if (isRefreshTerminate)
		{
			RefreshTermination();
		}
		lock (m_ListRoomLock)
		{
			if (m_RoomRefreshed && !m_IsRefreshingScrollView)
			{
				Debug.LogFormat("[OnlineMenu] IsRefreshingScrollView frameCount: {0}", Time.frameCount);
				m_IsRefreshingScrollView = true;
				StartCoroutine(RefreshScrollView());
				m_RoomRefreshed = false;
			}
		}
		if (!m_IsQuickJoining || m_NextQuickJoinRoomIndex == m_QuickJoinRoomIndex)
		{
			return;
		}
		if (m_NextQuickJoinRoomIndex < m_QuickJoinRoomList.Count)
		{
			m_QuickJoinRoomIndex = m_NextQuickJoinRoomIndex;
			Debug.LogFormat("[OnlineMenu] quick join trying room:{0}", m_QuickJoinRoomIndex);
			HeoGameProperty heoGameProperty = m_QuickJoinRoomList[m_QuickJoinRoomIndex];
			ClientAgent.singleton.TrackRoomProperty(heoGameProperty.id, delegate(HeoGameProperty newHeoGameProperty)
			{
				if (newHeoGameProperty == null)
				{
					m_NextQuickJoinRoomIndex++;
				}
				else
				{
					heoGameProperty.CloneValue(newHeoGameProperty);
					Debug.LogFormat("[OnlineMenu] quick join TrackRoomProperty:{0}", newHeoGameProperty);
					if (!string.IsNullOrEmpty(newHeoGameProperty.pwdHash))
					{
						m_NextQuickJoinRoomIndex++;
						Debug.LogFormat("[OnlineMenu] quick join private, try next room:{0}", m_NextQuickJoinRoomIndex);
					}
					else if (newHeoGameProperty.curCharacterNum >= newHeoGameProperty.maxCharacterNum)
					{
						m_NextQuickJoinRoomIndex++;
						Debug.LogFormat("[OnlineMenu] quick join no character position, try next room:{0}", m_NextQuickJoinRoomIndex);
					}
					else
					{
						Debug.LogFormat("[OnlineMenu] quick join try connect room:{0}", newHeoGameProperty);
						isConnectingRoom = true;
						ConnectRoom(newHeoGameProperty, isOberver: false);
					}
				}
			});
		}
		else
		{
			QuickJoinEnd(success: false);
		}
	}

	public void ConnectRoom(HeoGameProperty room, bool isOberver)
	{
		Debug.LogFormat("[OnlineMenu] ConnectRoom room:{0}, isOberver:{1}", room, isOberver);
		shouldListRoom = false;
		LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
		if (isOberver)
		{
			loginToken.indexInRoom = 9;
		}
		AutoCreateSingleton<ConnectRoomHelper>.singleton.ConnectToHeoGameProperty(room, loginToken);
	}

	private bool IsRoomIndexValid(int roomIndex)
	{
		return roomIndex >= 0 && roomIndex < m_ListedRooms.Count;
	}

	public void OnJoinRoom(HeoGameProperty heoGameProperty)
	{
		Debug.LogFormat("[OnlineMenu] OnJoinRoom:{0}", heoGameProperty);
		if (heoGameProperty.curGamerNum >= heoGameProperty.maxGamerNum)
		{
			string this_game_is_full = ScriptLocalization.Tips.This_game_is_full;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(this_game_is_full);
		}
		else
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.JOINING;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowEnterRoomTip();
			StartCoroutine(JoinRoomAsync(heoGameProperty));
		}
	}

	private void TrackAndConnect(string roomId)
	{
		ConnectRoomHelper.TrackRoomProperty(roomId, delegate(ConnectRoomHelper.CheckRoomResult checkRoomResult)
		{
			string empty = string.Empty;
			switch (checkRoomResult.checkRoomResultType)
			{
			case ConnectRoomHelper.CheckRoomResultType.Error:
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
				empty = ScriptLocalization.MessageBox.Failed_to_join;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(empty);
				break;
			case ConnectRoomHelper.CheckRoomResultType.RoomNotExist:
			{
				string showTip = ScriptLocalization.Tips.This_game_no_longer_exists;
				m_DestroyInvalidRoomNum++;
				if (m_DestroyInvalidRoomNum >= 3)
				{
					showTip = ScriptLocalization.Tips.This_game_no_longer_exists_try_refreshing_to_get_a;
					m_DestroyInvalidRoomNum = 0;
				}
				StartCoroutine(DestroyEnterRoomTipDelay(showTip));
				break;
			}
			case ConnectRoomHelper.CheckRoomResultType.RoomFull:
				StartCoroutine(DestroyEnterRoomTipDelay("This game is full"));
				break;
			case ConnectRoomHelper.CheckRoomResultType.Success:
				ConnectRoom(checkRoomResult.heoGameProperty, isOberver: false);
				break;
			}
		});
	}

	private IEnumerator JoinRoomAsync(HeoGameProperty heoGameProperty)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isCheckingInRoom)
		{
			yield return new WaitWhile(() => SingletonMonoBehaviour<StaticGameInfo>.singleton.isCheckingInRoom);
			if (string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId))
			{
				ConnectRoom(heoGameProperty, isOberver: false);
			}
		}
		else if (string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId))
		{
			ConnectRoom(heoGameProperty, isOberver: false);
		}
		else
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.InvokeJoinPreviousGame();
		}
	}

	private IEnumerator DestroyEnterRoomTipDelay(string showTip)
	{
		yield return new WaitForSeconds(1f);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
		if (!string.IsNullOrEmpty(showTip))
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(showTip);
		}
	}

	public void ShowRoomMenu(HeoGameProperty heoGameProperty)
	{
		Debug.LogFormat("[OnlineMenu] ShowRoomMenu:{0}", heoGameProperty);
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "RoomUiItemMoreChoices";
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		RoomUiItemMoreChoices component = gameObject.GetComponent<RoomUiItemMoreChoices>();
		component.heoGameProperty = heoGameProperty;
		component.onlineMenu = this;
	}

	public void OnObserveRoom(HeoGameProperty heoGameProperty)
	{
		Debug.LogFormat("[OnlineMenu] OnObserveRoom:{0}", heoGameProperty);
		ConnectRoom(heoGameProperty, isOberver: true);
	}

	public void QuickJoin()
	{
		Debug.LogFormat("[OnlineMenu] QuickJoin");
		SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.MATCHING;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowEnterRoomTip(isReconnect: false, allowClose: true);
		m_QuickJoinIEnumerator = QuickJoinAsync();
		StartCoroutine(m_QuickJoinIEnumerator);
		AutoCreateSingleton<ConnectRoomHelper>.singleton.showConnectionTip = false;
		AutoCreateSingleton<ConnectRoomHelper>.singleton.showErrorTips = false;
	}

	private IEnumerator QuickJoinAsync()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isCheckingInRoom)
		{
			yield return new WaitWhile(() => SingletonMonoBehaviour<StaticGameInfo>.singleton.isCheckingInRoom);
		}
		if (string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.anotherRoomId))
		{
			m_IsQuickJoining = true;
			m_QuickJoinRoomIndex = -1;
			m_NextQuickJoinRoomIndex = 0;
		}
		else
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.InvokeJoinPreviousGame();
		}
		m_QuickJoinIEnumerator = null;
	}

	public void QuickJoinEnd(bool success)
	{
		Debug.LogFormat("[OnlineMenu] QuickJoinEnd:{0}", success);
		StopQuickJoin();
		if (success)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.JOINING;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowEnterRoomTip();
		}
		else
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
			string no_game_available = ScriptLocalization.Tips.No_game_available;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(no_game_available);
		}
		AutoCreateSingleton<ConnectRoomHelper>.singleton.showConnectionTip = true;
		AutoCreateSingleton<ConnectRoomHelper>.singleton.showErrorTips = true;
	}

	public void StopQuickJoin()
	{
		Debug.LogFormat("[OnlineMenu] StopQuickJoin");
		m_IsQuickJoining = false;
		if (m_QuickJoinIEnumerator != null)
		{
			StopCoroutine(m_QuickJoinIEnumerator);
			m_QuickJoinIEnumerator = null;
		}
	}

	public void SearchRoom(string keyword)
	{
		m_Keyword = keyword;
		roomItemScrollView.OnItemCleared();
		m_ListedRooms = FilterRooms(m_ValidRoomSet);
		UpdateIcon();
		m_RoomRefreshed = true;
	}

	private List<HeoGameProperty> FilterRooms(Dictionary<string, HeoGameProperty> roomDictionary)
	{
		if (roomDictionary == null)
		{
			return null;
		}
		Debug.LogFormat("[OnlineMenu] FilterRooms before roomDictionary count:{0}", roomDictionary.Count);
		List<HeoGameProperty> list = new List<HeoGameProperty>();
		foreach (KeyValuePair<string, HeoGameProperty> item in roomDictionary)
		{
			if (item.Value.curGamerNum <= 0 || (!roomFilter.gameModes.Contains(item.Value.gameModeType) && item.Value.gameModeType != 0))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(m_Keyword))
			{
				string text = item.Value.roomName.ToLower();
				string value = m_Keyword.ToLower();
				if (!text.Contains(value))
				{
					continue;
				}
			}
			if ((roomFilter.isFullMemeber || item.Value.curCharacterNum < item.Value.maxCharacterNum) && (roomFilter.inGaming || !item.Value.isGaming) && (roomFilter.isPrivate || string.IsNullOrEmpty(item.Value.pwdHash)))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	private IEnumerator RefreshScrollView()
	{
		Debug.LogFormat("[OnlineMenu] RefreshScrollView Time.frameCount: {0}", Time.frameCount);
		if (m_IncrementalRoomSetAfterFilter.Count > 0)
		{
			yield return new WaitForSeconds(insertItemDelay);
			Debug.LogFormat("[OnlineMenu] RefreshScrollView m_IncrementalListAfterFilter.Count: {0}, {1}", m_IncrementalRoomSetAfterFilter.Count, Time.frameCount);
			HashSet<string> updateRoomSet = new HashSet<string>();
			HashSet<string> newAddRoomSet = new HashSet<string>();
			foreach (KeyValuePair<string, HeoGameProperty> keyValuePair in m_IncrementalRoomSetAfterFilter)
			{
				HeoGameProperty newRoom = keyValuePair.Value;
				HeoGameProperty existHeoGameProperty = null;
				if (m_QuickJoinRoomSet.TryGetValue(newRoom.guid, out existHeoGameProperty))
				{
					m_QuickJoinRoomSet[newRoom.guid] = newRoom;
					for (int index2 = 0; index2 < m_QuickJoinRoomList.Count; index2++)
					{
						HeoGameProperty item = m_QuickJoinRoomList[index2];
						if (item.guid == newRoom.guid)
						{
							m_QuickJoinRoomList[index2] = newRoom;
						}
					}
				}
				else
				{
					m_QuickJoinRoomSet.Add(newRoom.guid, newRoom);
					m_QuickJoinRoomList.Add(newRoom);
				}
				int existedIndex = m_ListedRooms.FindIndex((HeoGameProperty x) => x.guid == newRoom.guid);
				if (existedIndex >= 0)
				{
					HeoGameProperty existedRoom = m_ListedRooms[existedIndex];
					if (newRoom.createTime > existedRoom.createTime)
					{
						m_ListedRooms[existedIndex] = newRoom;
						updateRoomSet.Add(newRoom.guid);
						Debug.LogFormat("[OnlineMenu] RefreshScrollView updateRoomSet:{0}", newRoom.guid);
					}
				}
				else
				{
					m_ListedRooms.Add(newRoom);
					newAddRoomSet.Add(newRoom.guid);
					Debug.LogFormat("[OnlineMenu] RefreshScrollView newAddRoomSet:{0}", newRoom.guid);
				}
			}
			m_IncrementalRoomSetAfterFilter.Clear();
			m_QuickJoinRoomList.Sort(m_SortRoomPropertyByOccupancyRate);
			m_ListedRooms.Sort(m_SortRoomPropertyByPing);
			for (int index = 0; index < m_ListedRooms.Count; index++)
			{
				HeoGameProperty heoGameProperty = m_ListedRooms[index];
				if (updateRoomSet.Contains(heoGameProperty.guid))
				{
					roomItemScrollView.OnItemUpdated(index);
				}
				else if (newAddRoomSet.Contains(heoGameProperty.guid))
				{
					roomItemScrollView.OnItemAdded(index);
				}
			}
		}
		else
		{
			Debug.LogFormat("[OnlineMenu] RefreshScrollView m_ListedRooms.Count: {0}, {1}", m_ListedRooms.Count, Time.frameCount);
			roomItemScrollView.StopMovingScrollView();
			m_ListedRooms.Sort(m_SortRoomPropertyByPing);
			ClearQuickJonRooms();
			AddQuickJoinRooms(m_ListedRooms);
			yield return StartCoroutine(roomItemScrollView.OnListRefreshed());
		}
		roomItemScrollView.UpdateUnvisibleRoomItemAlpha();
		m_IsRefreshingScrollView = false;
		Debug.LogFormat("[OnlineMenu] RefreshScrollView isRefreshingScrollView end, Time.frameCount: {0}", Time.frameCount);
	}

	public void ClearScrollView()
	{
		Debug.Log("[OnlineMenu] ClearScrollView");
		roomItemScrollView.StopMovingScrollView();
		roomItemScrollView.OnItemCleared();
	}

	private void FadeInNoMatchFoundIcon(float time)
	{
		FadeNoMatchFoundIcon(1f, time);
	}

	private void FadeOutNoMatchFoundIcon(float time)
	{
		FadeNoMatchFoundIcon(0f, time);
	}

	private void FadeNoMatchFoundIcon(float iconAlpha, float time)
	{
		HelperUtil.KillTween(m_NoMatchFoundIconFadeTweener);
		m_NoRoomFoundLocalize.SetTerm(isSearching ? noRoomFound2LocalizeKey : noRoomFoundLocalizeKey);
		m_NoMatchFoundIconFadeTweener = noMatchFoundIconGroup.DOFade(iconAlpha, time);
	}

	private void FadeInMottoIcon(float time)
	{
		FadeMottoIcon(1f, time);
	}

	private void FadeOutMottoIcon(float time)
	{
		FadeMottoIcon(0f, time);
	}

	private void FadeMottoIcon(float alpha, float time)
	{
		HelperUtil.KillTween(m_MottoIconFadeTweener);
		m_MottoIconFadeTweener = mottoIconGroup.DOFade(alpha, time);
	}

	private void GetNewRoomListForDebug(List<HeoGameProperty> newRooms, string roomNamePrefix = "", int extraPing = 0)
	{
		if (!s_FakeData)
		{
			return;
		}
		Dictionary<string, RoomListForDebug> allRoomListForDebug = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllRoomListForDebug();
		foreach (KeyValuePair<string, RoomListForDebug> item in allRoomListForDebug)
		{
			HeoGameProperty heoGameProperty = new HeoGameProperty();
			heoGameProperty.id = item.Key;
			heoGameProperty.pwdHash = item.Value.pwdHash;
			heoGameProperty.gameModeType = (GlobalVariables.GameModeType)Enum.Parse(typeof(GlobalVariables.GameModeType), item.Value.gameModeType);
			heoGameProperty.isGaming = item.Value.isGaming;
			heoGameProperty.curGamerNum = item.Value.curPlayerNumber;
			heoGameProperty.observerNum = item.Value.observerNum;
			heoGameProperty.ping = item.Value.ping + extraPing;
			RoomSeatsState roomSeatsState = default(RoomSeatsState);
			for (int i = 0; i < 12; i++)
			{
				if (item.Value.closedSeatsMask[i] == '0')
				{
					roomSeatsState[i] = false;
				}
				else
				{
					roomSeatsState[i] = true;
				}
			}
			heoGameProperty.closedSeatsMask = roomSeatsState.GetClosedSeatsMask();
			heoGameProperty.roomName = roomNamePrefix + " " + item.Value.roomName;
			heoGameProperty.guid = Guid.NewGuid().ToString();
			heoGameProperty.createTime = (long)Time.realtimeSinceStartup;
			newRooms.Add(heoGameProperty);
		}
	}

	private IEnumerator OnNewRoomsReceivedIEnumerator()
	{
		Debug.LogFormat("[OnlineMenu] OnNewRoomsReceivedIEnumerator Start");
		List<HeoGameProperty> newRooms3 = new List<HeoGameProperty>();
		yield return new WaitForSeconds(firstReceiveRoomDelay);
		GetNewRoomListForDebug(newRooms3);
		OnNewRoomsReceived(newRooms3);
		newRooms3 = new List<HeoGameProperty>();
		yield return new WaitForSeconds(secondReceiveRoomDelay);
		GetNewRoomListForDebug(newRooms3, "1st Incremental", 100);
		OnNewRoomsReceived(newRooms3);
		newRooms3 = new List<HeoGameProperty>();
		yield return new WaitForSeconds(thirdReceiveRoomDelay);
		GetNewRoomListForDebug(newRooms3, "2nd Incremental", 200);
		OnNewRoomsReceived(newRooms3);
		yield return new WaitForSeconds(endReceiveRoomDelay);
		OnNewRoomsReceived(null);
	}

	public void SetColorMaskAlphaAsLastSibling()
	{
		colorMaskAlphaTrans.SetAsLastSibling();
	}

	private IEnumerator BlockOnlineMenuRaycastsForFadeItem()
	{
		m_ContentCanvasGroup.blocksRaycasts = false;
		yield return new WaitForSeconds(SingletonMonoBehaviour<UiAnimationConfig>.singleton.roomItemFadeTime);
		m_ContentCanvasGroup.blocksRaycasts = true;
		Debug.LogFormat("[OnlineMenu] BlockOnlineMenuRaycastsForFadeItem: {0}", true);
	}

	void ConnectRoomHelper.IConnectResultCallbacks.OnConnectStateChanged(ConnectRoomResult connectRoomResultCode)
	{
		isConnectingRoom = false;
		shouldListRoom = true;
		if (m_PasswordInput != null)
		{
			if (connectRoomResultCode.code == ConnectRoomResult.ConnectRoomResultCode.PwdWrong)
			{
				m_PasswordInput.CheckResult(isCorrect: false);
			}
			else
			{
				m_PasswordInput.CheckResult(isCorrect: true);
			}
		}
		if (m_IsQuickJoining)
		{
			if (connectRoomResultCode.code == ConnectRoomResult.ConnectRoomResultCode.Connecting)
			{
				QuickJoinEnd(success: true);
				return;
			}
			m_NextQuickJoinRoomIndex++;
			Debug.LogFormat("[OnlineMenu] quick join connect error, try next room:{0}", m_NextQuickJoinRoomIndex);
		}
	}

	void MenuUiRoot.IMenuUiInitCallbacks.OnMenuUiInitCallback()
	{
		Init();
	}
}
