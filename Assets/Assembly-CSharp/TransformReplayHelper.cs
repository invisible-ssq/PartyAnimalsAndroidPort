using Replay;
using UnityEngine;

public class TransformReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private Vector3 m_InitPos;

	private Quaternion m_InitRot;

	private Vector3[] m_Positions;

	private Quaternion[] m_Rotations;

	private Vector3[] m_Scales;

	private Vector3 m_LastVel;

	private Vector3 m_LastAngVel;

	private ReplayManager m_Manager;

	private Rigidbody m_Rigidbody;

	private bool m_HasRigidbody;

	private bool m_IsKenematicBeforeReplay;

	private CollisionDetectionMode m_OriginCollisionMode;

	private bool m_IsLastFixedUpdateInReplaying;

	private bool m_IsStarted;

	private Transform m_Transform;

	private SkinTransformUpdater m_Updater;

	private bool m_hasUpdater;

	private void Awake()
	{
		m_Transform = base.transform;
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void Start()
	{
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_Rigidbody = GetComponent<Rigidbody>();
		m_HasRigidbody = m_Rigidbody != null;
		m_Updater = GetComponent<SkinTransformUpdater>();
		m_IsStarted = true;
		if (m_Manager == null || !m_Manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
			return;
		}
		m_Positions = new Vector3[GlobalVariables.kReplayFixUpdateLength];
		m_Rotations = new Quaternion[GlobalVariables.kReplayFixUpdateLength];
		m_Scales = new Vector3[GlobalVariables.kReplayFixUpdateLength];
		if (m_InitPos != Vector3.zero)
		{
			for (int i = 0; i < m_Positions.Length; i++)
			{
				m_Positions[i] = m_InitPos;
				m_Rotations[i] = m_InitRot;
				m_Scales[i] = Vector3.one;
			}
		}
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void OnReplayStateChanged()
	{
		if (m_HasRigidbody)
		{
			if (m_Manager.isReplaying)
			{
				m_IsKenematicBeforeReplay = m_Rigidbody.isKinematic;
				if (!m_IsKenematicBeforeReplay)
				{
					m_LastVel = m_Rigidbody.velocity;
					m_LastAngVel = m_Rigidbody.angularVelocity;
					SetRigidbodyKinematic(isKinematic: true);
				}
			}
			else if (!m_IsKenematicBeforeReplay)
			{
				SetRigidbodyKinematic(isKinematic: false);
				PhysicsHelperUtil.SetRigidbodyVelocity(m_Rigidbody, m_LastVel);
				m_Rigidbody.angularVelocity = m_LastAngVel;
			}
		}
		if (m_Manager.isReplaying)
		{
			if (m_Updater != null)
			{
				m_Updater.isInReplay = true;
			}
			if (m_HasRigidbody)
			{
				m_Positions[m_Manager.recordIdx] = m_Transform.position;
				m_Rotations[m_Manager.recordIdx] = m_Transform.rotation;
			}
			else
			{
				m_Positions[m_Manager.recordIdx] = m_Transform.localPosition;
				m_Rotations[m_Manager.recordIdx] = m_Transform.localRotation;
			}
			m_Scales[m_Manager.recordIdx] = m_Transform.localScale;
		}
		else
		{
			if (m_Updater != null)
			{
				m_Updater.isInReplay = false;
			}
			if (m_HasRigidbody)
			{
				m_Transform.position = m_Positions[m_Manager.replayCurIdx];
				m_Transform.rotation = m_Rotations[m_Manager.replayCurIdx];
			}
			else
			{
				m_Transform.localPosition = m_Positions[m_Manager.replayCurIdx];
				m_Transform.localRotation = m_Rotations[m_Manager.replayCurIdx];
			}
			m_Transform.localScale = m_Scales[m_Manager.replayCurIdx];
		}
	}

	private void GreenFixedUpdate()
	{
		if (!m_IsStarted)
		{
			return;
		}
		if (m_IsLastFixedUpdateInReplaying != m_Manager.isReplaying)
		{
			OnReplayStateChanged();
		}
		m_IsLastFixedUpdateInReplaying = m_Manager.isReplaying;
		int replayCurIdx = m_Manager.replayCurIdx;
		int replayNextIdx = m_Manager.replayNextIdx;
		float percentage = m_Manager.percentage;
		if (m_Manager.isReplaying)
		{
			if (replayCurIdx == m_Manager.recordIdx)
			{
				if (m_HasRigidbody)
				{
					m_Transform.position = m_Positions[replayCurIdx];
					m_Transform.rotation = m_Rotations[replayCurIdx];
				}
				else
				{
					m_Transform.localPosition = m_Positions[replayCurIdx];
					m_Transform.localRotation = m_Rotations[replayCurIdx];
				}
				m_Transform.localScale = m_Scales[replayCurIdx];
				return;
			}
			Vector3 vector = m_Positions[replayNextIdx] - m_Positions[replayCurIdx];
			Vector3 vector2 = vector * percentage + m_Positions[replayCurIdx];
			Quaternion normalized = Quaternion.Slerp(m_Rotations[replayCurIdx], m_Rotations[replayNextIdx], percentage).normalized;
			if (m_HasRigidbody)
			{
				if (vector.sqrMagnitude < 8f)
				{
					m_Rigidbody.MovePosition(vector * percentage + m_Positions[replayCurIdx]);
				}
				m_Rigidbody.MoveRotation(Quaternion.Slerp(m_Rotations[replayCurIdx], m_Rotations[replayNextIdx], percentage).normalized);
			}
			else if (m_Updater != null)
			{
				m_Updater.SetReplayTransform(vector2, normalized);
			}
			else
			{
				if (vector.sqrMagnitude < 8f)
				{
					m_Transform.localPosition = vector2;
				}
				m_Transform.localRotation = normalized;
			}
			m_Transform.localScale = (m_Scales[replayNextIdx] - m_Scales[replayCurIdx]) * percentage + m_Scales[replayCurIdx];
		}
		else
		{
			if (m_HasRigidbody)
			{
				m_Positions[m_Manager.recordIdx] = m_Transform.position;
				m_Rotations[m_Manager.recordIdx] = m_Transform.rotation;
			}
			else
			{
				m_Positions[m_Manager.recordIdx] = m_Transform.localPosition;
				m_Rotations[m_Manager.recordIdx] = m_Transform.localRotation;
			}
			m_Scales[m_Manager.recordIdx] = m_Transform.localScale;
		}
	}

	private void SetRigidbodyKinematic(bool isKinematic)
	{
		if (m_Rigidbody != null)
		{
			if (isKinematic)
			{
				m_OriginCollisionMode = m_Rigidbody.collisionDetectionMode;
				m_Rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
				m_Rigidbody.isKinematic = true;
			}
			else
			{
				m_Rigidbody.isKinematic = false;
				m_Rigidbody.collisionDetectionMode = m_OriginCollisionMode;
			}
		}
	}

	public void SetInitPos(Vector3 pos, Quaternion rot)
	{
		m_InitPos = pos;
		m_InitRot = rot;
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		GreenFixedUpdate();
	}
}
