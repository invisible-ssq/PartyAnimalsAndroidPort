using Character;
using Replay;
using UnityEngine;

public class VisualEffectController : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks, MainController.IHealthForDisplayChangedCallbacks
{
	public PostProcessingController _ppController;

	public bool enableDeathEffect = true;

	private MainController m_MainController;

	private bool m_IsInDeathEffect = false;

	private float m_DeathEffectBeginTime = float.MaxValue;

	public MainController mainController
	{
		get
		{
			return m_MainController;
		}
		set
		{
			if (m_MainController != value)
			{
				if (m_MainController != null)
				{
					m_MainController.RemoveHealthForDisplayChangedCallback(this);
				}
				m_MainController = value;
				if (m_MainController != null)
				{
					m_MainController.AddHealthForDisplayChangedCallbacks(this);
				}
			}
		}
	}

	private PostProcessingController ppController
	{
		get
		{
			if (_ppController == null)
			{
				_ppController = GetComponent<PostProcessingController>();
			}
			return _ppController;
		}
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
	}

	private void Update()
	{
		if (m_IsInDeathEffect && Time.realtimeSinceStartup - m_DeathEffectBeginTime > 2f)
		{
			TriggerEnergeticEffect();
			m_IsInDeathEffect = false;
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		mainController = null;
	}

	public void AdjustScreenEffect(int health)
	{
		ReplayManagerNetworkEntity replayManagerEntity = ReplayManagerNetworkEntity.GetReplayManagerEntity();
		if (replayManagerEntity != null && replayManagerEntity.isServerReplayingOrLocalReplaying)
		{
			return;
		}
		if (health > 0)
		{
			if (health > 50)
			{
				if (health > 80)
				{
					ppController.EnergeticEffect();
				}
			}
			else
			{
				float percentage = Mathf.Clamp01((float)(50 - health) / 50f);
				ppController.CrimsonEffect(percentage);
			}
		}
		else
		{
			if (enableDeathEffect)
			{
				m_IsInDeathEffect = true;
				m_DeathEffectBeginTime = Time.realtimeSinceStartup;
				ppController.DeathEffect();
			}
			enableDeathEffect = true;
		}
	}

	public void TriggerEnergeticEffect()
	{
		ppController.EnergeticEffect();
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ongoing && mainController != null && !mainController.readyToPlay)
		{
			enableDeathEffect = false;
		}
	}

	void MainController.IHealthForDisplayChangedCallbacks.OnHealthForDisplayChanged(int healthForDisplay)
	{
		AdjustScreenEffect(healthForDisplay);
	}
}
