using System.Collections;
using System.Collections.Generic;
using Recreate.Scripts.Core.Managers;
using Replay;
using UnityEngine;

[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour
{
	public enum UpdateMode
	{
		Normal,
		AnimatePhysics,
		UnscaledTime
	}

	public enum FreezeAxis
	{
		None,
		X,
		Y,
		Z
	}

	private class Particle
	{
		public Transform m_Transform = null;

		public int m_ParentIndex = -1;

		public float m_Damping = 0f;

		public float m_JointSpaceDamping = 0f;

		public float m_Elasticity = 0f;

		public float m_Stiffness = 0f;

		public float m_Inert = 0f;

		public float m_Radius = 0f;

		public float m_BoneLength = 0f;

		public Vector3 m_Position = Vector3.zero;

		public Vector3 m_PrevPosition = Vector3.zero;

		public Vector3 m_EndOffset = Vector3.zero;

		public Vector3 m_InitLocalPosition = Vector3.zero;

		public Quaternion m_InitLocalRotation = Quaternion.identity;

		public Collider[] m_IntersectedColliders = new Collider[10];

		public RaycastHit m_HitInfo;

		public Matrix4x4 lastL2W;

		public float m_XStiffness;

		public float m_YStiffness;

		public float m_ZStiffness;
	}

	public Transform m_Root = null;

	public UpdateMode m_UpdateMode = UpdateMode.Normal;

	[Tooltip("世界空间阻尼")]
	[Range(0f, 1f)]
	public float m_Damping = 0.1f;

	public AnimationCurve m_DampingDistrib = null;

	[Tooltip("打开joint空间阻尼")]
	[Space(15f)]
	public bool m_UseJointSpaceDamping = false;

	[Range(0f, 1f)]
	public float m_JointSpaceDamping = 0f;

	public AnimationCurve m_JointSpaceDampingDistrib = null;

	[Space(15f)]
	[Range(0f, 1f)]
	public float m_Elasticity = 0.1f;

	public AnimationCurve m_ElasticityDistrib = null;

	[Space(15f)]
	[Range(0f, 1f)]
	public float m_Stiffness = 0.1f;

	public AnimationCurve m_StiffnessDistrib = null;

	[Space(15f)]
	[Tooltip("分别控制各个轴的Stiffness")]
	public bool m_useSplitAxisStiffness = false;

	[Range(0f, 1f)]
	public float m_XStiffness = 0f;

	public AnimationCurve m_XStiffnessDistrib = null;

	[Range(0f, 1f)]
	public float m_YStiffness = 0f;

	public AnimationCurve m_YStiffnessDistrib = null;

	[Range(0f, 1f)]
	public float m_ZStiffness = 0f;

	public AnimationCurve m_ZStiffnessDistrib = null;

	[Space(15f)]
	[Range(0f, 1f)]
	public float m_Inert = 0f;

	public AnimationCurve m_InertDistrib = null;

	[Space(15f)]
	public float m_Radius = 0f;

	public AnimationCurve m_RadiusDistrib = null;

	[Space(15f)]
	public float m_EndLength = 0f;

	public Vector3 m_EndOffset = Vector3.zero;

	public Vector3 m_Gravity = Vector3.zero;

	public Vector3 m_Force = Vector3.zero;

	public bool m_ExternalCollision;

	public bool m_SelfCollisions = false;

	public float m_CollisionSeparateForceMultiplier = 0.5f;

	public float m_MaxCollisionSeparateForce = 0.05f;

	public List<DynamicBoneColliderBase> m_Colliders = null;

	public List<Transform> m_Exclusions = null;

	public FreezeAxis m_FreezeAxis = FreezeAxis.None;

	public bool m_DistantDisable = false;

	public Transform m_ReferenceObject = null;

	public float m_DistanceToObject = 20f;

	private Vector3 m_LocalGravity = Vector3.zero;

	private Vector3 m_ObjectMove = Vector3.zero;

	private Vector3 m_ObjectPrevPosition = Vector3.zero;

	private float m_BoneTotalLength = 0f;

	private float m_ObjectScale = 1f;

	private float m_Time = 0f;

	private float m_Weight = 1f;

	private bool m_DistantDisabled = false;

	private List<Particle> m_Particles = new List<Particle>();

	public HashSet<Collider> IgnoredColliders = new HashSet<Collider>();

	private bool isSetupParticlesReady = false;

	private WaitForFixedUpdate wff = new WaitForFixedUpdate();

	private float timeScaleForDb;

	private void Start()
	{
		StartCoroutine(SetupParticlesCoroutine());
	}

	private IEnumerator SetupParticlesCoroutine()
	{
		float t = 0.1f;
		while (t > 0f)
		{
			t -= Time.fixedDeltaTime;
			yield return wff;
		}
		SetupParticles();
		isSetupParticlesReady = true;
	}

	private void Update()
	{
		if (isSetupParticlesReady)
		{
			PreUpdate();
		}
	}

	private void LateUpdate()
	{
		if (isSetupParticlesReady)
		{
			bool autoSyncTransforms = Physics.autoSyncTransforms;
			Physics.autoSyncTransforms = false;
			if (m_DistantDisable)
			{
				CheckDistance();
			}
			if (m_Weight > 0f && (!m_DistantDisable || !m_DistantDisabled))
			{
				UpdateDynamicBones();
			}
			Physics.autoSyncTransforms = autoSyncTransforms;
		}
	}

	private void PreUpdate()
	{
		if (m_Weight > 0f && (!m_DistantDisable || !m_DistantDisabled))
		{
			InitTransforms();
		}
	}

	private void CheckDistance()
	{
		Transform referenceObject = m_ReferenceObject;
		if (referenceObject == null && Camera.main != null)
		{
			referenceObject = Camera.main.transform;
		}
		if (!(referenceObject != null))
		{
			return;
		}
		float sqrMagnitude = (referenceObject.position - base.transform.position).sqrMagnitude;
		bool flag = sqrMagnitude > m_DistanceToObject * m_DistanceToObject;
		if (flag != m_DistantDisabled)
		{
			if (!flag)
			{
				ResetParticlesPosition();
			}
			m_DistantDisabled = flag;
		}
	}

	private void OnEnable()
	{
		ResetParticlesPosition();
	}

	private void OnValidate()
	{
		m_Damping = Mathf.Clamp01(m_Damping);
		m_JointSpaceDamping = Mathf.Clamp01(m_JointSpaceDamping);
		m_XStiffness = Mathf.Clamp01(m_XStiffness);
		m_YStiffness = Mathf.Clamp01(m_YStiffness);
		m_ZStiffness = Mathf.Clamp01(m_ZStiffness);
		m_Elasticity = Mathf.Clamp01(m_Elasticity);
		m_Stiffness = Mathf.Clamp01(m_Stiffness);
		m_Inert = Mathf.Clamp01(m_Inert);
		m_Radius = Mathf.Max(m_Radius, 0f);
		if (Application.isEditor && Application.isPlaying)
		{
			InitTransforms();
			SetupParticles();
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!base.enabled || m_Root == null)
		{
			return;
		}
		if (Application.isEditor && !Application.isPlaying && base.transform.hasChanged)
		{
			InitTransforms();
			SetupParticles();
		}
		Gizmos.color = Color.white;
		for (int i = 0; i < m_Particles.Count; i++)
		{
			Particle particle = m_Particles[i];
			if (particle.m_ParentIndex >= 0)
			{
				Particle particle2 = m_Particles[particle.m_ParentIndex];
				Gizmos.DrawLine(particle.m_Position, particle2.m_Position);
			}
			if (particle.m_Radius > 0f)
			{
				Gizmos.DrawWireSphere(particle.m_Position, particle.m_Radius * m_ObjectScale);
			}
		}
	}

	public float GetWeight()
	{
		return m_Weight;
	}

	private void UpdateDynamicBones()
	{
		if (!(m_Root == null))
		{
			m_ObjectScale = Mathf.Abs(base.transform.lossyScale.x);
			Vector3 position = base.transform.position;
			m_ObjectMove = position - m_ObjectPrevPosition;
			m_ObjectPrevPosition = position;
			float num = ((Time.timeScale != 0f) ? Time.timeScale : 1f);
			if (SingletonMonoBehaviour<ReplayManager>.singleton == null || SingletonMonoBehaviour<HeoSlowMotionManager>.singleton == null)
			{
				timeScaleForDb = Time.smoothDeltaTime / num * 60f;
			}
			else if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				timeScaleForDb = Time.smoothDeltaTime / num * Mathf.Abs(SingletonMonoBehaviour<ReplayManager>.singleton.replaySpeed) * 60f;
			}
			else if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion)
			{
				timeScaleForDb = Time.smoothDeltaTime / num * SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed * 60f;
			}
			else
			{
				timeScaleForDb = Time.smoothDeltaTime / num * Time.timeScale * 60f;
			}
			UpdateParticles1();
			UpdateParticles2();
			m_ObjectMove = Vector3.zero;
			ApplyParticlesToTransforms();
		}
	}

	private void SetupParticles()
	{
		m_Particles.Clear();
		if (!(m_Root == null))
		{
			m_LocalGravity = m_Root.InverseTransformDirection(m_Gravity);
			m_ObjectScale = Mathf.Abs(base.transform.lossyScale.x);
			m_ObjectPrevPosition = base.transform.position;
			m_ObjectMove = Vector3.zero;
			m_BoneTotalLength = 0f;
			AppendParticles(m_Root, -1, 0f);
			UpdateParameters();
		}
	}

	private void AppendParticles(Transform b, int parentIndex, float boneLength)
	{
		Particle particle = new Particle();
		particle.m_Transform = b;
		particle.m_ParentIndex = parentIndex;
		if (b != null)
		{
			particle.m_Position = (particle.m_PrevPosition = b.position);
			particle.m_InitLocalPosition = b.localPosition;
			particle.m_InitLocalRotation = b.localRotation;
			particle.lastL2W = b.localToWorldMatrix;
		}
		else
		{
			Transform transform = m_Particles[parentIndex].m_Transform;
			if (m_EndLength > 0f)
			{
				Transform parent = transform.parent;
				if (parent != null)
				{
					particle.m_EndOffset = transform.InverseTransformPoint(transform.position * 2f - parent.position) * m_EndLength;
				}
				else
				{
					particle.m_EndOffset = new Vector3(m_EndLength, 0f, 0f);
				}
			}
			else
			{
				particle.m_EndOffset = transform.InverseTransformPoint(base.transform.TransformDirection(m_EndOffset) + transform.position);
			}
			particle.m_Position = (particle.m_PrevPosition = transform.TransformPoint(particle.m_EndOffset));
		}
		if (parentIndex >= 0)
		{
			boneLength += (m_Particles[parentIndex].m_Transform.position - particle.m_Position).magnitude;
			particle.m_BoneLength = boneLength;
			m_BoneTotalLength = Mathf.Max(m_BoneTotalLength, boneLength);
		}
		int count = m_Particles.Count;
		m_Particles.Add(particle);
		if (!(b != null))
		{
			return;
		}
		for (int i = 0; i < b.childCount; i++)
		{
			bool flag = false;
			if (m_Exclusions != null)
			{
				for (int j = 0; j < m_Exclusions.Count; j++)
				{
					Transform transform2 = m_Exclusions[j];
					if (transform2 == b.GetChild(i))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				AppendParticles(b.GetChild(i), count, boneLength);
			}
			else if (m_EndLength > 0f || m_EndOffset != Vector3.zero)
			{
				AppendParticles(null, count, boneLength);
			}
		}
		if (b.childCount == 0 && (m_EndLength > 0f || m_EndOffset != Vector3.zero))
		{
			AppendParticles(null, count, boneLength);
		}
	}

	public void UpdateParameters()
	{
		if (m_Root == null)
		{
			return;
		}
		m_LocalGravity = m_Root.InverseTransformDirection(m_Gravity);
		for (int i = 0; i < m_Particles.Count; i++)
		{
			Particle particle = m_Particles[i];
			particle.m_Damping = m_Damping;
			particle.m_JointSpaceDamping = m_JointSpaceDamping;
			particle.m_XStiffness = m_XStiffness;
			particle.m_YStiffness = m_YStiffness;
			particle.m_ZStiffness = m_ZStiffness;
			particle.m_Elasticity = m_Elasticity;
			particle.m_Stiffness = m_Stiffness;
			particle.m_Inert = m_Inert;
			particle.m_Radius = m_Radius;
			if (m_BoneTotalLength > 0f)
			{
				float time = particle.m_BoneLength / m_BoneTotalLength;
				if (m_DampingDistrib != null && m_DampingDistrib.keys.Length != 0)
				{
					particle.m_Damping *= m_DampingDistrib.Evaluate(time);
				}
				if (m_JointSpaceDampingDistrib != null && m_JointSpaceDampingDistrib.keys.Length != 0)
				{
					particle.m_JointSpaceDamping *= m_JointSpaceDampingDistrib.Evaluate(time);
				}
				if (m_XStiffnessDistrib != null && m_XStiffnessDistrib.keys.Length != 0)
				{
					particle.m_XStiffness *= m_XStiffnessDistrib.Evaluate(time);
				}
				if (m_YStiffnessDistrib != null && m_YStiffnessDistrib.keys.Length != 0)
				{
					particle.m_YStiffness *= m_YStiffnessDistrib.Evaluate(time);
				}
				if (m_ZStiffnessDistrib != null && m_ZStiffnessDistrib.keys.Length != 0)
				{
					particle.m_ZStiffness *= m_ZStiffnessDistrib.Evaluate(time);
				}
				if (m_ElasticityDistrib != null && m_ElasticityDistrib.keys.Length != 0)
				{
					particle.m_Elasticity *= m_ElasticityDistrib.Evaluate(time);
				}
				if (m_StiffnessDistrib != null && m_StiffnessDistrib.keys.Length != 0)
				{
					particle.m_Stiffness *= m_StiffnessDistrib.Evaluate(time);
				}
				if (m_InertDistrib != null && m_InertDistrib.keys.Length != 0)
				{
					particle.m_Inert *= m_InertDistrib.Evaluate(time);
				}
				if (m_RadiusDistrib != null && m_RadiusDistrib.keys.Length != 0)
				{
					particle.m_Radius *= m_RadiusDistrib.Evaluate(time);
				}
			}
			particle.m_Damping = Mathf.Clamp01(particle.m_Damping);
			particle.m_JointSpaceDamping = Mathf.Clamp01(particle.m_JointSpaceDamping);
			particle.m_Elasticity = Mathf.Clamp01(particle.m_Elasticity);
			particle.m_Stiffness = Mathf.Clamp01(particle.m_Stiffness);
			particle.m_Inert = Mathf.Clamp01(particle.m_Inert);
			particle.m_Radius = Mathf.Max(particle.m_Radius, 0f);
		}
	}

	private void InitTransforms()
	{
		for (int i = 0; i < m_Particles.Count; i++)
		{
			Particle particle = m_Particles[i];
			if (particle.m_Transform != null)
			{
				particle.m_Transform.localPosition = particle.m_InitLocalPosition;
				particle.m_Transform.localRotation = particle.m_InitLocalRotation;
			}
		}
	}

	private void ResetParticlesPosition()
	{
		for (int i = 0; i < m_Particles.Count; i++)
		{
			Particle particle = m_Particles[i];
			if (particle.m_Transform != null)
			{
				particle.m_Position = (particle.m_PrevPosition = particle.m_Transform.position);
				continue;
			}
			Transform transform = m_Particles[particle.m_ParentIndex].m_Transform;
			particle.m_Position = (particle.m_PrevPosition = transform.TransformPoint(particle.m_EndOffset));
		}
		m_ObjectPrevPosition = base.transform.position;
	}

	private void UpdateParticles1()
	{
		Vector3 gravity = m_Gravity;
		Vector3 normalized = m_Gravity.normalized;
		Vector3 lhs = m_Root.TransformDirection(m_LocalGravity);
		Vector3 vector = normalized * Mathf.Max(Vector3.Dot(lhs, normalized), 0f);
		gravity -= vector;
		gravity = timeScaleForDb * m_ObjectScale * (gravity + m_Force);
		for (int i = 0; i < m_Particles.Count; i++)
		{
			Particle particle = m_Particles[i];
			if (particle.m_ParentIndex >= 0)
			{
				Vector3 vector2 = particle.m_Position - particle.m_PrevPosition;
				particle.m_PrevPosition = particle.m_Position;
				particle.m_Position += vector2 * (1f - particle.m_Damping) + gravity;
			}
			else
			{
				particle.m_PrevPosition = particle.m_Position;
				particle.m_Position = particle.m_Transform.position;
			}
		}
	}

	private void UpdateParticles2()
	{
		Plane plane = default(Plane);
		float num = Mathf.Pow(timeScaleForDb, 0.8f);
		for (int i = 1; i < m_Particles.Count; i++)
		{
			Particle particle = m_Particles[i];
			Particle particle2 = m_Particles[particle.m_ParentIndex];
			float num2 = ((!(particle.m_Transform != null)) ? particle2.m_Transform.localToWorldMatrix.MultiplyVector(particle.m_EndOffset).magnitude : (particle2.m_Transform.position - particle.m_Transform.position).magnitude);
			float stiffness = particle.m_Stiffness;
			if (stiffness > 0f || particle.m_Elasticity > 0f || m_useSplitAxisStiffness)
			{
				Matrix4x4 localToWorldMatrix = particle2.m_Transform.localToWorldMatrix;
				localToWorldMatrix.SetColumn(3, particle2.m_Position);
				Vector3 localPosition = particle.m_Transform.localPosition;
				Vector3 vector = ((!(particle.m_Transform != null)) ? localToWorldMatrix.MultiplyPoint3x4(particle.m_EndOffset) : localToWorldMatrix.MultiplyPoint3x4(localPosition));
				Vector3 vector2 = vector - particle.m_Position;
				particle.m_Position += vector2 * Mathf.Clamp01(particle.m_Elasticity * timeScaleForDb);
				if (m_UseJointSpaceDamping)
				{
					Vector3 a = particle.m_Position - particle.m_PrevPosition;
					Vector3 b = particle.m_Transform.position - particle2.lastL2W.MultiplyPoint3x4(localPosition);
					particle.m_Position = particle.m_PrevPosition + Vector3.Lerp(a, b, Mathf.Clamp01(particle.m_JointSpaceDamping * num));
				}
				if (m_useSplitAxisStiffness)
				{
					float xStiffness = particle.m_XStiffness;
					float yStiffness = particle.m_YStiffness;
					float zStiffness = particle.m_ZStiffness;
					vector2 = vector - particle.m_Position;
					Transform transform = particle2.m_Transform;
					if (xStiffness > 0f)
					{
						Vector3 vector3 = Vector3.ProjectOnPlane(vector2, transform.right);
						float magnitude = vector3.magnitude;
						float num3 = num2 * (1f - xStiffness) * 2f;
						if (magnitude > num3)
						{
							particle.m_Position += vector3 * Mathf.Clamp01((magnitude - num3) / magnitude * timeScaleForDb);
						}
					}
					if (yStiffness > 0f)
					{
						Vector3 vector4 = Vector3.ProjectOnPlane(vector2, transform.up);
						float magnitude2 = vector4.magnitude;
						float num4 = num2 * (1f - yStiffness) * 2f;
						if (magnitude2 > num4)
						{
							particle.m_Position += vector4 * Mathf.Clamp01((magnitude2 - num4) / magnitude2 * timeScaleForDb);
						}
					}
					if (zStiffness > 0f)
					{
						Vector3 vector5 = Vector3.ProjectOnPlane(vector2, transform.forward);
						float magnitude3 = vector5.magnitude;
						float num5 = num2 * (1f - zStiffness) * 2f;
						if (magnitude3 > num5)
						{
							particle.m_Position += vector5 * Mathf.Clamp01((magnitude3 - num5) / magnitude3 * timeScaleForDb);
						}
					}
				}
				else if (stiffness > 0f)
				{
					vector2 = vector - particle.m_Position;
					float magnitude4 = vector2.magnitude;
					float num6 = num2 * (1f - stiffness) * 2f;
					if (magnitude4 > num6)
					{
						particle.m_Position += vector2 * Mathf.Clamp01((magnitude4 - num6) / magnitude4 * timeScaleForDb);
					}
				}
			}
			if (m_Colliders != null)
			{
				float particleRadius = particle.m_Radius * m_ObjectScale;
				for (int j = 0; j < m_Colliders.Count; j++)
				{
					DynamicBoneColliderBase dynamicBoneColliderBase = m_Colliders[j];
					if (dynamicBoneColliderBase != null && dynamicBoneColliderBase.enabled)
					{
						dynamicBoneColliderBase.Collide(ref particle.m_Position, particleRadius);
					}
				}
			}
			if (m_ExternalCollision)
			{
				float num7 = particle.m_Radius * m_ObjectScale * 1.5f;
				SphereCollider sharedSphereCollider = DynamicBoneManager.sharedSphereCollider;
				int num8 = Physics.OverlapSphereNonAlloc(particle.m_Position, num7 + 0.1f, particle.m_IntersectedColliders);
				if (num8 > 0)
				{
					sharedSphereCollider.enabled = true;
					sharedSphereCollider.center = particle.m_Position;
					sharedSphereCollider.radius = num7;
					for (int k = 0; k < num8; k++)
					{
						if (m_SelfCollisions || !IgnoredColliders.Contains(particle.m_IntersectedColliders[k]))
						{
							Collider collider = particle.m_IntersectedColliders[k];
							Transform transform2 = collider.transform;
							if (Physics.ComputePenetration(sharedSphereCollider, Vector3.zero, Quaternion.identity, collider, transform2.position, transform2.rotation, out var direction, out var distance))
							{
								particle.m_Position += direction * (Mathf.Min(distance, m_MaxCollisionSeparateForce) * m_CollisionSeparateForceMultiplier * timeScaleForDb);
							}
						}
					}
					sharedSphereCollider.enabled = false;
				}
			}
			if (m_FreezeAxis != 0)
			{
				switch (m_FreezeAxis)
				{
				case FreezeAxis.X:
					plane.SetNormalAndPosition(particle2.m_Transform.right, particle2.m_Position);
					break;
				case FreezeAxis.Y:
					plane.SetNormalAndPosition(particle2.m_Transform.up, particle2.m_Position);
					break;
				case FreezeAxis.Z:
					plane.SetNormalAndPosition(particle2.m_Transform.forward, particle2.m_Position);
					break;
				}
				particle.m_Position -= plane.normal * plane.GetDistanceToPoint(particle.m_Position);
			}
			Vector3 vector6 = particle2.m_Position - particle.m_Position;
			float magnitude5 = vector6.magnitude;
			if (magnitude5 > 0f)
			{
				particle.m_Position += vector6 * ((magnitude5 - num2) / magnitude5);
			}
			if (m_UseJointSpaceDamping)
			{
				particle2.lastL2W = particle2.m_Transform.localToWorldMatrix;
			}
		}
	}

	private void SkipUpdateParticles()
	{
		for (int i = 0; i < m_Particles.Count; i++)
		{
			Particle particle = m_Particles[i];
			if (particle.m_ParentIndex >= 0)
			{
				particle.m_PrevPosition += m_ObjectMove;
				particle.m_Position += m_ObjectMove;
				Particle particle2 = m_Particles[particle.m_ParentIndex];
				float num = ((!(particle.m_Transform != null)) ? particle2.m_Transform.localToWorldMatrix.MultiplyVector(particle.m_EndOffset).magnitude : (particle2.m_Transform.position - particle.m_Transform.position).magnitude);
				float num2 = Mathf.Lerp(1f, particle.m_Stiffness, m_Weight);
				if (num2 > 0f)
				{
					Matrix4x4 localToWorldMatrix = particle2.m_Transform.localToWorldMatrix;
					localToWorldMatrix.SetColumn(3, particle2.m_Position);
					Vector3 vector = ((!(particle.m_Transform != null)) ? localToWorldMatrix.MultiplyPoint3x4(particle.m_EndOffset) : localToWorldMatrix.MultiplyPoint3x4(particle.m_Transform.localPosition));
					Vector3 vector2 = vector - particle.m_Position;
					float magnitude = vector2.magnitude;
					float num3 = num * (1f - num2) * 2f;
					if (magnitude > num3)
					{
						particle.m_Position += vector2 * ((magnitude - num3) / magnitude);
					}
				}
				Vector3 vector3 = particle2.m_Position - particle.m_Position;
				float magnitude2 = vector3.magnitude;
				if (magnitude2 > 0f)
				{
					particle.m_Position += vector3 * ((magnitude2 - num) / magnitude2);
				}
			}
			else
			{
				particle.m_PrevPosition = particle.m_Position;
				particle.m_Position = particle.m_Transform.position;
			}
		}
	}

	private static Vector3 MirrorVector(Vector3 v, Vector3 axis)
	{
		return v - axis * (Vector3.Dot(v, axis) * 2f);
	}

	private void ApplyParticlesToTransforms()
	{
		for (int i = 1; i < m_Particles.Count; i++)
		{
			Particle particle = m_Particles[i];
			Particle particle2 = m_Particles[particle.m_ParentIndex];
			if (particle2.m_Transform.childCount <= 1)
			{
				Vector3 direction = ((!(particle.m_Transform != null)) ? particle.m_EndOffset : particle.m_Transform.localPosition);
				Vector3 toDirection = particle.m_Position - particle2.m_Position;
				Quaternion quaternion = Quaternion.FromToRotation(particle2.m_Transform.TransformDirection(direction), toDirection);
				particle2.m_Transform.rotation = quaternion * particle2.m_Transform.rotation;
			}
			if (particle.m_Transform != null)
			{
				particle.m_Transform.position = particle.m_Position;
			}
		}
	}
}
