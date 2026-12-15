using UnityEngine;

public class CharacterBase : MonoBehaviour
{
	public CharacterInputPlayer player { get; protected set; }

	protected virtual void Awake()
	{
	}

	protected virtual void Update()
	{
		if (player != null)
		{
			player.DoUpdate();
		}
	}

	protected virtual void FixedUpdate()
	{
		if (player != null)
		{
			player.DoFixedUpdate();
		}
	}

	protected virtual void OnDestroy()
	{
		if (player != null)
		{
			player.ClearCallbacks();
		}
	}
}
