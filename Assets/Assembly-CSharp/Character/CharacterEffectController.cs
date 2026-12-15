using System;
using System.Collections;
using System.Linq;
using Replay;
using UnityEngine;

namespace Character;

public class CharacterEffectController : MonoBehaviour
{
	private ParticleSystem m_DeadSmokePs;

	private ParticleSystem[] m_AllDeadSmokeParticles;

	private MainController m_MainController;

	private SkinController m_SkinController;

	private float m_LastDeadTime;

	private bool m_LastFrameInReplay;

	private float m_LastEmitDeadSmokeTime;

	private bool m_LastSlowMotionWillTeleport;

	private void Awake()
	{
		if (BoltNetwork.isConnected && BoltNetwork.isServer)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("particlesystem", "ExplodeTransition", string.Empty, base.transform, delegate(GameObject go)
		{
			m_DeadSmokePs = go.GetComponent<ParticleSystem>();
			m_AllDeadSmokeParticles = go.GetComponentsInChildren<ParticleSystem>();
		}));
		m_MainController = GetComponent<MainController>();
		m_SkinController = GetComponent<SkinController>();
	}

	private void FixedUpdate()
	{
		if (!(m_MainController == null))
		{
			CheckCharacterPosition();
			if (m_SkinController.hipSkinTransformUpdater != null)
			{
				m_LastSlowMotionWillTeleport = m_SkinController.hipSkinTransformUpdater.willTeleport;
			}
		}
	}

	private void CheckCharacterPosition()
	{
		if (m_DeadSmokePs == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			if (m_LastFrameInReplay != SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				m_LastFrameInReplay = SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying;
				ParticleSystem[] allDeadSmokeParticles = m_AllDeadSmokeParticles;
				foreach (ParticleSystem particleSystem in allDeadSmokeParticles)
				{
					ParticleSystem.MainModule main = particleSystem.main;
					main.simulationSpeed = 1f;
				}
				m_DeadSmokePs.Stop(withChildren: true);
				m_DeadSmokePs.Clear(withChildren: true);
			}
			if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying && SingletonMonoBehaviour<ReplayManager>.singleton.replaySpeed < 0f)
			{
				if (m_DeadSmokePs.isPlaying)
				{
					ParticleSystem[] allDeadSmokeParticles2 = m_AllDeadSmokeParticles;
					foreach (ParticleSystem particleSystem2 in allDeadSmokeParticles2)
					{
						ParticleSystem.MainModule main2 = particleSystem2.main;
						main2.simulationSpeed = 1f;
					}
				}
				return;
			}
			if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying && m_DeadSmokePs.isPlaying)
			{
				ParticleSystem[] allDeadSmokeParticles3 = m_AllDeadSmokeParticles;
				foreach (ParticleSystem particleSystem3 in allDeadSmokeParticles3)
				{
					ParticleSystem.MainModule main3 = particleSystem3.main;
					if (m_DeadSmokePs.time < 0.15f)
					{
						main3.simulationSpeed = 1f;
					}
					else
					{
						main3.simulationSpeed = SingletonMonoBehaviour<ReplayManager>.singleton.replaySpeed;
					}
				}
			}
		}
		if (m_MainController.GetIsCharacterDead())
		{
			m_LastDeadTime = Time.fixedUnscaledTime;
		}
		if (m_SkinController.hipSkinTransformUpdater != null && m_SkinController.hipSkinTransformUpdater.willTeleport && !m_LastSlowMotionWillTeleport && Time.fixedUnscaledTime - m_LastDeadTime < 0.5f)
		{
			EmitSmokeEffect();
		}
	}

	private void EmitSmokeEffect()
	{
		if (!(Time.fixedTime - m_LastEmitDeadSmokeTime < 2f))
		{
			m_LastEmitDeadSmokeTime = Time.fixedTime;
			StartCoroutine(EmitSmokeEffectProcess());
			Rigidbody chestRigidbody = m_MainController.chestRigidbody;
			if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(SingletonMonoBehaviour<SoundManager>.singleton.characterDefaultDeadId, chestRigidbody.transform, chestRigidbody);
			}
		}
	}

	private IEnumerator EmitSmokeEffectProcess()
	{
		m_SkinController.PauseSkinTransformUpdater();
		yield return new WaitForEndOfFrame();
		if (m_DeadSmokePs.shape.skinnedMeshRenderer == null)
		{
			SetupParticleParameters();
		}
		SetupParticleColor();
		ParticleSystem[] allDeadSmokeParticles = m_AllDeadSmokeParticles;
		foreach (ParticleSystem ps2 in allDeadSmokeParticles)
		{
			if (!ps2.isPlaying)
			{
				ps2.randomSeed = (uint)UnityEngine.Random.Range(1, int.MaxValue);
			}
		}
		ParticleSystem[] allDeadSmokeParticles2 = m_AllDeadSmokeParticles;
		foreach (ParticleSystem ps in allDeadSmokeParticles2)
		{
			ParticleSystem.MainModule mainModule = ps.main;
			mainModule.simulationSpeed = 1f;
		}
		m_DeadSmokePs.Play();
		yield return null;
		yield return new WaitForEndOfFrame();
		m_SkinController.ResumeSkinTransformUpdater();
	}

	private void SetupParticleParameters()
	{
		SkinnedMeshRenderer skinnedMeshRenderer = m_SkinController.meshRenderers.FirstOrDefault((SkinnedMeshRenderer mr) => mr.gameObject.name.Equals("body", StringComparison.OrdinalIgnoreCase));
		if (skinnedMeshRenderer == null)
		{
			skinnedMeshRenderer = m_SkinController.meshRenderers[0];
		}
		ParticleSystem[] allDeadSmokeParticles = m_AllDeadSmokeParticles;
		foreach (ParticleSystem particleSystem in allDeadSmokeParticles)
		{
			ParticleSystem.ShapeModule shape = particleSystem.shape;
			if (shape.shapeType == ParticleSystemShapeType.SkinnedMeshRenderer)
			{
				shape.skinnedMeshRenderer = skinnedMeshRenderer;
			}
		}
	}

	private void SetupParticleColor()
	{
		Gradient gradient = null;
		if (!(m_SkinController.gearController != null))
		{
			return;
		}
		gradient = m_SkinController.gearController.GetSmokeGradient();
		if (gradient != null)
		{
			ParticleSystem[] allDeadSmokeParticles = m_AllDeadSmokeParticles;
			foreach (ParticleSystem particleSystem in allDeadSmokeParticles)
			{
				ParticleSystem.MainModule main = particleSystem.main;
				ParticleSystem.MinMaxGradient startColor = default(ParticleSystem.MinMaxGradient);
				startColor.mode = ParticleSystemGradientMode.RandomColor;
				startColor.gradient = gradient;
				startColor.gradient.mode = GradientMode.Fixed;
				main.startColor = startColor;
			}
		}
	}
}
