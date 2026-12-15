using System.Collections.Generic;
using UnityEngine;

public class AddBalanceValueWhileGrabbed : MonoBehaviour, IInteractiveObject, GreenBehaviour.IGreenBehaviour
{
	private bool isGrabbed = false;

	private readonly HashSet<CharacterStates> characterStateHashSet = new HashSet<CharacterStates>();

	private readonly List<CharacterStates> characterStates = new List<CharacterStates>();

	public float balanceValueAddedPerSecond = 999f;

	private void AddCharacter(CharacterStates cs)
	{
		if (!characterStateHashSet.Contains(cs))
		{
			characterStateHashSet.Add(cs);
			characterStates.Add(cs);
			isGrabbed = true;
		}
	}

	private void RemoveCharacter(CharacterStates cs)
	{
		if (characterStateHashSet.Contains(cs))
		{
			characterStateHashSet.Remove(cs);
			characterStates.Remove(cs);
			if (characterStates.Count == 0)
			{
				isGrabbed = false;
			}
		}
	}

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GrabBy(GameObject go, bool NOAEBIDDBKJ)
	{
		if (PccManager.GameObjectHasPhysicCharacterController(go, out var physicCharacterController))
		{
			CharacterStates cs = physicCharacterController.characterStates;
			AddCharacter(cs);
		}
	}

	public void UngrabBy(GameObject go, bool NOAEBIDDBKJ)
	{
		if (PccManager.GameObjectHasPhysicCharacterController(go, out var physicCharacterController))
		{
			CharacterStates cs = physicCharacterController.characterStates;
			RemoveCharacter(cs);
		}
	}

	public void HitBy(GameObject ACOMLFAIFFK, AttackType BFAGAKLKGGP, WeaponType NNMAOIEBCPJ, Vector3 FMGOLAKKEAH)
	{
	}

	public void ThrowBy(PhysicCharacterController MKNHKGCLHGH)
	{
	}

	public void ReadyToThrowBy(PhysicCharacterController MKNHKGCLHGH)
	{
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (isGrabbed)
		{
			for (int i = 0; i < this.characterStates.Count; i++)
			{
				CharacterStates characterStates = this.characterStates[i];
				characterStates.AddBalanceValue(balanceValueAddedPerSecond * GreenUtility.DeltaTime);
			}
		}
	}
}
