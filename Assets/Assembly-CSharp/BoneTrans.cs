using UnityEngine;

public class BoneTrans : MonoBehaviour
{
	public GameObject PartToFollow;

	private Transform m_SelfTransform;

	private int boneIndex = -1;

	protected Transform selfTransform
	{
		get
		{
			if ((object)m_SelfTransform == null)
			{
				m_SelfTransform = base.transform;
			}
			return m_SelfTransform;
		}
	}

	protected virtual void Awake()
	{
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.AddPartToFollowsAndBones(PartToFollow.transform, base.transform, out boneIndex);
		}
	}

	protected virtual void Start()
	{
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.SetParentVirtualBoneIndex(boneIndex, base.transform.parent);
		}
	}

	protected virtual void OnDestroy()
	{
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.RemovePartToFollowANdBone(boneIndex);
		}
	}

	public virtual void UpdateTrans()
	{
	}
}
