using System.Collections.Generic;
using UnityEngine;

public class WeaponBoneTrans : MonoBehaviour
{
	public Transform partToFollow;

	private List<WeaponBoneTrans> weaponBones;

	private Transform m_myTransform;

	protected Transform myTransform
	{
		get
		{
			if ((object)m_myTransform == null)
			{
				m_myTransform = base.transform;
			}
			return m_myTransform;
		}
	}

	public virtual void UpdateTrans(bool calculateBones, bool calculateMiddleBones)
	{
		if (calculateBones)
		{
			myTransform.SetPositionAndRotation(partToFollow.position, partToFollow.rotation);
		}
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
		for (int j = 0; j < weaponBones.Count; j++)
		{
			WeaponBoneTrans weaponBoneTrans = weaponBones[j];
			weaponBoneTrans.UpdateTrans(calculateBones, calculateMiddleBones);
		}
	}
}
