using Character;
using UnityEngine;

namespace Suyi.Prototype;

[RequireComponent(typeof(Rigidbody))]
public class LogController : PropGrabMonitor, GameStateManager.IGamePhaseChangeCallBacks, CharacterListManager.ICharacterCallbacks, GreenBehaviour.IGreenBehaviour
{
	public Vector3 StartRotationVelocity = new Vector3(0f, 0f, 0f);

	public Vector3 MovementVelocity;

	public Vector3 MaxRotationVelocity;

	public AnimationCurve RotationVelocityCurve;

	public float ReachMaxRotationSpeedDuration = 120f;

	public float MaxMovementDuration = 120f;

	[Range(1f, 10f)]
	public float CharacterDizzyRecoverySpeed = 1.3f;

	private float m_MovementTimer;

	private Vector3 m_CurrentRotationVelocity;

	private Rigidbody m_Rb;

	private bool m_StartUpdating;

	private void Awake()
	{
		m_Rb = GetComponent<Rigidbody>();
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			base.enabled = false;
		}
		m_MovementTimer = 0f;
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Ending)
		{
			m_CurrentRotationVelocity = StartRotationVelocity;
			m_StartUpdating = false;
		}
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			m_CurrentRotationVelocity = StartRotationVelocity;
			m_MovementTimer = 0f;
			m_StartUpdating = true;
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	public void OnCharacterAdded(MainController mainController)
	{
		mainController.SetDizzyRecoverSpeed(CharacterDizzyRecoverySpeed);
	}

	public void OnCharacterRemoved(MainController mainController)
	{
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	protected override void OnCharacterGrab(MainController mainController)
	{
		base.OnCharacterGrab(mainController);
		mainController.PowerConsumptionSpeedMultiByEnvir = 0.5f;
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		base.OnCharacterUngrab(mainController);
		mainController.PowerConsumptionSpeedMultiByEnvir = 1f;
	}

	public void GreenFixedUpdate()
	{
		if (m_StartUpdating)
		{
			m_CurrentRotationVelocity = MaxRotationVelocity * RotationVelocityCurve.Evaluate(m_MovementTimer / ReachMaxRotationSpeedDuration);
			Quaternion quaternion = Quaternion.Euler(m_CurrentRotationVelocity * GreenUtility.DeltaTime);
			m_Rb.MoveRotation(m_Rb.rotation * quaternion);
			if (m_MovementTimer <= MaxMovementDuration)
			{
				m_MovementTimer += GreenUtility.DeltaTime;
				Vector3 vector = MovementVelocity * GreenUtility.DeltaTime;
				m_Rb.MovePosition(base.transform.position + vector);
			}
		}
	}
}
