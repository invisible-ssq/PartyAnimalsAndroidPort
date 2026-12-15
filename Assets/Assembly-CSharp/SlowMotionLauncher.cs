using System.Collections;
using Character;
using Recreate.Scripts.Core.Managers;
using Replay;
using Ui;
using UnityEngine;

public class SlowMotionLauncher : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks, GreenBehaviour.IGreenBehaviour
{
	private int m_KCheckFrameCount = 5;

	private float m_CharacterVelocityToRequestSlowMotion = 5f;

	private float m_CharacterDistanceToGroundThreshold = 0.5f;

	private bool m_IsChecking = false;

	private int m_CheckingCurrentFrameCount = 0;

	private bool m_IsVelocitySatisfied = false;

	private bool m_IsDistanceSatisfied = false;

	private float m_LastDizzyForDisplay;

	private float m_RecoverTime = 0f;

	private float m_SlowDelayTime = 0.5f;

	private void Start()
	{
		if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton == null)
		{
			Debug.LogWarningFormat("[SlowMotionLauncher] No HeoSlowMotionManager");
			Object.Destroy(this);
		}
		else
		{
			GreenBehaviour.AddIGreenBehaviour(this);
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
			m_SlowDelayTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("SlowDelayTime", 0.5f);
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		GameStateManager singleton = SingletonMonoBehaviour<GameStateManager>.singleton;
		if ((object)singleton == null || singleton.currentGameState != GameStateManager.GameState.Ongoing || SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion)
		{
			return;
		}
		ReplayManager singleton2 = SingletonMonoBehaviour<ReplayManager>.singleton;
		if ((object)singleton2 != null && singleton2.isReplaying)
		{
			return;
		}
		CharacterListManager singleton3 = SingletonMonoBehaviour<CharacterListManager>.singleton;
		if ((object)singleton3 == null || singleton3.allControlledCharacters.Count != 1 || !SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0].isInGame)
		{
			return;
		}
		BaseGameController singleton4 = SingletonMonoBehaviour<BaseGameController>.singleton;
		if ((object)singleton4 != null && singleton4.gameTimeCountingDown < 10f)
		{
			return;
		}
		if (m_IsChecking)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0];
			if (!m_IsVelocitySatisfied && mainController.characterVelocity.magnitude >= m_CharacterVelocityToRequestSlowMotion)
			{
				m_IsVelocitySatisfied = true;
			}
			if (!m_IsDistanceSatisfied)
			{
				bool flag = false;
				bool flag2 = false;
				if (Physics.Raycast(mainController.rigidbodyLegL2Transform.position, Vector3.down, out var hitInfo, 1 << LayerMask.NameToLayer("Default")))
				{
					if (hitInfo.distance >= m_CharacterDistanceToGroundThreshold)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
				if (Physics.Raycast(mainController.rigidbodyLegR2Transform.position, Vector3.down, out hitInfo, 1 << LayerMask.NameToLayer("Default")))
				{
					if (hitInfo.distance >= m_CharacterDistanceToGroundThreshold)
					{
						flag2 = true;
					}
				}
				else
				{
					flag2 = true;
				}
				if (flag && flag2)
				{
					m_IsDistanceSatisfied = true;
				}
			}
			m_CheckingCurrentFrameCount++;
			if (m_CheckingCurrentFrameCount >= m_KCheckFrameCount)
			{
				ResetCheckingState();
			}
			if (m_IsVelocitySatisfied || m_IsDistanceSatisfied)
			{
				ResetCheckingState();
				if (SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.ShowSlowMotionSnapshot(show: true);
				}
				Debug.LogFormat("[SlowMotionLauncher] RequestSlowMotion Style:Faint, isLocalGame:{0}, m_RecoverTime: {1}", !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected, m_RecoverTime);
				SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.RequestSlowMotion(HeoSlowMotionManager.Style.Faint, !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected, m_RecoverTime);
			}
			return;
		}
		MainController mainController2 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0];
		if (mainController2.dizzyForDisplay <= 0 && m_LastDizzyForDisplay > 0f)
		{
			m_IsChecking = true;
			float num = (float)mainController2.dizzyForDisplay * 0.1f;
			if (num >= -1f)
			{
				m_RecoverTime = (1f - num) / 0.32f;
			}
			else
			{
				m_RecoverTime = 6.25f + (num + 4f) * 0.1f;
			}
		}
		m_LastDizzyForDisplay = mainController2.dizzyForDisplay;
	}

	private void ResetCheckingState()
	{
		m_IsChecking = false;
		m_CheckingCurrentFrameCount = 0;
		m_IsVelocitySatisfied = false;
		m_IsDistanceSatisfied = false;
	}

	private IEnumerator RequestGameEndSlowMotionDelay()
	{
		yield return new WaitForSecondsRealtime(m_SlowDelayTime);
		Debug.LogFormat("[SlowMotionLauncher] RequestSlowMotion Style:EndGame, isLocalGame:{0}", !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected);
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.ShowSlowMotionSnapshot(show: true);
		}
		SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.RequestSlowMotion(HeoSlowMotionManager.Style.EndGame, !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected, 5f);
	}

	private IEnumerator StopSlowMotionDelay()
	{
		yield return new WaitForSecondsRealtime(SingletonMonoBehaviour<UiAnimationConfig>.singleton.showScoreboardDelay + SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundInTweenTime);
		Debug.LogFormat("[SlowMotionLauncher] StopSlowMotion");
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.ShowSlowMotionSnapshot(show: false);
		}
		SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.StopSlowMotion();
	}

	public void OnDestroy()
	{
		if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton != null)
		{
			SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.StopSlowMotion();
		}
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.ShowSlowMotionSnapshot(show: false);
		}
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		switch (gameState)
		{
		case GameStateManager.GameState.WinnerGenerated:
			StartCoroutine(RequestGameEndSlowMotionDelay());
			break;
		case GameStateManager.GameState.Ending:
			if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion)
			{
				StartCoroutine(StopSlowMotionDelay());
			}
			break;
		}
	}
}
