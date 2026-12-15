using System.Collections;
using Recreate.Scripts.Core.Managers;
using Replay;
using UnityEngine;

public class EnergyDrinkEffect : MonoBehaviour
{
	public EnergyDrinkEffectForSync energyDrinkEffectForSync;

	private bool m_isOpen = false;

	public SkinnedMeshRenderer skinnedMeshRenderer;

	public Collider colliderToDisableWhenOpen;

	public Collider colliderToEnableWhenOpen;

	private bool IsOpen
	{
		get
		{
			return m_isOpen;
		}
		set
		{
			if (m_isOpen != value)
			{
				m_isOpen = value;
				if (value)
				{
					OpenDrink();
				}
				else
				{
					ResetDrink();
				}
			}
		}
	}

	private float CustomDeltaTime
	{
		get
		{
			float num = Time.deltaTime;
			if (SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				num *= SingletonMonoBehaviour<ReplayManager>.singleton.replaySpeed;
			}
			if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton != null && SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion && Time.timeScale == 1f)
			{
				num *= SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed;
			}
			return num;
		}
	}

	private void OpenDrink()
	{
		StartCoroutine(OpenDrinkAnimation());
		colliderToDisableWhenOpen.enabled = false;
		colliderToEnableWhenOpen.enabled = true;
	}

	private IEnumerator OpenDrinkAnimation()
	{
		float t = 0f;
		while (t < 0.2f && IsOpen)
		{
			t += CustomDeltaTime;
			float lerp = Mathf.SmoothStep(0f, 1f, t / 0.2f);
			skinnedMeshRenderer.SetBlendShapeWeight(0, 100f * lerp);
			yield return new WaitUntil(() => !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying);
		}
		skinnedMeshRenderer.SetBlendShapeWeight(0, 100f);
	}

	private void ResetDrink()
	{
		skinnedMeshRenderer.SetBlendShapeWeight(0, 0f);
		colliderToDisableWhenOpen.enabled = true;
		colliderToEnableWhenOpen.enabled = false;
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			IsOpen = energyDrinkEffectForSync.isOpen;
		}
	}

	private void Awake()
	{
		colliderToEnableWhenOpen.enabled = false;
	}
}
