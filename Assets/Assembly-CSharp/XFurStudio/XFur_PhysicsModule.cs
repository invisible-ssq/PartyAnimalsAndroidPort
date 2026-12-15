using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFurStudio;

[Serializable]
public class XFur_PhysicsModule : XFur_SystemModule
{
	[SerializeField]
	protected bool useBasicPhysics;

	[SerializeField]
	protected bool useAngularPhysics = true;

	[SerializeField]
	protected float inertia = 0.3f;

	[SerializeField]
	protected int iterations = 45;

	[SerializeField]
	protected float physicsSensitivity = 0.5f;

	[SerializeField]
	protected float physicsStrength = 0.2f;

	[SerializeField]
	protected float gravityStrength = 1f;

	private Vector4[] vectorialPhysics = new Vector4[128];

	private Vector4[] angularPhysics = new Vector4[128];

	private Quaternion[] buffRotations = new Quaternion[129];

	private Vector3[] buffPositions = new Vector3[129];

	private Vector3[] targetAngles = new Vector3[129];

	private Vector3[] movingAngles = new Vector3[129];

	private Vector3[] targetVectors = new Vector3[129];

	private Vector3[] movingVector = new Vector3[129];

	private float timer;

	public bool autoDetectBones = true;

	public Transform[] bones = new Transform[0];

	public override void Module_Start(XFur_System owner)
	{
		systemOwner = owner;
		buffPositions[0] = systemOwner.transform.position;
		buffRotations[0] = systemOwner.transform.rotation;
		if ((bool)systemOwner.GetComponent<SkinnedMeshRenderer>() && (bones == null || bones.Length == 0 || autoDetectBones))
		{
			List<Transform> list = new List<Transform>(systemOwner.GetComponent<SkinnedMeshRenderer>().bones);
			bones = new Transform[Mathf.Min(list.Count, 128)];
			for (int i = 0; i < bones.Length; i++)
			{
				bones[i] = list[i];
				buffPositions[i] = bones[i].position;
				buffRotations[i] = bones[i].rotation;
			}
		}
	}

	public override void Module_Execute()
	{
		float num = (float)iterations * 1f;
		if (systemOwner.lodModule.State == XFurModuleState.Enabled)
		{
			if (systemOwner.lodModule.XFur_LODLevel == 2)
			{
				num = (float)iterations * 0.5f;
			}
			if (systemOwner.lodModule.XFur_LODLevel == 1)
			{
				num = (float)iterations * 0.25f;
			}
			if (systemOwner.lodModule.XFur_LODLevel == 0)
			{
				num = (float)iterations * 0.05f;
			}
		}
		float num2 = 1f / num;
		if (base.State != XFurModuleState.Enabled || !(Time.timeSinceLevelLoad > timer))
		{
			return;
		}
		if ((bool)systemOwner.GetComponent<MeshRenderer>())
		{
			Vector3 vector = systemOwner.transform.position - buffPositions[0];
			buffPositions[0] = systemOwner.transform.position;
			targetVectors[0] = Vector3.ClampMagnitude(targetVectors[0] + vector * 6f * physicsSensitivity, physicsStrength);
			if (systemOwner.lodModule.XFur_LODLevel > 1 && !useBasicPhysics)
			{
				if (useAngularPhysics)
				{
					Vector3 vector2 = (buffRotations[0] * Quaternion.Inverse(systemOwner.transform.rotation)).eulerAngles / 180f;
					buffRotations[0] = systemOwner.transform.rotation;
					targetAngles[0] = Vector3.ClampMagnitude(targetAngles[0] + vector2 * 6f * physicsSensitivity, physicsStrength);
					angularPhysics[0] = Vector3.SmoothDamp(angularPhysics[0], targetAngles[0], ref movingAngles[0], 0.05f, float.PositiveInfinity, num2);
					if (((Vector3)angularPhysics[0] - targetAngles[0]).sqrMagnitude < 0.0005f)
					{
						targetAngles[0] *= -0.85f * inertia;
					}
				}
				else
				{
					angularPhysics[0] = Vector3.zero;
				}
				vectorialPhysics[0] = Vector3.SmoothDamp(vectorialPhysics[0], targetVectors[0], ref movingVector[0], 0.05f, float.PositiveInfinity, num2);
				if (((Vector3)vectorialPhysics[0] - targetVectors[0]).sqrMagnitude < 0.0005f)
				{
					targetVectors[0] *= -0.85f * inertia;
					targetVectors[0].y = 0f;
				}
			}
			else if (systemOwner.lodModule.XFur_LODLevel > 0)
			{
				if (useAngularPhysics)
				{
					Vector3 vector2 = (buffRotations[0] * Quaternion.Inverse(systemOwner.transform.rotation)).eulerAngles / 180f;
					buffRotations[0] = systemOwner.transform.rotation;
					targetAngles[0] = Vector3.ClampMagnitude(targetAngles[0] + vector2 * 6f * physicsSensitivity, physicsStrength);
					angularPhysics[0] = Vector4.MoveTowards(angularPhysics[0], targetAngles[0], physicsStrength * num2 * 20f);
				}
				else
				{
					buffRotations[0] = systemOwner.transform.rotation;
					angularPhysics[0] = Vector3.zero;
				}
				vectorialPhysics[0] = Vector4.MoveTowards(vectorialPhysics[0], targetVectors[0], physicsStrength * num2 * 20f);
			}
			else if (systemOwner.lodModule.XFur_LODLevel == 0)
			{
				buffRotations[0] = systemOwner.transform.rotation;
				buffPositions[0] = systemOwner.transform.position;
				angularPhysics[0] = (vectorialPhysics[0] = Vector4.zero);
			}
		}
		else if ((bool)systemOwner.GetComponent<SkinnedMeshRenderer>())
		{
			for (int i = 0; i < bones.Length; i++)
			{
				if (!bones[i])
				{
					continue;
				}
				Vector3 vector = bones[i].position - buffPositions[i];
				buffPositions[i] = bones[i].position;
				targetVectors[i] = Vector3.ClampMagnitude(targetVectors[i] + vector * 6f * physicsSensitivity, physicsStrength);
				if (systemOwner.lodModule.XFur_LODLevel > 1 && !useBasicPhysics)
				{
					if (useAngularPhysics)
					{
						Vector3 vector2 = (buffRotations[i] * Quaternion.Inverse(bones[i].rotation)).eulerAngles / 180f;
						buffRotations[i] = bones[i].rotation;
						targetAngles[i] = Vector3.ClampMagnitude(targetAngles[i] + vector2 * 6f * physicsSensitivity, physicsStrength);
						angularPhysics[i] = Vector3.SmoothDamp(angularPhysics[i], targetAngles[i], ref movingAngles[i], 0.1f, float.PositiveInfinity, num2);
						if (((Vector3)angularPhysics[i] - targetAngles[i]).sqrMagnitude < 0.0005f)
						{
							targetAngles[i] *= -0.85f * inertia;
						}
					}
					else
					{
						angularPhysics[i] = Vector3.zero;
					}
					vectorialPhysics[i] = Vector3.SmoothDamp(vectorialPhysics[i], targetVectors[i], ref movingVector[i], 0.1f, float.PositiveInfinity, num2);
					if (((Vector3)vectorialPhysics[i] - targetVectors[i]).sqrMagnitude < 0.0005f)
					{
						targetVectors[i] *= -0.85f * inertia;
						targetVectors[i].y = 0f;
					}
				}
				else if (systemOwner.lodModule.XFur_LODLevel > 0)
				{
					if (useAngularPhysics)
					{
						Vector3 vector2 = (buffRotations[i] * Quaternion.Inverse(bones[i].rotation)).eulerAngles / 180f;
						buffRotations[i] = bones[i].rotation;
						targetAngles[i] = Vector3.ClampMagnitude(targetAngles[i] + vector2 * 6f * physicsSensitivity, physicsStrength);
						angularPhysics[i] = Vector4.MoveTowards(angularPhysics[i], targetAngles[i], physicsStrength * num2 * 10f);
					}
					else
					{
						buffRotations[i] = bones[i].rotation;
						angularPhysics[i] = Vector3.zero;
					}
					vectorialPhysics[i] = Vector4.MoveTowards(vectorialPhysics[i], targetVectors[i], physicsStrength * num2 * 10f);
				}
				else if (systemOwner.lodModule.XFur_LODLevel == 0)
				{
					buffRotations[i] = bones[i].rotation;
					buffPositions[i] = bones[i].position;
					angularPhysics[i] = (vectorialPhysics[i] = Vector4.zero);
				}
			}
		}
		systemOwner.XFur_UpdateFurMaterials();
		timer = Time.timeSinceLevelLoad + num2 + UnityEngine.Random.Range(0f, Time.deltaTime * 2f);
	}

	public override void Module_OnRender()
	{
	}

	public override void Module_UpdateFurData(ref MaterialPropertyBlock m)
	{
		m.SetVectorArray("_VectorPhysics", vectorialPhysics);
		m.SetVectorArray("_AnglePhysics", angularPhysics);
		m.SetFloat("_FurGravity", (base.State == XFurModuleState.Enabled) ? gravityStrength : 0f);
	}

	public override void Module_End()
	{
	}
}
