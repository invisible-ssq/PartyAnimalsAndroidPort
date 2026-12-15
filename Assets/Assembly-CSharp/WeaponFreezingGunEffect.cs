using System.Collections;
using Recreate.Scripts.Core.Managers;
using Replay;
using UnityEngine;

public class WeaponFreezingGunEffect : MonoBehaviour, WeaponFreezingGun.IFreezingGunPlayAnimationCallback
{
	public FreezingGunLiquidController freezingGunLiquidController;

	public WeaponFreezingGun weaponFreezingGun;

	private bool isPlayingAnimation = false;

	public AnimationCurve heightCurve;

	public ParticleSystem particleOnShoot;

	private float t;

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

	private void Start()
	{
		weaponFreezingGun.AddFreezingGunPlayAnimationCallback(this);
	}

	private void OnDestroy()
	{
		if (weaponFreezingGun != null)
		{
			weaponFreezingGun.RemoveFreezingGunPlayAnimationCallback(this);
		}
	}

	public void OnPlayAnimation()
	{
		if (!isPlayingAnimation)
		{
			StartCoroutine(ReloadAnimation());
		}
		else
		{
			t = 0f;
		}
		particleOnShoot.Play();
	}

	private IEnumerator ReloadAnimation()
	{
		isPlayingAnimation = true;
		freezingGunLiquidController.liquidHeight = 0f;
		t = 0f;
		while (t < 1.45f)
		{
			t += CustomDeltaTime;
			freezingGunLiquidController.liquidHeight = heightCurve.Evaluate(t);
			yield return null;
		}
		freezingGunLiquidController.liquidHeight = 1f;
		isPlayingAnimation = false;
	}
}
