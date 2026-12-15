using UnityEngine;

public class WeaponBoneTransNunchuk : WeaponBoneTrans
{
	public Transform jointBone;

	public Transform part0Bone;

	public GameObject jointRigidbodyGo;

	private Vector3 anchor0LocalPosRelativeToPart0;

	private Vector3 anchor1LocalPosRelativeToPart1;

	private Vector3 anchor0LocalPosRelativeToJoint;

	private void Awake()
	{
		ConfigurableJoint[] components = jointRigidbodyGo.GetComponents<ConfigurableJoint>();
		foreach (ConfigurableJoint configurableJoint in components)
		{
			if (configurableJoint.connectedBody == partToFollow.gameObject.GetComponent<Rigidbody>())
			{
				anchor1LocalPosRelativeToPart1 = configurableJoint.connectedAnchor;
				continue;
			}
			anchor0LocalPosRelativeToPart0 = configurableJoint.connectedAnchor;
			anchor0LocalPosRelativeToJoint = configurableJoint.anchor;
		}
	}

	public override void UpdateTrans(bool calculateBones, bool calculateMiddleBones)
	{
		base.UpdateTrans(calculateBones, calculateMiddleBones);
		if (calculateMiddleBones)
		{
			Vector3 vector = part0Bone.localToWorldMatrix.MultiplyPoint3x4(anchor0LocalPosRelativeToPart0);
			Vector3 vector2 = base.myTransform.localToWorldMatrix.MultiplyPoint3x4(anchor1LocalPosRelativeToPart1);
			Vector3 position = vector - jointBone.localToWorldMatrix.MultiplyVector(anchor0LocalPosRelativeToJoint);
			Vector3 vector3 = vector2 - vector;
			Vector2 vector4 = Vector3.ProjectOnPlane(part0Bone.right, vector3);
			float num = Vector3.Angle(vector3, vector4);
			if (num < 0.005f || num > 179.995f)
			{
				vector4 = Vector3.ProjectOnPlane(-part0Bone.forward, vector3);
			}
			Quaternion rotation = Quaternion.LookRotation(vector3, Vector3.Cross(vector3, vector4));
			jointBone.SetPositionAndRotation(position, rotation);
		}
	}
}
