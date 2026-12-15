using System.Collections.Generic;
using UnityEngine;

public class ParticleRope : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private struct ParticleParameter
	{
		public Vector3 lastPos;

		public Vector3 currentPos;

		public float defaultDis;
	}

	public enum AxisDir
	{
		X,
		Y,
		Z
	}

	public enum UpdateType
	{
		Update,
		FixedUpdate
	}

	private List<Transform> particleTransforms = new List<Transform>();

	private List<ParticleParameter> particles = new List<ParticleParameter>();

	public Transform startPoint;

	public Vector3 gravity = Vector3.down;

	public AxisDir ropeDirection;

	public Transform endPoint;

	private float defaultDisFromEndPoint;

	private Vector3 firstParticleXDirRelativeToStartPoint;

	private Vector3 firstParticleYDirRelativeToStartPoint;

	private Vector3 firstParticleZDirRelativeToStartPoint;

	public bool runOnServer = false;

	[Range(0.1f, 4f)]
	public float ropeStrength = 1f;

	public int iterationCount = 1;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
		if (!(SingletonMonoBehaviour<MotionSmootherManager>.singleton != null))
		{
			return;
		}
		MotionSmootherManager singleton = SingletonMonoBehaviour<MotionSmootherManager>.singleton;
		for (int i = 0; i < particleTransforms.Count; i++)
		{
			if (particleTransforms[i] != null)
			{
				singleton.RemoveTransform(particleTransforms[i]);
			}
		}
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && !runOnServer)
		{
			Object.Destroy(this);
		}
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Transform child = base.transform.GetChild(i);
			particleTransforms.Add(child);
			SingletonMonoBehaviour<MotionSmootherManager>.singleton.RegisterTransform(child);
			ParticleParameter item = default(ParticleParameter);
			Vector3 a = (item.currentPos = (item.lastPos = child.position));
			if (i == 0)
			{
				item.defaultDis = Vector3.Distance(a, startPoint.position);
			}
			else
			{
				item.defaultDis = Vector3.Distance(a, particleTransforms[i - 1].position);
			}
			particles.Add(item);
		}
		defaultDisFromEndPoint = Vector3.Distance(endPoint.position, particles[particles.Count - 1].currentPos);
		firstParticleXDirRelativeToStartPoint = startPoint.InverseTransformDirection(particleTransforms[0].right);
		firstParticleYDirRelativeToStartPoint = startPoint.InverseTransformDirection(particleTransforms[0].up);
		firstParticleZDirRelativeToStartPoint = startPoint.InverseTransformDirection(particleTransforms[0].forward);
	}

	private void CalculateMovement(float deltaTime)
	{
		for (int i = 0; i < particles.Count; i++)
		{
			ParticleParameter value = particles[i];
			Vector3 vector = value.currentPos - value.lastPos;
			value.lastPos = value.currentPos;
			value.currentPos += vector + gravity * deltaTime;
			particles[i] = value;
		}
	}

	private void CalculateConstraint()
	{
		for (int i = 0; i < particles.Count; i++)
		{
			ParticleParameter value = particles[i];
			if (i == 0)
			{
				Vector3 vector = startPoint.position - value.currentPos;
				float magnitude = vector.magnitude;
				float num = value.defaultDis * ropeStrength;
				float num2 = magnitude - num;
				if (!(num2 < 0.003f))
				{
					Vector3 vector2 = num2 * vector.normalized;
					value.currentPos += vector2;
					particles[i] = value;
				}
				continue;
			}
			Vector3 vector3 = particles[i - 1].currentPos - particles[i].currentPos;
			float magnitude2 = vector3.magnitude;
			float num3 = value.defaultDis * ropeStrength;
			float num4 = magnitude2 - num3;
			Vector3 vector4 = num4 * vector3.normalized;
			value.currentPos += vector4 * 0.5f;
			particles[i] = value;
			ParticleParameter value2 = particles[i - 1];
			value2.currentPos += vector4 * -0.5f;
			particles[i - 1] = value2;
			if (i == particles.Count - 1)
			{
				vector3 = particles[i].currentPos - endPoint.position;
				magnitude2 = vector3.magnitude;
				num3 = defaultDisFromEndPoint * ropeStrength;
				num4 = magnitude2 - num3;
				if (!(num4 < 0.003f))
				{
					vector4 = (0f - num4) * vector3.normalized;
					value.currentPos += vector4;
					particles[i] = value;
				}
			}
		}
	}

	private void ApplyTransform()
	{
		Vector3 vector = startPoint.TransformDirection(firstParticleXDirRelativeToStartPoint);
		Vector3 vector2 = startPoint.TransformDirection(firstParticleYDirRelativeToStartPoint);
		Vector3 vector3 = startPoint.TransformDirection(firstParticleZDirRelativeToStartPoint);
		for (int i = 0; i < particleTransforms.Count; i++)
		{
			particleTransforms[i].position = particles[i].currentPos;
			switch (ropeDirection)
			{
			case AxisDir.X:
				if (i == 0)
				{
					Vector3 vector8 = ((particles.Count <= 1) ? (startPoint.position - endPoint.position) : (startPoint.position - particles[1].currentPos));
					if (Vector3.Angle(vector8, vector2) > 0f)
					{
						Vector3 vector9 = Vector3.Cross(vector8, vector2);
						Vector3 upwards5 = Vector3.Cross(vector9, vector8);
						Quaternion rotation9 = Quaternion.LookRotation(vector9, upwards5);
						particleTransforms[i].rotation = rotation9;
					}
					else
					{
						Vector3 vector10 = Vector3.Cross(vector3, vector8);
						Vector3 forward5 = Vector3.Cross(vector8, vector10);
						Quaternion rotation10 = Quaternion.LookRotation(forward5, vector10);
						particleTransforms[i].rotation = rotation10;
					}
				}
				else
				{
					Vector3 vector11 = ((particles.Count <= i + 1) ? (particles[i - 1].currentPos - endPoint.position) : (particles[i - 1].currentPos - particles[i + 1].currentPos));
					if (Vector3.Angle(vector11, vector2) > 0f)
					{
						Vector3 vector12 = Vector3.Cross(vector11, vector2);
						Vector3 upwards6 = Vector3.Cross(vector12, vector11);
						Quaternion rotation11 = Quaternion.LookRotation(vector12, upwards6);
						particleTransforms[i].rotation = rotation11;
					}
					else
					{
						Vector3 vector13 = Vector3.Cross(vector3, vector11);
						Vector3 forward6 = Vector3.Cross(vector11, vector13);
						Quaternion rotation12 = Quaternion.LookRotation(forward6, vector13);
						particleTransforms[i].rotation = rotation12;
					}
				}
				break;
			case AxisDir.Y:
				if (i == 0)
				{
					Vector3 vector6 = ((particles.Count <= 1) ? (startPoint.position - endPoint.position) : (startPoint.position - particles[1].currentPos));
					if (Vector3.Angle(vector6, vector3) > 0f)
					{
						Vector3 lhs = Vector3.Cross(vector6, vector3);
						Vector3 forward = Vector3.Cross(lhs, vector6);
						Quaternion rotation5 = Quaternion.LookRotation(forward, vector6);
						particleTransforms[i].rotation = rotation5;
					}
					else
					{
						Vector3 forward2 = Vector3.Cross(vector, vector6);
						Quaternion rotation6 = Quaternion.LookRotation(forward2, vector6);
						particleTransforms[i].rotation = rotation6;
					}
				}
				else
				{
					Vector3 vector7 = ((particles.Count <= i + 1) ? (particles[i - 1].currentPos - endPoint.position) : (particles[i - 1].currentPos - particles[i + 1].currentPos));
					if (Vector3.Angle(vector7, vector3) > 0f)
					{
						Vector3 lhs2 = Vector3.Cross(vector7, vector3);
						Vector3 forward3 = Vector3.Cross(lhs2, vector7);
						Quaternion rotation7 = Quaternion.LookRotation(forward3, vector7);
						particleTransforms[i].rotation = rotation7;
					}
					else
					{
						Vector3 forward4 = Vector3.Cross(vector, vector7);
						Quaternion rotation8 = Quaternion.LookRotation(forward4, vector7);
						particleTransforms[i].rotation = rotation8;
					}
				}
				break;
			case AxisDir.Z:
				if (i == 0)
				{
					Vector3 vector4 = ((particles.Count <= 1) ? (startPoint.position - endPoint.position) : (startPoint.position - particles[1].currentPos));
					if (Vector3.Angle(vector4, vector) > 0f)
					{
						Vector3 upwards = Vector3.Cross(vector4, vector);
						Quaternion rotation = Quaternion.LookRotation(vector4, upwards);
						particleTransforms[i].rotation = rotation;
					}
					else
					{
						Vector3 rhs = Vector3.Cross(vector2, vector4);
						Vector3 upwards2 = Vector3.Cross(vector4, rhs);
						Quaternion rotation2 = Quaternion.LookRotation(vector4, upwards2);
						particleTransforms[i].rotation = rotation2;
					}
				}
				else
				{
					Vector3 vector5 = ((particles.Count <= i + 1) ? (particles[i - 1].currentPos - endPoint.position) : (particles[i - 1].currentPos - particles[i + 1].currentPos));
					if (Vector3.Angle(vector5, vector) > 0f)
					{
						Vector3 upwards3 = Vector3.Cross(vector5, vector);
						Quaternion rotation3 = Quaternion.LookRotation(vector5, upwards3);
						particleTransforms[i].rotation = rotation3;
					}
					else
					{
						Vector3 rhs2 = Vector3.Cross(vector2, vector5);
						Vector3 upwards4 = Vector3.Cross(vector5, rhs2);
						Quaternion rotation4 = Quaternion.LookRotation(vector5, upwards4);
						particleTransforms[i].rotation = rotation4;
					}
				}
				break;
			}
		}
	}

	private void CustomFixedUpdate()
	{
		if (!(startPoint == null) && !(endPoint == null))
		{
			CalculateMovement(GreenUtility.DeltaTime);
			for (int i = 0; i < iterationCount; i++)
			{
				CalculateConstraint();
			}
			ApplyTransform();
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		CustomFixedUpdate();
	}
}
