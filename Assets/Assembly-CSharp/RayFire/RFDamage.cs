using System;

namespace RayFire;

[Serializable]
public class RFDamage
{
	public bool enable;

	public float maxDamage;

	public float currentDamage;

	public bool collectCollisions;

	public RFDamage()
	{
		enable = false;
		maxDamage = 100f;
		currentDamage = 0f;
		collectCollisions = false;
	}

	public void CopyFrom(RFDamage damage)
	{
		enable = damage.enable;
		maxDamage = damage.maxDamage;
		currentDamage = 0f;
		collectCollisions = damage.collectCollisions;
	}

	public void Reset()
	{
		currentDamage = 0f;
	}

	public bool ApplyDamage(float damageValue)
	{
		currentDamage += damageValue;
		if (enable && currentDamage >= maxDamage)
		{
			return true;
		}
		return false;
	}
}
