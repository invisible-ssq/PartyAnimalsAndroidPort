using System.Collections.Generic;
using UnityEngine;

public class WeaponTopBoneTrans : MonoBehaviour
{
	public Transform partToFollow;

	private List<WeaponBoneTrans> weaponBones;

	private Transform m_MyTransform;

	private Transform myTransform
	{
		get
		{
			if ((object)m_MyTransform == null)
			{
				m_MyTransform = base.transform;
			}
			return m_MyTransform;
		}
	}

	private void Awake()
	{
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.AddWeaponTopBoneTrans(this);
		}
	}

	public void WeaponTopBoneFixedUpdate(bool calculateBones, bool calculateMiddleBones)
	{
		if (weaponBones == null)
		{
			weaponBones = new List<WeaponBoneTrans>();
			int childCount = myTransform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				WeaponBoneTrans component = myTransform.GetChild(i).GetComponent<WeaponBoneTrans>();
				if (component != null)
				{
					weaponBones.Add(component);
				}
			}
		}
		if (calculateBones)
		{
			myTransform.SetPositionAndRotation(partToFollow.position, partToFollow.rotation);
		}
		for (int j = 0; j < weaponBones.Count; j++)
		{
			weaponBones[j].UpdateTrans(calculateBones, calculateMiddleBones);
		}
	}

	private void OnDestroy()
	{
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.RemoveWeaponTopBoneTrans(this);
		}
	}
}
