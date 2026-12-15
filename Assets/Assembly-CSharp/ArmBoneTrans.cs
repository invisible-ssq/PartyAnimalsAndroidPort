using UnityEngine;

public class ArmBoneTrans : BoneTrans
{
	public GameObject UpperArmRigidbody;

	public Transform UpperArmBoneTransform;

	private Vector3 upperArmDefaultLocalPositionRelativeToVirtualRigidbody;

	private Quaternion upperArmDefaultLocalRotationRelativeToVirtualRigidbody;

	public Transform ChestBoneTransform;

	private GameObject foreArmRigidbody;

	private Vector3 chestAnchorLocalPosRelativeToBone;

	private Vector3 foreArmAnchorLocalPosRelativeToBone;

	private Matrix4x4 virtualUpperArmRigidbodyWorldToLocalTransformMatrix;

	private Matrix4x4 virtualUpperArmRigidbodyLocalToWorldTransformMatrix;

	private Vector3 chestAnchorWorldPos;

	private Vector4 chestAnchorWorldPosV4;

	private Vector3 foreArmAnchorWorldPos;

	private Vector3 virtualUpperArmRigidbodyXDir;

	private Vector3 virtualUpperArmRigidbodyYDir;

	private Vector3 virtualUpperArmRigidbodyZDir;

	private int middleBoneIndex = -1;

	protected override void Awake()
	{
		base.Awake();
		foreArmRigidbody = PartToFollow;
		Vector3 anchor = UpperArmRigidbody.GetComponent<ConfigurableJoint>().anchor;
		Vector3 anchor2 = foreArmRigidbody.GetComponent<ConfigurableJoint>().anchor;
		chestAnchorWorldPos = UpperArmRigidbody.transform.localToWorldMatrix.MultiplyPoint3x4(anchor);
		chestAnchorLocalPosRelativeToBone = ChestBoneTransform.worldToLocalMatrix.MultiplyPoint3x4(chestAnchorWorldPos);
		foreArmAnchorWorldPos = foreArmRigidbody.transform.localToWorldMatrix.MultiplyPoint3x4(anchor2);
		foreArmAnchorLocalPosRelativeToBone = base.transform.worldToLocalMatrix.MultiplyPoint3x4(foreArmAnchorWorldPos);
		virtualUpperArmRigidbodyZDir = (foreArmAnchorWorldPos - chestAnchorWorldPos).normalized;
		virtualUpperArmRigidbodyYDir = Vector3.ProjectOnPlane(base.transform.up, virtualUpperArmRigidbodyZDir).normalized;
		virtualUpperArmRigidbodyXDir = Vector3.Cross(virtualUpperArmRigidbodyYDir, virtualUpperArmRigidbodyZDir).normalized;
		chestAnchorWorldPosV4.x = chestAnchorWorldPos.x;
		chestAnchorWorldPosV4.y = chestAnchorWorldPos.y;
		chestAnchorWorldPosV4.z = chestAnchorWorldPos.z;
		chestAnchorWorldPosV4.w = 1f;
		virtualUpperArmRigidbodyLocalToWorldTransformMatrix = new Matrix4x4(virtualUpperArmRigidbodyXDir, virtualUpperArmRigidbodyYDir, virtualUpperArmRigidbodyZDir, chestAnchorWorldPosV4);
		virtualUpperArmRigidbodyWorldToLocalTransformMatrix = Matrix4x4.Inverse(virtualUpperArmRigidbodyLocalToWorldTransformMatrix);
		upperArmDefaultLocalPositionRelativeToVirtualRigidbody = virtualUpperArmRigidbodyWorldToLocalTransformMatrix.MultiplyPoint3x4(UpperArmBoneTransform.position);
		upperArmDefaultLocalRotationRelativeToVirtualRigidbody = Quaternion.Inverse(Quaternion.LookRotation(virtualUpperArmRigidbodyZDir, virtualUpperArmRigidbodyYDir)) * UpperArmBoneTransform.rotation;
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.AddMiddleBone(UpperArmBoneTransform, ChestBoneTransform, base.selfTransform, UpperArmBoneTransform.parent, 0, chestAnchorLocalPosRelativeToBone, foreArmAnchorLocalPosRelativeToBone, upperArmDefaultLocalPositionRelativeToVirtualRigidbody, upperArmDefaultLocalRotationRelativeToVirtualRigidbody, out middleBoneIndex);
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
