using UnityEngine;

public class ChestBoneTrans : BoneTrans
{
	public GameObject WaistRigidbody;

	public Transform WaistBoneTranform;

	private Vector3 waistDefaultLocalPositionRelativeToVirtualRigidbody;

	private Quaternion waistDefaultLocalRotationRelativeToVirtualRigidbody;

	public Transform HipBoneTransform;

	private GameObject chestRigidbody;

	private Vector3 hipAnchorLocalPosRelativeToBone;

	private Vector3 chestAnchorLocalPosRelativeToBone;

	private Matrix4x4 virtualWaistRigidbodyWorldToLocalTransformMatrix;

	private Matrix4x4 virtualWaistRigidbodyLocalToWorldTransformMatrix;

	private Vector3 hipAnchorWorldPos;

	private Vector4 hipAnchorWorldPosV4;

	private Vector3 chestAnchorWorldPos;

	private Vector3 virtualWaistRigidbodyXDir;

	private Vector3 virtualWaistRigidbodyYDir;

	private Vector3 virtualWaistRigidbodyZDir;

	private int middleBoneIndex = -1;

	protected override void Awake()
	{
		base.Awake();
		chestRigidbody = PartToFollow;
		Vector3 anchor = WaistRigidbody.GetComponent<ConfigurableJoint>().anchor;
		Vector3 anchor2 = chestRigidbody.GetComponent<ConfigurableJoint>().anchor;
		hipAnchorWorldPos = WaistRigidbody.transform.localToWorldMatrix.MultiplyPoint3x4(anchor);
		hipAnchorLocalPosRelativeToBone = HipBoneTransform.worldToLocalMatrix.MultiplyPoint3x4(hipAnchorWorldPos);
		chestAnchorWorldPos = chestRigidbody.transform.localToWorldMatrix.MultiplyPoint3x4(anchor2);
		chestAnchorLocalPosRelativeToBone = base.transform.worldToLocalMatrix.MultiplyPoint3x4(chestAnchorWorldPos);
		virtualWaistRigidbodyZDir = (hipAnchorWorldPos - chestAnchorWorldPos).normalized;
		virtualWaistRigidbodyYDir = Vector3.ProjectOnPlane(HipBoneTransform.forward + base.transform.forward, virtualWaistRigidbodyZDir).normalized;
		virtualWaistRigidbodyXDir = Vector3.Cross(virtualWaistRigidbodyYDir, virtualWaistRigidbodyZDir).normalized;
		hipAnchorWorldPosV4.x = hipAnchorWorldPos.x;
		hipAnchorWorldPosV4.y = hipAnchorWorldPos.y;
		hipAnchorWorldPosV4.z = hipAnchorWorldPos.z;
		hipAnchorWorldPosV4.w = 1f;
		virtualWaistRigidbodyLocalToWorldTransformMatrix = new Matrix4x4(virtualWaistRigidbodyXDir, virtualWaistRigidbodyYDir, virtualWaistRigidbodyZDir, hipAnchorWorldPosV4);
		virtualWaistRigidbodyWorldToLocalTransformMatrix = Matrix4x4.Inverse(virtualWaistRigidbodyLocalToWorldTransformMatrix);
		waistDefaultLocalPositionRelativeToVirtualRigidbody = virtualWaistRigidbodyWorldToLocalTransformMatrix.MultiplyPoint3x4(WaistBoneTranform.position);
		waistDefaultLocalRotationRelativeToVirtualRigidbody = Quaternion.Inverse(Quaternion.LookRotation(virtualWaistRigidbodyZDir, virtualWaistRigidbodyYDir)) * WaistBoneTranform.rotation;
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.AddMiddleBone(WaistBoneTranform, HipBoneTransform, base.selfTransform, WaistBoneTranform.parent, 1, hipAnchorLocalPosRelativeToBone, chestAnchorLocalPosRelativeToBone, waistDefaultLocalPositionRelativeToVirtualRigidbody, waistDefaultLocalRotationRelativeToVirtualRigidbody, out middleBoneIndex);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.RemoveMiddleBone(middleBoneIndex);
		}
	}
}
