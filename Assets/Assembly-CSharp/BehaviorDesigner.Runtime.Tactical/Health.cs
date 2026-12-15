using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical;

public class Health : MonoBehaviour, IDamageable
{
	public float startHealth = 100f;

	private float currentHealth;

	private void Awake()
	{
		currentHealth = startHealth;
	}

	public void Damage(float amount)
	{
		currentHealth = Mathf.Max(currentHealth - amount, 0f);
		if (currentHealth == 0f)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public bool IsAlive()
	{
		return currentHealth > 0f;
	}

	public void ResetHealth()
	{
		currentHealth = startHealth;
		base.gameObject.SetActive(value: true);
	}
}
