using Recreate.Scenes.Maps._002_RedOctober.ResourceData.Ocean.Scripts;
using UnityEngine;

[ExecuteInEditMode]
public class OceanShaderManager : MonoBehaviour, OceanHeightController.IOceanHeightChangedCallbacks, GameControllerUtility.IOceanHeightControllerGeneratedCallbacks, GameStateManager.IGamePhaseChangeCallBacks
{
	public bool manualControlHeight = false;

	[Header("Surface Performance")]
	public float maxTessValue = 32f;

	public float minTessDist = 10f;

	public float maxTessDist = 80f;

	private OceanSmHelper m_SmHelper;

	private float m_Currentheight = 0f;

	[SerializeField]
	private float _currentphase = 0f;

	public float m_time = 1f;

	public AnimationCurve m_heightAnimationCurve;

	private float cd = 0f;

	[Header("Bridge Particles")]
	public ParticleSystem _leftBridgeParticle;

	public ParticleSystem _rightBridgeParticle;

	public float _startEmissionHeight = 5f;

	public float _endEmissionHeight = 14f;

	public AnimationCurve _emissionRateCurve;

	public AnimationCurve _vertMovementCurve;

	public AnimationCurve _xMovementCurve;

	public AnimationCurve _zMovementCurve;

	private bool _bridgeParticlePlay;

	private bool _isGaming;

	private OceanMaterialSetter[] m_OceanMaterialSetters;

	private static readonly int BaseHeightValue = Shader.PropertyToID("_BaseHeightValue");

	private static readonly int DeltaTime = Shader.PropertyToID("_DeltaTime");

	private static readonly int CurrentTime = Shader.PropertyToID("_CurrentTime");

	private static readonly int TimeScale = Shader.PropertyToID("_TimeScale");

	private OceanHeightController cachedOHC;

	public float Currentheight
	{
		get
		{
			return m_Currentheight;
		}
		set
		{
			if (m_Currentheight != value)
			{
				m_Currentheight = value;
			}
		}
	}

	private void Start()
	{
		m_SmHelper = new OceanSmHelper();
		m_OceanMaterialSetters = GetComponentsInChildren<OceanMaterialSetter>();
		OceanMaterialSetter[] oceanMaterialSetters = m_OceanMaterialSetters;
		foreach (OceanMaterialSetter oceanMaterialSetter in oceanMaterialSetters)
		{
			oceanMaterialSetter.UpdateTessellation(minTessDist, maxTessDist, maxTessValue);
		}
		if (_leftBridgeParticle != null)
		{
			_leftBridgeParticle.Stop();
		}
		if (_rightBridgeParticle != null)
		{
			_rightBridgeParticle.Stop();
		}
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			cachedOHC = SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController;
		}
		if (cachedOHC == null)
		{
			if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
			{
				SingletonMonoBehaviour<GameControllerUtility>.singleton.AddOceanHeightControllerGeneratedCallback(this);
			}
		}
		else
		{
			cachedOHC.AddOceanHeightChangeCallback(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
	}

	private void Update()
	{
		Shader.SetGlobalFloat(BaseHeightValue, Currentheight);
		OceanMaterialSetter[] oceanMaterialSetters = m_OceanMaterialSetters;
		foreach (OceanMaterialSetter oceanMaterialSetter in oceanMaterialSetters)
		{
			oceanMaterialSetter.UpdateTessellation(minTessDist, maxTessDist, maxTessValue);
		}
		if (Application.isPlaying)
		{
			m_SmHelper.MyUpdate();
			Shader.SetGlobalFloat(DeltaTime, m_SmHelper.smDeltaTime);
			Shader.SetGlobalFloat(CurrentTime, m_SmHelper.smTime);
		}
		else
		{
			Shader.SetGlobalFloat(DeltaTime, Time.deltaTime);
			Shader.SetGlobalFloat(CurrentTime, Time.time);
		}
		if (!(_leftBridgeParticle != null) || !(_rightBridgeParticle != null) || !_isGaming)
		{
			return;
		}
		if (Currentheight >= _startEmissionHeight && Currentheight <= _endEmissionHeight)
		{
			if (!_leftBridgeParticle.isPlaying)
			{
				_leftBridgeParticle.Play();
			}
			if (!_rightBridgeParticle.isPlaying)
			{
				_rightBridgeParticle.Play();
			}
		}
		_currentphase = (Currentheight - _startEmissionHeight) / (_endEmissionHeight - _startEmissionHeight);
		float y = _vertMovementCurve.Evaluate(_currentphase);
		float num = _xMovementCurve.Evaluate(_currentphase);
		float z = _zMovementCurve.Evaluate(_currentphase);
		_leftBridgeParticle.transform.position = new Vector3(num, y, z);
		_rightBridgeParticle.transform.position = new Vector3(0f - num, y, z);
		ParticleSystem.EmissionModule emission = _leftBridgeParticle.emission;
		emission.rateOverTime = _emissionRateCurve.Evaluate(_currentphase);
		emission = _rightBridgeParticle.emission;
		emission.rateOverTime = _emissionRateCurve.Evaluate(_currentphase);
		if (Currentheight >= _endEmissionHeight)
		{
			if (_leftBridgeParticle.isPlaying)
			{
				_leftBridgeParticle.Stop();
			}
			if (_rightBridgeParticle.isPlaying)
			{
				_rightBridgeParticle.Stop();
			}
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveOceanHeightControllerGeneratedCallback(this);
		}
		if (cachedOHC != null)
		{
			cachedOHC.RemoveOceanHeightChangeCallback(this);
		}
	}

	void OceanHeightController.IOceanHeightChangedCallbacks.OnOceanHeightChanged(float height)
	{
		Currentheight = height;
	}

	void GameControllerUtility.IOceanHeightControllerGeneratedCallbacks.OnOceanHeightControllerGenerated(OceanHeightController oceanHeightController)
	{
		cachedOHC = oceanHeightController;
		oceanHeightController.AddOceanHeightChangeCallback(this);
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			_isGaming = true;
		}
		if (roundState == GameStateManager.RoundState.Ending)
		{
			_isGaming = false;
			_leftBridgeParticle.Stop();
			_leftBridgeParticle.Clear();
			_rightBridgeParticle.Stop();
			_rightBridgeParticle.Clear();
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
