using UnityEngine;

public static class DynamicBoneManager
{
	private static DynamicBoneSharedCollider colliderManager;

	public static SphereCollider sharedSphereCollider
	{
		get
		{
			if (colliderManager == null)
			{
				GameObject gameObject = new GameObject
				{
					name = "DynamicBoneManager"
				};
				colliderManager = gameObject.AddComponent<DynamicBoneSharedCollider>();
			}
			return colliderManager.sharedCollider;
		}
	}
}
