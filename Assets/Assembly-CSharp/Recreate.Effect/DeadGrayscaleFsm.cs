using Replay;
using UnityEngine;

namespace Recreate.Effect;

public class DeadGrayscaleFsm
{
	private abstract class DeadGrayscaleState
	{
		protected CameraGreyController CameraGreyController;

		protected DeadGrayscaleState(CameraGreyController cameraGreyController)
		{
			CameraGreyController = cameraGreyController;
		}

		public abstract void OnEnter();

		public virtual void Update()
		{
		}
	}

	private class ReplayState : DeadGrayscaleState
	{
		public ReplayState(CameraGreyController cameraGreyController)
			: base(cameraGreyController)
		{
		}

		public override void OnEnter()
		{
			if (CameraGreyController != null)
			{
				CameraGreyController.Enable(_enabled: false);
			}
		}
	}

	private class DeadState : DeadGrayscaleState
	{
		private const float m_InterpSpeed = 3f;

		private float m_InitialGrayscaleBlend;

		private float m_GrayscaleInterpTime;

		public DeadState(CameraGreyController cameraGreyController)
			: base(cameraGreyController)
		{
		}

		public override void OnEnter()
		{
			if (CameraGreyController != null)
			{
				CameraGreyController.Enable(_enabled: true);
				m_InitialGrayscaleBlend = CameraGreyController.currentBlendRatio;
				m_GrayscaleInterpTime = 0f;
			}
		}

		public override void Update()
		{
			if (CameraGreyController != null)
			{
				m_GrayscaleInterpTime += Time.deltaTime * 3f;
				m_GrayscaleInterpTime = Mathf.Clamp01(m_GrayscaleInterpTime);
				CameraGreyController.currentBlendRatio = Mathf.Lerp(m_InitialGrayscaleBlend, 1f, m_GrayscaleInterpTime);
			}
		}
	}

	private class AliveState : DeadGrayscaleState
	{
		private const float m_InterpSpeed = 3f;

		private float m_InitialGrayscaleBlend;

		private float m_GrayscaleInterpTime;

		public AliveState(CameraGreyController cameraGreyController)
			: base(cameraGreyController)
		{
		}

		public override void OnEnter()
		{
			if (CameraGreyController != null)
			{
				CameraGreyController.Enable(_enabled: true);
				m_InitialGrayscaleBlend = CameraGreyController.currentBlendRatio;
				m_GrayscaleInterpTime = 0f;
			}
		}

		public override void Update()
		{
			if (CameraGreyController != null)
			{
				m_GrayscaleInterpTime += Time.deltaTime * 3f;
				m_GrayscaleInterpTime = Mathf.Clamp01(m_GrayscaleInterpTime);
				CameraGreyController.currentBlendRatio = Mathf.Lerp(m_InitialGrayscaleBlend, 0f, m_GrayscaleInterpTime);
				if (m_GrayscaleInterpTime >= 1f)
				{
					CameraGreyController.Enable(_enabled: false);
				}
			}
		}
	}

	private DeadGrayscaleState _deadGrayscaleState;

	private ReplayState m_ReplayState;

	private DeadState m_DeadState;

	private AliveState m_AliveState;

	private CamTargetManager m_CamTargetManager;

	private DeadGrayscaleState currentState
	{
		get
		{
			return _deadGrayscaleState;
		}
		set
		{
			if (_deadGrayscaleState != value)
			{
				_deadGrayscaleState = value;
				_deadGrayscaleState.OnEnter();
			}
		}
	}

	public DeadGrayscaleFsm(CameraGreyController cameraGreyController)
	{
		m_ReplayState = new ReplayState(cameraGreyController);
		m_DeadState = new DeadState(cameraGreyController);
		m_AliveState = new AliveState(cameraGreyController);
		currentState = m_AliveState;
	}

	public void Update(bool isDead)
	{
		bool flag = SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated;
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying && !SingletonMonoBehaviour<ReplayManager>.singleton.isStartVideoInProgress && !SingletonMonoBehaviour<ReplayManager>.singleton.isEndVideoInProgress)
		{
			currentState = m_ReplayState;
		}
		else if (!isDead || flag)
		{
			currentState = m_AliveState;
		}
		else
		{
			if (m_CamTargetManager == null && SingletonMonoBehaviour<CameraManager>.singleton != null && SingletonMonoBehaviour<CameraManager>.singleton.allCameras.Count > 0)
			{
				m_CamTargetManager = SingletonMonoBehaviour<CameraManager>.singleton.allCameras[0].camTargetManager;
			}
			if (m_CamTargetManager != null)
			{
				if (m_CamTargetManager.isLookingSelf && isDead)
				{
					currentState = m_DeadState;
				}
				else
				{
					currentState = m_AliveState;
				}
			}
		}
		currentState.Update();
	}
}
