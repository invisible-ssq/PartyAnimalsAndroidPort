using System;
using System.Collections.Generic;
using System.Linq;
using Character;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using Replay;
using UnityEngine;

public class CamTargetManager : MonoBehaviour, CharacterListManager.ICharacterAliveCallbacks, GameStateManager.IGamePhaseChangeCallBacks, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks, CharacterListManager.ICharacterCallbacks, MainController.IIsInGameChangedCallback
{
	public interface ICamTargetChangeCallBacks
	{
		void OnIsObservingChange(bool isObserving);

		void OnObserveTargetChange(MainController newTarget);
	}

	public enum TargetType
	{
		SelfSingle,
		SelfMultiple,
		OtherSingle,
		Overview
	}

	private enum DebugProjection
	{
		DISABLE,
		IDENTITY,
		ROTATED
	}

	private enum ProjectionEdgeHits
	{
		TOP_BOTTOM,
		LEFT_RIGHT
	}

	private HashSet<ICamTargetChangeCallBacks> m_CamCallbacks = new HashSet<ICamTargetChangeCallBacks>();

	private TargetType m_TargetType = TargetType.SelfSingle;

	public CameraItem cameraItem;

	private Transform m_CamHolderTrans;

	private Transform m_UnityCamTrans;

	private bool m_AdditiveSceneCallBackRegistered;

	private float m_RemovePlayerAfterDeath;

	public List<MainController> viewingList = new List<MainController>();

	private Vector3 m_ZoomVelocity;

	private bool m_IsStartLobbyTransitionAnim;

	private float m_TransitionTime;

	public Vector3 startPosition;

	private bool m_InitialPosSet;

	private float m_LookAtSelfDelay = 0.1f;

	private bool m_HoldCamera = true;

	private bool m_IsLocalReplaying;

	[HideInInspector]
	public List<MainController> observing = new List<MainController>();

	private IEnumerable<MainController> m_ValidTargets;

	private MainController m_LastControlledChar = null;

	private string m_SelfNameInLastFrame = string.Empty;

	private string m_SelfNameInCurrentFrame = string.Empty;

	private float m_HoldCameraAfterDeath;

	private CharacterBase m_CharacterBase;

	private MainController m_Self = null;

	public bool isReplaying;

	public bool isOverviewPaused;

	private CamHolderRotator m_CamHolderRotator;

	private int m_TargetId = -2;

	public float followDeltaTime = 1.5f;

	public float zoomTime = 0.1f;

	public float zoomTimeWhenRotate = 0.1f;

	private float m_ActualZoomTime;

	protected Vector3 m_FollowVelocity = Vector3.zero;

	private const float kDeltaThreshold = 20f;

	public float margin = -2f;

	public List<MainController> selfControllCharactersForCamera = new List<MainController>();

	private float m_MinX = float.MaxValue;

	private float m_MaxX = float.MinValue;

	private float m_MinY = float.MaxValue;

	private float m_MaxY = float.MinValue;

	private float m_MinZ = float.MaxValue;

	private float m_MaxZ = float.MinValue;

	private Camera m_MainCamera;

	private Collider m_CameraBox;

	public TargetType targetType
	{
		get
		{
			return m_TargetType;
		}
		set
		{
			if (m_TargetType != value)
			{
				m_TargetType = value;
				Debug.LogFormat("[CamTargetManager] new targetType:{0}", m_TargetType);
			}
		}
	}

	private Transform camHolderTrans
	{
		get
		{
			if (m_CamHolderTrans == null)
			{
				m_CamHolderTrans = base.transform;
			}
			return m_CamHolderTrans;
		}
	}

	private Transform unityCamTrans
	{
		get
		{
			if (m_UnityCamTrans == null)
			{
				m_UnityCamTrans = cameraItem.unityCamera.transform;
			}
			return m_UnityCamTrans;
		}
	}

	public bool isInLobbyTransition { get; set; }

	public bool isStartLobbyTransitionAnim
	{
		get
		{
			return m_IsStartLobbyTransitionAnim;
		}
		set
		{
			if (m_IsStartLobbyTransitionAnim != value)
			{
				m_IsStartLobbyTransitionAnim = value;
			}
		}
	}

	public float transitionDuration { get; set; }

	public Ease transitionEase { get; set; }

	private Quaternion startRotation => Quaternion.Euler(0f - base.transform.eulerAngles.x, 0f, 0f);

	public bool holdCamera
	{
		set
		{
			if (m_HoldCamera != value)
			{
				m_HoldCamera = value;
			}
		}
	}

	public bool isLocalReplaying
	{
		set
		{
			m_IsLocalReplaying = value;
		}
	}

	public CharacterBase characterBase
	{
		get
		{
			return m_CharacterBase;
		}
		set
		{
			if (m_CharacterBase != value)
			{
				m_CharacterBase = value;
				self = m_CharacterBase as MainController;
			}
		}
	}

	private MainController self
	{
		get
		{
			return m_Self;
		}
		set
		{
			if (m_Self != value)
			{
				m_Self = value;
				if (m_Self != null && m_Self.GetIsCharacterDead())
				{
					BackToOverview();
				}
			}
		}
	}

	public int targetId
	{
		get
		{
			return m_TargetId;
		}
		private set
		{
			if (m_TargetId == value)
			{
				return;
			}
			Debug.LogFormat("[CamTargetManager] Target set to {0}", value);
			if (value < viewingList.Count)
			{
				if (m_TargetId == -2 || value == -2)
				{
					foreach (ICamTargetChangeCallBacks camCallback in m_CamCallbacks)
					{
						camCallback.OnIsObservingChange(value != -2);
					}
				}
				if (value != -2)
				{
					foreach (ICamTargetChangeCallBacks camCallback2 in m_CamCallbacks)
					{
						if (value == -1)
						{
							camCallback2.OnObserveTargetChange(null);
						}
						else if (value > -1)
						{
							camCallback2.OnObserveTargetChange(viewingList[value]);
						}
					}
				}
			}
			m_TargetId = value;
		}
	}

	private bool m_IsObserving => targetId >= 0;

	public bool isLookingSelf => targetId == -2;

	public void AddCamCallbacks(ICamTargetChangeCallBacks callbacks)
	{
		m_CamCallbacks.Add(callbacks);
	}

	public void RemoveCamCallback(ICamTargetChangeCallBacks callbacks)
	{
		m_CamCallbacks.Remove(callbacks);
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterAliveCallback(this);
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList != null)
			{
				UpdateViewingList();
			}
			selfControllCharactersForCamera = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters;
		}
		m_CamHolderRotator = GetComponent<CamHolderRotator>();
		m_ActualZoomTime = zoomTime;
		m_RemovePlayerAfterDeath = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("RemovePlayerAfterDeath", 1);
		m_HoldCameraAfterDeath = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("HoldCameraAfterDeath", 2f);
	}

	private void Update()
	{
		if (m_IsLocalReplaying && (m_CamHolderRotator == null || m_CamHolderRotator.currentDebugState == CamHolderRotator.DebugState.Normal))
		{
			return;
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode && targetId == -2)
		{
			targetId = -1;
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
		{
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.characterObserver != null)
			{
				if (SingletonMonoBehaviour<CharacterListManager>.singleton.characterObserver.player.GetButtonDown(20))
				{
					GoToLast();
				}
				else if (SingletonMonoBehaviour<CharacterListManager>.singleton.characterObserver.player.GetButtonDown(21))
				{
					GoToNext();
				}
			}
		}
		else if (!isLookingSelf)
		{
			for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; i++)
			{
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[i];
				if (mainController != null)
				{
					if (mainController.player.GetButtonDown(20))
					{
						GoToLast();
					}
					else if (mainController.player.GetButtonDown(21))
					{
						GoToNext();
					}
				}
			}
		}
		if (selfControllCharactersForCamera.Count > 0)
		{
			if (!GetIsAllControlledCharPlaying() || GetIsAllControlledCharDead())
			{
				if (isLookingSelf)
				{
					BackToOverview();
				}
			}
			else if (!isReplaying && !isLookingSelf)
			{
				if (m_LookAtSelfDelay >= 0f)
				{
					targetId = -3;
					m_LookAtSelfDelay -= Time.deltaTime;
				}
				else
				{
					LookAtSelf();
					m_LookAtSelfDelay = 0.1f;
				}
			}
			m_SelfNameInCurrentFrame = self.playerName;
			if (m_SelfNameInCurrentFrame != m_SelfNameInLastFrame)
			{
				Debug.LogFormat("[CamTargetManager] Self name:{0}", m_SelfNameInCurrentFrame);
				m_SelfNameInLastFrame = m_SelfNameInCurrentFrame;
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState <= GameStateManager.GameState.CountingDown5 || (self != null && !self.readyToPlay))
			{
				holdCamera = true;
			}
			else
			{
				holdCamera = false;
			}
		}
	}

	private void LateUpdate()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode || SingletonMonoBehaviour<StaticGameInfo>.singleton.isTutorialMode)
		{
			if (m_CameraBox == null && GameObject.Find("CameraBox") != null)
			{
				m_CameraBox = GameObject.Find("CameraBox").GetComponent<BoxCollider>();
			}
			if (viewingList.Count != SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count)
			{
				viewingList.Clear();
				foreach (MainController allControlledCharacter in SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters)
				{
					viewingList.Add(allControlledCharacter);
				}
			}
			SelfAdjustCamera(viewingList);
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton == null || m_HoldCamera || (m_IsLocalReplaying && (m_CamHolderRotator == null || m_CamHolderRotator.currentDebugState == CamHolderRotator.DebugState.Normal)))
		{
			return;
		}
		if (targetId == -1)
		{
			SelfAdjustCamera(viewingList);
			targetType = TargetType.Overview;
		}
		else if (isLookingSelf)
		{
			if (selfControllCharactersForCamera.Count == 1)
			{
				FollowCharacter(selfControllCharactersForCamera[0]);
				targetType = TargetType.SelfSingle;
			}
			else
			{
				SelfAdjustCamera(selfControllCharactersForCamera);
				targetType = ((selfControllCharactersForCamera.Count != 1) ? TargetType.SelfMultiple : TargetType.SelfSingle);
			}
		}
		else if (m_IsObserving && targetId < viewingList.Count)
		{
			FollowCharacter(viewingList[targetId]);
			targetType = TargetType.OtherSingle;
		}
		if (isInLobbyTransition)
		{
			if (!isStartLobbyTransitionAnim)
			{
				return;
			}
			if (m_TransitionTime <= transitionDuration)
			{
				if (!m_InitialPosSet && observing.Count > 0)
				{
					camHolderTrans.position = FindMiddlePoint(observing) + new Vector3(0f, 80f, 0f);
					unityCamTrans.position = camHolderTrans.position;
					m_FollowVelocity = Vector3.zero;
					m_InitialPosSet = true;
				}
				float t = EaseManager.Evaluate(transitionEase, null, m_TransitionTime, transitionDuration, 0f, 0f);
				if (observing.Count == 0)
				{
					camHolderTrans.position = Vector3.Lerp(startPosition + new Vector3(0f, 80f, 0f), startPosition, t);
				}
				unityCamTrans.localRotation = Quaternion.Lerp(startRotation, Quaternion.identity, t);
				m_TransitionTime += Time.deltaTime;
			}
			else
			{
				isStartLobbyTransitionAnim = false;
				isInLobbyTransition = false;
				m_TransitionTime = 0f;
			}
		}
		else
		{
			Quaternion localRotation = unityCamTrans.localRotation;
			if (localRotation != Quaternion.identity)
			{
				unityCamTrans.localRotation = Quaternion.Lerp(localRotation, Quaternion.identity, 0.2f);
			}
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterAliveCallback(this);
		}
		m_CamCallbacks.Clear();
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	public void UpdateViewingList()
	{
		viewingList.Clear();
		foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
		{
			if (allPlayers.isInGame && allPlayers.skeletonHip != null)
			{
				if (allPlayers == self)
				{
					viewingList.Insert(0, allPlayers);
				}
				else
				{
					viewingList.Add(allPlayers);
				}
			}
		}
	}

	private void GoToNext()
	{
		if (m_CamHolderRotator.currentDebugState == CamHolderRotator.DebugState.Normal && targetId >= -1)
		{
			targetId++;
			if (targetId >= viewingList.Count)
			{
				BackToOverview();
			}
			else if (viewingList[targetId].GetIsCharacterDead() || !viewingList[targetId].isPlaying)
			{
				GoToNext();
			}
		}
	}

	private void GoToLast()
	{
		if (m_CamHolderRotator.currentDebugState == CamHolderRotator.DebugState.Normal)
		{
			targetId--;
			if (targetId < -1)
			{
				targetId = viewingList.Count - 1;
			}
			if (targetId >= 0 && (viewingList[targetId].GetIsCharacterDead() || !viewingList[targetId].isPlaying))
			{
				GoToLast();
			}
		}
	}

	protected virtual void SelfAdjustCamera(List<MainController> list)
	{
		m_ValidTargets = list.Where((MainController target) => target.deathTimer < m_RemovePlayerAfterDeath && target.isPlaying);
		if (m_ValidTargets.Count() == 0)
		{
			return;
		}
		if (m_ValidTargets.Count() == 1)
		{
			FollowCharacter(m_ValidTargets.ElementAt(0));
			return;
		}
		observing.Clear();
		foreach (MainController validTarget in m_ValidTargets)
		{
			observing.Add(validTarget);
		}
		Vector3 vector = FindMiddlePoint(m_ValidTargets);
		Vector3 position = camHolderTrans.position;
		if (Vector3.Distance(camHolderTrans.position, vector) > 100f && !isInLobbyTransition)
		{
			camHolderTrans.position = vector;
		}
		else
		{
			Vector3 position2 = Vector3.SmoothDamp(position, vector, ref m_FollowVelocity, followDeltaTime, float.PositiveInfinity, Time.unscaledDeltaTime);
			if (!float.IsNaN(position2.x) && !float.IsNaN(position2.y) && !float.IsNaN(position2.z))
			{
				camHolderTrans.position = position2;
			}
		}
		if (!isOverviewPaused)
		{
			position = unityCamTrans.localPosition;
			Vector3 position3 = OverviewPos(m_ValidTargets, cameraItem.unityCamera, camHolderTrans.rotation, margin);
			position3 -= vector - camHolderTrans.position;
			vector = unityCamTrans.parent.InverseTransformPoint(position3);
			vector = new Vector3(vector.x, vector.y, Mathf.Min(0f, vector.z));
			m_ActualZoomTime = Mathf.Lerp(m_ActualZoomTime, m_CamHolderRotator.isRotating ? zoomTimeWhenRotate : zoomTime, 0.2f);
			Vector3 localPosition = Vector3.SmoothDamp(position, vector, ref m_ZoomVelocity, m_ActualZoomTime, float.PositiveInfinity, Time.unscaledDeltaTime);
			if (!float.IsNaN(localPosition.x) && !float.IsNaN(localPosition.y) && !float.IsNaN(localPosition.z))
			{
				unityCamTrans.localPosition = localPosition;
			}
		}
	}

	protected void FollowCharacter(MainController targetCon)
	{
		if (targetCon == null)
		{
			BackToOverview();
		}
		if (!((targetCon.skinHipTransform.position - targetCon.skeletonHip.position).sqrMagnitude > 1000f) && (SingletonMonoBehaviour<StaticGameInfo>.singleton.isTutorialMode || !(Vector3.Distance(targetCon.skinPos, SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig.waitingZonePosition) < 5f)))
		{
			if (targetCon.deathTimer > m_HoldCameraAfterDeath)
			{
				BackToOverview();
			}
			if (observing.Count != 1 || observing[0] != targetCon)
			{
				observing.Clear();
				observing.Add(targetCon);
			}
			Vector3 localPosition = unityCamTrans.localPosition;
			if (!isOverviewPaused)
			{
				unityCamTrans.localPosition = Vector3.SmoothDamp(localPosition, Vector3.zero, ref m_ZoomVelocity, zoomTime, float.PositiveInfinity, Time.unscaledDeltaTime);
			}
			Vector3 skinPos = targetCon.skinPos;
			skinPos = GetPosWithCameraBox(targetCon);
			Vector3 position = camHolderTrans.position;
			if ((skinPos - position).magnitude > 100f && !isInLobbyTransition)
			{
				camHolderTrans.position = skinPos;
				return;
			}
			Vector3 position2 = Vector3.SmoothDamp(position, skinPos, ref m_FollowVelocity, followDeltaTime, float.PositiveInfinity, Time.unscaledDeltaTime);
			camHolderTrans.position = position2;
		}
	}

	public void BackToOverview()
	{
		targetId = -1;
	}

	public void LookAtSelf()
	{
		targetId = (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode ? (-1) : (-2));
	}

	public void SetSelfCharacterForCamera(List<MainController> mainControllerList)
	{
		selfControllCharactersForCamera = new List<MainController>();
		for (int i = 0; i < mainControllerList.Count; i++)
		{
			MainController item = mainControllerList[i];
			selfControllCharactersForCamera.Add(item);
		}
	}

	public void ResetSelfCharacterForCamera()
	{
		selfControllCharactersForCamera = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters;
	}

	void CharacterListManager.ICharacterAliveCallbacks.OnCharacterDead(MainController mainController)
	{
		if ((!(SingletonMonoBehaviour<ReplayManager>.singleton != null) || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying) && m_IsObserving && observing.Count == 1 && mainController != observing[0])
		{
			targetId = viewingList.IndexOf(observing[0]);
		}
	}

	void CharacterListManager.ICharacterAliveCallbacks.OnCharacterRevive(MainController mainController)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.CountingDown5 && SingletonMonoBehaviour<CharacterListManager>.singleton.IsAllControlledCharactersReadyToPlay())
		{
			LookAtSelf();
		}
	}

	void GameControllerUtility.IAdditiveSceneLoadDoneCallbacks.OnAdditiveSceneLoadDone()
	{
		if (GameObject.Find("CameraBox") != null)
		{
			m_CameraBox = GameObject.Find("CameraBox").GetComponent<BoxCollider>();
		}
	}

	public bool GetIsAllControlledCharDead()
	{
		for (int i = 0; i < selfControllCharactersForCamera.Count; i++)
		{
			MainController mainController = selfControllCharactersForCamera[i];
			if (mainController.deathTimer < m_HoldCameraAfterDeath)
			{
				return false;
			}
		}
		return true;
	}

	public bool GetIsAllControlledCharPlaying()
	{
		for (int i = 0; i < selfControllCharactersForCamera.Count; i++)
		{
			MainController mainController = selfControllCharactersForCamera[i];
			if (!mainController.isPlaying)
			{
				return false;
			}
		}
		return true;
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		if (mainController.isInGame)
		{
			viewingList.Add(mainController);
		}
		else
		{
			mainController.AddIsInGameChangedCallback(this);
		}
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		if (viewingList.Contains(mainController))
		{
			viewingList.Remove(mainController);
		}
		if (m_IsObserving && observing.Count == 1)
		{
			if (observing[0] == mainController)
			{
				BackToOverview();
			}
			else
			{
				targetId = viewingList.IndexOf(observing[0]);
			}
		}
	}

	void MainController.IIsInGameChangedCallback.OnIsInGameChanged(MainController mainController, bool isInGame)
	{
		if (isInGame && !viewingList.Contains(mainController))
		{
			viewingList.Add(mainController);
		}
		else if (!isInGame && viewingList.Contains(mainController))
		{
			viewingList.Remove(mainController);
		}
	}

	public void ResetValues()
	{
		m_MinX = float.MaxValue;
		m_MaxX = float.MinValue;
		m_MinY = float.MaxValue;
		m_MaxY = float.MinValue;
		m_MinZ = float.MaxValue;
		m_MaxZ = float.MinValue;
	}

	public Vector3 FindMiddlePoint(IEnumerable<MainController> list)
	{
		ResetValues();
		foreach (MainController item in list)
		{
			if (item == null || item.skinHipTransform == null || (item.skinHipTransform.position - item.skeletonHip.position).sqrMagnitude > 1000f)
			{
				continue;
			}
			Transform skinHipTransform = item.skinHipTransform;
			if (skinHipTransform != null)
			{
				Vector3 skinPos = item.skinPos;
				skinPos = GetPosWithCameraBox(item);
				if (skinPos.x < m_MinX)
				{
					m_MinX = skinPos.x;
				}
				if (skinPos.x > m_MaxX)
				{
					m_MaxX = skinPos.x;
				}
				if (skinPos.y < m_MinY)
				{
					m_MinY = skinPos.y;
				}
				if (skinPos.y > m_MaxY)
				{
					m_MaxY = skinPos.y;
				}
				if (skinPos.z < m_MinZ)
				{
					m_MinZ = skinPos.z;
				}
				if (skinPos.z > m_MaxZ)
				{
					m_MaxZ = skinPos.z;
				}
			}
		}
		return new Vector3((m_MinX + m_MaxX) / 2f, (m_MinY + m_MaxY) / 2f, (m_MinZ + m_MaxZ) / 2f);
	}

	public Vector3 OverviewPos(IEnumerable<MainController> list, Camera cam, Quaternion rot, float margin)
	{
		float num = cam.fieldOfView * ((float)Math.PI / 180f) / 2f;
		float halfFovRad = Mathf.Atan(Mathf.Tan(num) * cam.aspect);
		Vector3[] array = list.Select((MainController target) => ProcessPos(target, rot)).ToArray();
		if (array != null && array.Length != 0)
		{
			float num2 = array.Max((Vector3 target) => target.z);
			float num3 = num2 + 3f;
			ProjectionHits projectionHits = ViewProjectionEdgeHits(array, ProjectionEdgeHits.LEFT_RIGHT, num3, halfFovRad).AddPadding(margin, margin);
			ProjectionHits projectionHits2 = ViewProjectionEdgeHits(array, ProjectionEdgeHits.TOP_BOTTOM, num3, num).AddPadding(margin, margin);
			float num4 = Mathf.Max(RequiredCameraPerpedicularDistanceFromProjectionPlane(projectionHits2, num), RequiredCameraPerpedicularDistanceFromProjectionPlane(projectionHits, halfFovRad));
			Vector3 vector = new Vector3((projectionHits.Max + projectionHits.Min) / 2f, (projectionHits2.Max + projectionHits2.Min) / 2f, num3 - num4);
			return rot * vector;
		}
		return unityCamTrans.position;
	}

	public Vector3 ProcessPos(MainController controller, Quaternion rot)
	{
		Vector3 posWithCameraBox = GetPosWithCameraBox(controller);
		Quaternion quaternion = Quaternion.Inverse(rot);
		return quaternion * posWithCameraBox;
	}

	private Vector3 GetPosWithCameraBox(MainController controller)
	{
		Vector3 vector = controller.skinPos;
		if (m_CameraBox != null && !m_CameraBox.bounds.Contains(vector))
		{
			vector = m_CameraBox.ClosestPoint(vector);
		}
		return vector;
	}

	private static float RequiredCameraPerpedicularDistanceFromProjectionPlane(ProjectionHits viewProjectionEdgeHits, float halfFovRad)
	{
		float num = viewProjectionEdgeHits.Max - viewProjectionEdgeHits.Min;
		return num / 2f / Mathf.Tan(halfFovRad);
	}

	private ProjectionHits ViewProjectionEdgeHits(IEnumerable<Vector3> targetsRotatedToCameraIdentity, ProjectionEdgeHits alongAxis, float projectionPlaneZ, float halfFovRad)
	{
		float[] source = targetsRotatedToCameraIdentity.SelectMany((Vector3 target) => TargetProjectionHits(target, alongAxis, projectionPlaneZ, halfFovRad)).ToArray();
		return new ProjectionHits(source.Max(), source.Min());
	}

	private float[] TargetProjectionHits(Vector3 target, ProjectionEdgeHits alongAxis, float projectionPlaneDistance, float halfFovRad)
	{
		float num = projectionPlaneDistance - target.z;
		float num2 = Mathf.Tan(halfFovRad) * num;
		if (alongAxis == ProjectionEdgeHits.LEFT_RIGHT)
		{
			return new float[2]
			{
				target.x + num2,
				target.x - num2
			};
		}
		return new float[2]
		{
			target.y + num2,
			target.y - num2
		};
	}
}
