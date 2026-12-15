using UnityEngine;

public class RigidbodyFollowSkeleton : MonoBehaviour
{
	public Transform targetToFollow;

	private Transform m_SelfTransform;

	private Rigidbody m_SelfRigidbody;

	private Vector3 m_LocalPos;

	private Quaternion m_LocalRotation;

	public void Awake()
	{
		m_SelfTransform = GetComponent<Transform>();
		m_SelfRigidbody = GetComponent<Rigidbody>();
		AutoCreateSingleton<RigidbodyFollowSkeletonManager>.singleton.AddRigidbodyFollowSkeleton(this);
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<RigidbodyFollowSkeletonManager>.singleton.RemoveRigidbodyFollowSkeleton(this);
	}

	public void FixedUpdateClientLogic()
	{
		if (targetToFollow != null)
		{
			Vector3 position = targetToFollow.localToWorldMatrix.MultiplyPoint3x4(m_LocalPos);
			Quaternion quaternion = targetToFollow.rotation * m_LocalRotation;
			m_SelfRigidbody.MovePosition(position);
			m_SelfRigidbody.MoveRotation(quaternion.normalized);
		}
	}

	public void CalLocalPosAndRotation(Transform target)
	{
		m_LocalPos = target.worldToLocalMatrix.MultiplyPoint3x4(m_SelfTransform.position);
		m_LocalRotation = Quaternion.Inverse(target.rotation) * m_SelfTransform.rotation;
	}
}
