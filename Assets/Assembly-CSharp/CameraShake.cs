using System.Collections;
using Character;
using UnityEngine;

public class CameraShake : MonoBehaviour, MainController.ICameraShakeCallback, CamTargetManager.ICamTargetChangeCallBacks, GameStateManager.IGamePhaseChangeCallBacks
{
	public bool CanCameraShake = true;

	public float ReplaySpeed = 1f;

	public MainController TempMainController;

	private MainController m_SelfMainController;

	private bool m_justChangeToFocusAnotherCharacter = false;

	private float justChangeToFocusAnotherCharacterCDTime;

	private MainController m_mainController;

	private WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();

	public bool isFocusedCharConscious = true;

	private float _dizzy;

	private float _health;

	private float damageBasedOnHealthAndDizzy;

	private bool isPerlinShaking = false;

	private Vector3 perlinCamLocalPos;

	private Vector3 perlinCamSpringForce;

	private Vector3 perlinCamLocalVelocity;

	public float perlinSpringK = 15f;

	public float perlinCameraMass = 1f;

	public float perlinSpringEnergyFalloff = 0.9f;

	private float[] hitLevelToIntensity = new float[4] { 2f, 4f, 6f, 8f };

	private Vector3 physicalCameraVelocity;

	private Vector3 physicalCamSpringForce;

	private float physicalSpringK = 3f;

	private float physicalCamMass = 1f;

	private float physicalSpringEnergyFalloff = 0.74f;

	private float camImpulseScale = 0.8f;

	private Vector3 lastHipVelocity;

	private Vector3 currentHipVelocity;

	private Rigidbody[] rigidbodies;

	private Vector3 lastBodyMomentum;

	private Vector3[] currentPositions;

	private Vector3[] lastPositions;

	private Vector3 currentBodyMomentumByTransform;

	private Vector3 lastBodyMomentumByTransform;

	private Vector3 physicalCamLocalPos;

	public CameraItem cameraItem { get; set; }

	public MainController selfMainController
	{
		get
		{
			return m_SelfMainController;
		}
		set
		{
			if (m_SelfMainController != value)
			{
				m_SelfMainController = value;
				mainController = m_SelfMainController;
			}
		}
	}

	private bool justChangedToFocusAnotherCharacter
	{
		get
		{
			return m_justChangeToFocusAnotherCharacter;
		}
		set
		{
			if (m_justChangeToFocusAnotherCharacter != value)
			{
				if (value)
				{
					DisableShakeOnMainCharacterChanged();
				}
				m_justChangeToFocusAnotherCharacter = value;
			}
		}
	}

	public MainController mainController
	{
		get
		{
			return m_mainController;
		}
		set
		{
			if (m_mainController != value)
			{
				if (m_mainController != null)
				{
					m_mainController.RemoveCameraShakeCallback(this);
				}
				if (value != null)
				{
					value.AddCameraShakeCallback(this);
				}
				m_mainController = value;
				OnMainCharacterChanged(value);
				justChangedToFocusAnotherCharacter = true;
			}
		}
	}

	private float dizzy
	{
		set
		{
			if (_dizzy != value)
			{
				float b = _dizzy - value;
				damageBasedOnHealthAndDizzy = Mathf.Max(damageBasedOnHealthAndDizzy, b);
				_dizzy = value;
			}
		}
	}

	private float health
	{
		set
		{
			if (_health != value)
			{
				float b = (_health - value) * 0.05f * 4f;
				damageBasedOnHealthAndDizzy = Mathf.Max(damageBasedOnHealthAndDizzy, b);
				_health = value;
			}
		}
	}

	private void DisableShakeOnMainCharacterChanged()
	{
		if (justChangeToFocusAnotherCharacterCDTime > 0f)
		{
			justChangeToFocusAnotherCharacterCDTime += 0.1f;
		}
		else
		{
			StartCoroutine(justChangeToFocusAnotherCharacterCD());
		}
	}

	private IEnumerator justChangeToFocusAnotherCharacterCD()
	{
		justChangeToFocusAnotherCharacterCDTime += 0.1f;
		while (justChangeToFocusAnotherCharacterCDTime > 0f)
		{
			justChangeToFocusAnotherCharacterCDTime -= Time.fixedDeltaTime;
			yield return waitForFixedUpdate;
		}
		justChangedToFocusAnotherCharacter = false;
	}

	private void OnMainCharacterChanged(MainController _mainController)
	{
		if (!(_mainController == null))
		{
			rigidbodies = new Rigidbody[_mainController.rigidbodies.Count];
			_mainController.rigidbodies.CopyTo(rigidbodies);
			lastPositions = new Vector3[rigidbodies.Length];
			currentPositions = new Vector3[rigidbodies.Length];
			for (int i = 0; i < lastPositions.Length; i++)
			{
				lastPositions[i] = rigidbodies[i].transform.position;
			}
		}
	}

	public void ShakeWhileExplosion()
	{
	}

	private void ShakeWhileBeingHit(float damage)
	{
		if (!justChangedToFocusAnotherCharacter)
		{
			damage = Mathf.Clamp(damage, 5f, 50f);
			float num = 0.133333f * damage + 1.33333f;
			if (isPerlinShaking)
			{
				perlinCamLocalVelocity += perlinCamLocalVelocity.normalized * 2f * num;
			}
			else
			{
				StartCoroutine(ShakeCameraByPerlinCoroutine(num));
			}
		}
	}

	private void ShakeWhileHit(int level)
	{
		if (!justChangedToFocusAnotherCharacter)
		{
			float num = hitLevelToIntensity[level];
			if (isPerlinShaking)
			{
				perlinCamLocalVelocity += perlinCamLocalVelocity.normalized * 2f * num;
			}
			else
			{
				StartCoroutine(ShakeCameraByPerlinCoroutine(num));
			}
		}
	}

	private IEnumerator ShakeCameraByPerlinCoroutine(float intensity)
	{
		isPerlinShaking = true;
		perlinCamLocalPos = Vector3.up * 0.1f * intensity;
		perlinCamLocalVelocity = Vector3.right * 2f * intensity;
		while (perlinCamLocalVelocity.magnitude > 0.01f)
		{
			perlinCamLocalPos += perlinCamLocalVelocity * Time.fixedDeltaTime;
			perlinCamSpringForce = (0f - perlinSpringK) * perlinCamLocalPos;
			perlinCamLocalVelocity = (perlinCamLocalVelocity + perlinCamSpringForce / perlinCameraMass) * perlinSpringEnergyFalloff;
			yield return waitForFixedUpdate;
		}
		isPerlinShaking = false;
		perlinCamLocalPos = Vector3.zero;
	}

	private void AddImpulseToCam(Vector3 intialForce)
	{
		physicalCameraVelocity += intialForce / physicalCamMass;
	}

	private void Start()
	{
		if (TempMainController != null)
		{
			mainController = TempMainController;
			return;
		}
		cameraItem.camTargetManager.AddCamCallbacks(this);
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.Ongoing)
		{
			base.enabled = false;
		}
	}

	private void OnDestroy()
	{
		if (cameraItem != null && cameraItem.camTargetManager != null)
		{
			cameraItem.camTargetManager.RemoveCamCallback(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	void MainController.ICameraShakeCallback.ShakeCamera(int level)
	{
		ShakeWhileHit(level);
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState >= GameStateManager.GameState.Ongoing && gameState < GameStateManager.GameState.Ending)
		{
			base.enabled = true;
		}
		else
		{
			base.enabled = false;
		}
	}

	public void OnIsObservingChange(bool isObserving)
	{
		if (!isObserving)
		{
			mainController = selfMainController;
		}
	}

	public void OnObserveTargetChange(MainController newTarget)
	{
		mainController = newTarget;
	}
}
