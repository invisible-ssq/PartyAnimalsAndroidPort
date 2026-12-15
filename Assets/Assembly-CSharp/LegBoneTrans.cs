using UnityEngine;

public class LegBoneTrans : BoneTrans
{
	public GameObject Leg1Rigidbody;

	public Transform Leg1BoneTransform;

	private Vector3 leg1DefaultLocalPositionRelativeToVirtualRigidbody;

	private Quaternion leg1DefaultLocalRotationRelativeToVirtualRigidbody;

	public Transform HipBoneTransform;

	private GameObject leg2Rigidbody;

	private Vector3 hipAnchorLocalPosRelativeToBone;

	private Vector3 leg2AnchorLocalPosRelativeToBone;

	private Matrix4x4 virtualLeg1RigidbodyWorldToLocalMatrix;

	private Matrix4x4 virtualLeg1RigidbodyLocalToWorldMatrix;

	private Vector3 hipAnchorWorldPos;

	private Vector4 hipAnchorWorldPosV4;

	private Vector3 leg2AnchorWorldPos;

	private Vector3 virtualLeg1RigidbodyXDir;

	private Vector3 virtualLeg1RigidbodyYDir;

	private Vector3 virtualLeg1RigidbodyZDir;

	private int middleBoneIndex = -1;

	protected override void Awake()
	{
		base.Awake();
		leg2Rigidbody = PartToFollow;
		Vector3 anchor = Leg1Rigidbody.GetComponent<ConfigurableJoint>().anchor;
		Vector3 anchor2 = leg2Rigidbody.GetComponent<ConfigurableJoint>().anchor;
		hipAnchorWorldPos = Leg1Rigidbody.transform.localToWorldMatrix.MultiplyPoint3x4(anchor);
		hipAnchorLocalPosRelativeToBone = HipBoneTransform.transform.worldToLocalMatrix.MultiplyPoint3x4(hipAnchorWorldPos);
		leg2AnchorWorldPos = leg2Rigidbody.transform.localToWorldMatrix.MultiplyPoint3x4(anchor2);
		leg2AnchorLocalPosRelativeToBone = base.transform.worldToLocalMatrix.MultiplyPoint3x4(leg2AnchorWorldPos) + new Vector3(-0.04f, 0f, 0f);
		virtualLeg1RigidbodyZDir = (leg2AnchorWorldPos - hipAnchorWorldPos).normalized;
		virtualLeg1RigidbodyXDir = Vector3.ProjectOnPlane(-base.transform.up, virtualLeg1RigidbodyZDir).normalized;
		virtualLeg1RigidbodyYDir = Vector3.Cross(virtualLeg1RigidbodyZDir, virtualLeg1RigidbodyXDir).normalized;
		hipAnchorWorldPosV4.x = hipAnchorWorldPos.x;
		hipAnchorWorldPosV4.y = hipAnchorWorldPos.y;
		hipAnchorWorldPosV4.z = hipAnchorWorldPos.z;
		hipAnchorWorldPosV4.w = 1f;
		virtualLeg1RigidbodyLocalToWorldMatrix = new Matrix4x4(virtualLeg1RigidbodyXDir, virtualLeg1RigidbodyYDir, virtualLeg1RigidbodyZDir, hipAnchorWorldPosV4);
		virtualLeg1RigidbodyWorldToLocalMatrix = Matrix4x4.Inverse(virtualLeg1RigidbodyLocalToWorldMatrix);
		leg1DefaultLocalPositionRelativeToVirtualRigidbody = virtualLeg1RigidbodyWorldToLocalMatrix.MultiplyPoint3x4(Leg1BoneTransform.position);
		leg1DefaultLocalRotationRelativeToVirtualRigidbody = Quaternion.Inverse(Quaternion.LookRotation(virtualLeg1RigidbodyZDir, virtualLeg1RigidbodyYDir)) * Leg1BoneTransform.rotation;
		if (BoneTransUpdaterContainer.updater != null)
		{
			BoneTransUpdaterContainer.updater.AddMiddleBone(Leg1BoneTransform, HipBoneTransform, base.selfTransform, Leg1BoneTransform.parent, 2, hipAnchorLocalPosRelativeToBone, leg2AnchorLocalPosRelativeToBone, leg1DefaultLocalPositionRelativeToVirtualRigidbody, leg1DefaultLocalRotationRelativeToVirtualRigidbody, out middleBoneIndex);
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
