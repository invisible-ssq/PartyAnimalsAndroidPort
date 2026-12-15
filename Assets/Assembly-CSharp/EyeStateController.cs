using Character;
using UnityEngine;

public class EyeStateController : MonoBehaviour
{
	private MainController mc;

	private PhysicCharacterController pcc;

	private void Awake()
	{
		mc = GetComponent<MainController>();
		pcc = GetComponent<PhysicCharacterController>();
	}

	private void Update()
	{
		if (!PhysicsDummyModeManager.IsPaused)
		{
			MainController.EyeState eyeState = MainController.EyeState.Normal;
			if (pcc.CBasicState == PhysicCharacterController.CharacterBasicState.Unconcious)
			{
				eyeState = MainController.EyeState.Passout;
			}
			else if (pcc.IsIdle)
			{
				eyeState = MainController.EyeState.Idle;
			}
			else if (pcc.IsChinning || pcc.IsPowerPunching || pcc.IsKicking || pcc.IsHeadButting || pcc.IsReadyToThrow || pcc.IsThrowingSth)
			{
				eyeState = MainController.EyeState.Harder;
			}
			else if (pcc.IsPunching || pcc.IsRolling || pcc.IsGrabbing || pcc.IsWeaponAttacking)
			{
				eyeState = MainController.EyeState.Hard;
			}
			mc.eyeState = eyeState;
		}
	}
}
