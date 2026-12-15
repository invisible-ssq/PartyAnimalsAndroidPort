using DG.Tweening;
using DG.Tweening.Core.Easing;
using MeshSlowMotion;
using UnityEngine;

namespace Recreate.Scripts.Core.Managers;

public class HeoSlowMotionManager : SingletonMonoBehaviour<HeoSlowMotionManager>
{
	public enum Style
	{
		Faint,
		EndGame
	}

	[Header("Online Game Slow Motion Settings")]
	public Ease faintEaseType = Ease.InOutCubic;

	public AnimationCurve faintCurve;

	public Ease endGameEaseType = Ease.InOutCubic;

	public AnimationCurve endGameCurve;

	[Range(1f, 100f)]
	public int maxSlowTimes = 50;

	[Range(1f, 100f)]
	public int minSlowTimes = 10;

	[Header("Local Game Slow Motion Settings")]
	public Ease faintEaseTypeLocalGame = Ease.InOutCubic;

	public AnimationCurve faintCurveLocalGame;

	public Ease endGameEaseTypeLocalGame = Ease.InOutCubic;

	public AnimationCurve endGameCurveLocalGame;

	[Range(1f, 50f)]
	public int maxSlowTimesLocalGame = 50;

	[Range(1f, 50f)]
	public int minSlowTimesLocalGame = 10;

	[Header("General Slow Motion Settings")]
	public Ease slowRateEaseType = Ease.InOutCubic;

	public int maxFaintSlowDuration = 7;

	public int minFaintSlowDuration = 3;

	public int endGameDuration = 5;

	public int endGameTargetSlowTimes = 5;

	private Ease m_CurEaseType;

	private AnimationCurve m_CurCurve;

	private int m_CurMaxSlowTime;

	private int m_CurMinSlowTime;

	private SlowMotionManager m_Manager;

	private float m_LastDizzyForDisplay;

	public bool isSlowMotion => m_Manager != null && m_Manager.isSlowMotion;

	public float slowMotionSpeed
	{
		get
		{
			if (isSlowMotion)
			{
				return m_Manager.step;
			}
			return 1f;
		}
	}

	public bool isJustSwitched => m_Manager.isJustSwitched;

	public float smPlayCount => m_Manager.smPlayCount;

	public int playIdx => m_Manager.playIdx;

	public float percent => m_Manager.percent;

	public void RequestSlowMotion(Style style, bool usingTimeScale, float duration)
	{
		if (isSlowMotion)
		{
			Debug.LogWarningFormat("[HeoSlowMotionManager] RequestSlowMotion failed: slow motion is still in progress");
			return;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState != GameStateManager.RoundState.Fighting)
		{
			Debug.LogWarningFormat("[HeoSlowMotionManager] RequestSlowMotion failed: round has ended");
			if (SingletonMonoBehaviour<SoundManager>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.ShowSlowMotionSnapshot(show: false);
			}
			return;
		}
		Debug.LogFormat("[HeoSlowMotionManager] RequestSlowMotion, style = {0}, usingTimeScale = {1}, duration = {2}", style, usingTimeScale, duration);
		switch (style)
		{
		case Style.Faint:
		{
			m_CurEaseType = (usingTimeScale ? faintEaseTypeLocalGame : faintEaseType);
			m_CurCurve = (usingTimeScale ? faintCurveLocalGame : faintCurve);
			if (duration < (float)minFaintSlowDuration)
			{
				Debug.LogErrorFormat("[HeoSlowMotionManager], slow duration {0} is too small, clamp to {1}", duration, minFaintSlowDuration);
				duration = minFaintSlowDuration;
			}
			if (duration > (float)maxFaintSlowDuration)
			{
				Debug.LogErrorFormat("[HeoSlowMotionManager], slow duration {0} is too large, clamp to {1}", duration, maxFaintSlowDuration);
				duration = maxFaintSlowDuration;
			}
			m_CurMaxSlowTime = (usingTimeScale ? maxSlowTimesLocalGame : maxSlowTimes);
			m_CurMinSlowTime = (usingTimeScale ? minSlowTimesLocalGame : minSlowTimes);
			float num = maxFaintSlowDuration - minFaintSlowDuration;
			float num2 = (float)(minSlowTimes + maxSlowTimes) / 2f;
			if (num != 0f)
			{
				float num3 = EaseManager.Evaluate(slowRateEaseType, null, (duration - (float)minFaintSlowDuration) / num, 1f, 0f, 0f);
				num2 = num3 * (float)(m_CurMaxSlowTime - m_CurMinSlowTime) + (float)m_CurMinSlowTime;
			}
			m_Manager.RequestSlowMotion(Evaluate, usingTimeScale, duration, 1f / num2);
			break;
		}
		case Style.EndGame:
			m_CurEaseType = (usingTimeScale ? endGameEaseTypeLocalGame : endGameEaseType);
			m_CurCurve = (usingTimeScale ? endGameCurveLocalGame : endGameCurve);
			m_Manager.RequestSlowMotion(Evaluate, usingTimeScale, endGameDuration, 1f / (float)endGameTargetSlowTimes, shouldBackToNormal: false);
			break;
		default:
			Debug.LogErrorFormat("[HeoSlowMotionManager] unknown slow motion type");
			break;
		}
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.ShowSlowMotionSnapshotDelay(show: false, duration);
		}
	}

	public void StopSlowMotion()
	{
		m_Manager.AbortSlowMotion();
	}

	private void Start()
	{
		if (SlowMotionManager.Singleton == null)
		{
			Debug.LogErrorFormat("[HeoSlowMotionManager] dependency is not satisfied, need SlowMotionManager");
			Object.Destroy(this);
		}
		else
		{
			m_Manager = SlowMotionManager.Singleton;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		StopSlowMotion();
		if (SingletonMonoBehaviour<SoundManager>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.ShowSlowMotionSnapshot(show: false);
		}
	}

	private float Evaluate(float key)
	{
		if (m_CurCurve == null || m_CurCurve.length < 2)
		{
			return EaseManager.Evaluate(m_CurEaseType, null, key, 1f, 0f, 0f);
		}
		return m_CurCurve.Evaluate(key);
	}
}
