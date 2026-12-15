using UnityEngine;

public class TutorialSandbag : MonoBehaviour, IInteractiveObject
{
	public string sandbagSoundId;

	private int m_CheckCounter = 0;

	private float m_AttackCd;

	private void Update()
	{
		if (m_AttackCd > 0f)
		{
			m_AttackCd -= Time.deltaTime;
		}
	}

	public void GrabBy(GameObject ALNFNCOKMKE, bool PIDMALPFDDE)
	{
	}

	public void UngrabBy(GameObject ALNFNCOKMKE, bool PIDMALPFDDE)
	{
	}

	public void HitBy(GameObject hitter, AttackType attackType, WeaponType weaponType, Vector3 impulse)
	{
		if (SingletonMonoBehaviour<TutorialLevelManager>.singleton.tutorialTips == null)
		{
			return;
		}
		switch (SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentTask)
		{
		case TutorialType.Punch:
			if (attackType == AttackType.Punch)
			{
				CountToNext(TutorialType.Headbutt);
			}
			break;
		case TutorialType.Headbutt:
			if (attackType == AttackType.HeadButt)
			{
				CountToNext(TutorialType.PassOut);
			}
			break;
		case TutorialType.HeavyPunch:
			if (attackType == AttackType.HeavyPunch)
			{
				CountToNext(TutorialType.JumpKick);
			}
			break;
		case TutorialType.JumpKick:
			if (attackType == AttackType.FlyKick)
			{
				CountToNext(TutorialType.BreakGlass);
			}
			break;
		case TutorialType.WeaponAttack:
			if (attackType == AttackType.Weapon)
			{
				CountToNext(TutorialType.DropWeapon);
			}
			break;
		case TutorialType.PassOut:
		case TutorialType.BreakGlass:
		case TutorialType.PickUpWeapon:
		case TutorialType.ReleaseHold:
			break;
		}
	}

	public void ThrowBy(PhysicCharacterController IKJEAPOOCKL)
	{
	}

	public void ReadyToThrowBy(PhysicCharacterController IKJEAPOOCKL)
	{
	}

	private void CountToNext(TutorialType next)
	{
		if (!(m_AttackCd > 0f))
		{
			TutorialType currentTask = SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentTask;
			m_CheckCounter++;
			m_AttackCd = 0.5f;
			if (SingletonMonoBehaviour<TutorialLevelManager>.singleton.attackTaskGoals.ContainsKey(currentTask))
			{
				SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentProgress = m_CheckCounter;
				float paramValue = Random.Range(0.8f, 1f);
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(sandbagSoundId, base.transform, "Intensity", paramValue);
			}
			if (m_CheckCounter == SingletonMonoBehaviour<TutorialLevelManager>.singleton.attackTaskGoals[currentTask])
			{
				SingletonMonoBehaviour<TutorialLevelManager>.singleton.SetTask(next);
				m_CheckCounter = 0;
				SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentProgress = m_CheckCounter;
			}
		}
	}
}
