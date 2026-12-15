using Ui;
using UnityEngine;

public class DontDestroyRoot : MonoBehaviour
{
	private CursorController m_CursorController;

	private MarkPointForDebug m_MarkPointForDebug;

	private AutoCloseConsoleWindow m_AutoCloseConsoleWindow;

	private SlowFixedUpdateDetect m_SlowFixedUpdateDetect;

	private GraphyLauncher m_GraphyLauncher;

	public HotkeyManager hotkeyManager;

	public GamerInfoManager gamerInfoManager;

	public CoroutineManager coroutineManager;

	public SoundManager soundManager;

	public PlayStatistics playStatistics;

	public GreenPhysicsAndBehaviourManager greenPhysicsAndBehaviourManager;

	public BoneTransUpdater boneTransUpdater;

	private void Awake()
	{
		m_CursorController = new CursorController();
		m_MarkPointForDebug = new MarkPointForDebug();
		m_AutoCloseConsoleWindow = new AutoCloseConsoleWindow();
		m_SlowFixedUpdateDetect = new SlowFixedUpdateDetect();
		if (!ServerHelper.IsHeadlessMode())
		{
			m_GraphyLauncher = new GraphyLauncher();
		}
	}

	private void Update()
	{
		AutoCreateSingleton<UiRootController>.singleton.UpdateLogic();
		SingletonMonoBehaviour<LoadingScene>.singleton.UpdateLogic();
		if (SingletonMonoBehaviour<FullScreenTransition>.singleton != null)
		{
			SingletonMonoBehaviour<FullScreenTransition>.singleton.UpdateLogic();
		}
		m_SlowFixedUpdateDetect.Update();
		m_GraphyLauncher?.Update();
		if (hotkeyManager != null)
		{
			hotkeyManager.UpdateLogic();
		}
		if (gamerInfoManager != null)
		{
			gamerInfoManager.UpdateLogic();
		}
		if (coroutineManager != null)
		{
			coroutineManager.UpdateLogic();
		}
		m_CursorController?.UpdateLogic();
		if (soundManager != null)
		{
			soundManager.UpdateLogic();
		}
		m_AutoCloseConsoleWindow?.UpdateLogic();
		if (playStatistics != null)
		{
			playStatistics.UpdateLogic();
		}
		m_MarkPointForDebug?.UpdateLogic();
	}

	private void FixedUpdate()
	{
		m_SlowFixedUpdateDetect.FixedUpdate();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			greenPhysicsAndBehaviourManager.fixedUpdateManual = true;
			AutoCreateSingleton<SkinTransformUpdaterManager>.singleton.FixedUpdateClientLogic();
			greenPhysicsAndBehaviourManager.FixedUpdateLogic();
			boneTransUpdater.CalculateBoneTransformsOnServer();
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			greenPhysicsAndBehaviourManager.fixedUpdateManual = true;
			AutoCreateSingleton<DetachedTransNetworkEntityManager>.singleton.FixedUpdateClientLogic();
			boneTransUpdater.CalculateMiddleBoneTransformsOnClient();
			AutoCreateSingleton<SkinTransformUpdaterManager>.singleton.FixedUpdateClientLogic();
			AutoCreateSingleton<RigidbodyFollowSkeletonManager>.singleton.FixedUpdateClientLogic();
			greenPhysicsAndBehaviourManager.FixedUpdateLogic();
			SingletonMonoBehaviour<MotionSmootherManager>.singleton.FixedUpdateLogic();
		}
		else
		{
			greenPhysicsAndBehaviourManager.fixedUpdateManual = true;
			greenPhysicsAndBehaviourManager.FixedUpdateLogic();
			boneTransUpdater.CalculateBoneAndMiddleBoneTransformsInLocalGame();
			AutoCreateSingleton<SkinTransformUpdaterManager>.singleton.FixedUpdateClientLogic();
			SingletonMonoBehaviour<MotionSmootherManager>.singleton.FixedUpdateLogic();
		}
	}
}
