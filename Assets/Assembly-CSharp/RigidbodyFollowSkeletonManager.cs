using System.Collections.Generic;

public class RigidbodyFollowSkeletonManager : AutoCreateSingleton<RigidbodyFollowSkeletonManager>
{
	private HashSet<RigidbodyFollowSkeleton> m_RigidbodyFollowSkeletons = new HashSet<RigidbodyFollowSkeleton>();

	public void FixedUpdateClientLogic()
	{
		foreach (RigidbodyFollowSkeleton rigidbodyFollowSkeleton in m_RigidbodyFollowSkeletons)
		{
			rigidbodyFollowSkeleton.FixedUpdateClientLogic();
		}
	}

	public void AddRigidbodyFollowSkeleton(RigidbodyFollowSkeleton detachedTransNetworkEntity)
	{
		m_RigidbodyFollowSkeletons.Add(detachedTransNetworkEntity);
	}

	public void RemoveRigidbodyFollowSkeleton(RigidbodyFollowSkeleton detachedTransNetworkEntity)
	{
		m_RigidbodyFollowSkeletons.Remove(detachedTransNetworkEntity);
	}
}
