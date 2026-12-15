using UnityEngine;

namespace Replay;

public class CameraTransformReplayHelper : MonoBehaviour
{
	private Vector3[] m_Positions;

	private Quaternion[] m_Rotations;

	private float[] m_SampleDeltaTime;

	private ReplayManager m_Manager;

	private bool m_IsLastFixedUpdateInReplaying;

	private bool m_IsStarted;

	private Transform m_Transform;

	private Vector3 m_Velocity;

	private bool m_IsReplayEnabled;

	private Vector3[] m_SampledPositions = new Vector3[15];

	private Quaternion[] m_SampledRotations = new Quaternion[15];

	private float[] m_SampledTimes = new float[15];

	private float m_LastLateUpdateTime;

	private float m_LastFixedTime;

	private CamHolderRotator m_CamHolderRotator;

	private const int kInterpolateSamples = 15;

	public bool isReplayEnabled
	{
		set
		{
			m_IsReplayEnabled = value;
		}
	}

	private void Start()
	{
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_IsStarted = true;
		if (m_Manager == null || !m_Manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
		}
		else
		{
			m_Positions = new Vector3[GlobalVariables.kReplayFixUpdateLength];
			m_Rotations = new Quaternion[GlobalVariables.kReplayFixUpdateLength];
			m_SampleDeltaTime = new float[GlobalVariables.kReplayFixUpdateLength];
		}
		m_Transform = base.transform;
		m_CamHolderRotator = GetComponent<CamHolderRotator>();
	}

	private void FixedUpdate()
	{
		m_LastFixedTime = Time.fixedTime;
		if (m_IsStarted)
		{
			if (m_IsLastFixedUpdateInReplaying != m_Manager.isReplaying)
			{
				OnReplayStateChanged();
			}
			m_IsLastFixedUpdateInReplaying = m_Manager.isReplaying;
			if (!m_Manager.isReplaying)
			{
				m_Positions[m_Manager.recordIdx] = m_Transform.position;
				m_Rotations[m_Manager.recordIdx] = m_Transform.rotation;
				m_SampleDeltaTime[m_Manager.recordIdx] = m_LastFixedTime - m_LastLateUpdateTime;
			}
		}
	}

	private void LateUpdate()
	{
		if (m_CamHolderRotator != null && m_CamHolderRotator.currentDebugState != CamHolderRotator.DebugState.Normal)
		{
			return;
		}
		m_LastLateUpdateTime = Time.time;
		if (m_IsReplayEnabled && m_Manager.isReplaying)
		{
			int replayCurIdx = m_Manager.replayCurIdx;
			if (replayCurIdx == m_Manager.recordIdx)
			{
				m_Transform.position = m_Positions[replayCurIdx];
				m_Transform.rotation = m_Rotations[replayCurIdx];
			}
			else
			{
				TakeSamples();
				ResetTransform();
			}
		}
	}

	private void TakeSamples()
	{
		int replayCurIdx = m_Manager.replayCurIdx;
		int num = 7;
		for (int i = 0; i < 15; i++)
		{
			int value = replayCurIdx + i - num;
			value = Mathf.Clamp(value, 0, GlobalVariables.kReplayFixUpdateLength - 1);
			m_SampledTimes[i] = (float)(value - replayCurIdx) * Time.fixedDeltaTime - m_SampleDeltaTime[value];
			m_SampledPositions[i] = m_Positions[value];
			m_SampledRotations[i] = m_Rotations[value];
		}
	}

	private void ResetTransform()
	{
		float num = (m_LastLateUpdateTime - m_LastFixedTime) * m_Manager.replaySpeed;
		float num2 = m_Manager.percentage * Time.fixedDeltaTime;
		num2 += num;
		int num3 = 7;
		float num4 = m_SampledTimes[num3];
		int num5 = num3 - 1;
		while (num5 > 0 && !(Mathf.Abs(num4 - m_SampledTimes[num5]) > Time.fixedDeltaTime / 4f))
		{
			num5--;
		}
		int i;
		for (i = num3 + 1; i < 14 && !(Mathf.Abs(num4 - m_SampledTimes[i]) > Time.fixedDeltaTime / 4f); i++)
		{
		}
		float num6 = m_SampledTimes[num5];
		float num7 = m_SampledTimes[i];
		if (!Mathf.Approximately(num7, num6))
		{
			float t = (num2 - num6) / (num7 - num6);
			m_Transform.rotation = Quaternion.SlerpUnclamped(m_SampledRotations[num5], m_SampledRotations[i], t);
			if (Mathf.Approximately(num6, num4) || Mathf.Approximately(num4, num7))
			{
				m_Transform.position = Vector3.LerpUnclamped(m_SampledPositions[num5], m_SampledPositions[i], t);
			}
			else
			{
				m_Transform.position = QuadraticInterpolation(num5, num3, i, num2);
			}
		}
		else
		{
			m_Transform.position = m_SampledPositions[num3];
			m_Transform.rotation = m_SampledRotations[num3];
		}
	}

	private void OnReplayStateChanged()
	{
		if (m_Manager.isReplaying)
		{
			if (m_IsReplayEnabled)
			{
				m_Positions[m_Manager.recordIdx] = m_Transform.position;
				m_Rotations[m_Manager.recordIdx] = m_Transform.rotation;
				m_SampleDeltaTime[m_Manager.recordIdx] = Time.fixedTime - Time.time;
			}
		}
		else if (m_IsReplayEnabled)
		{
			m_Transform.position = m_Positions[m_Manager.replayCurIdx];
			m_Transform.rotation = m_Rotations[m_Manager.replayCurIdx];
		}
	}

	private Vector3 QuadraticInterpolation(int i0, int i1, int i2, float t)
	{
		Vector3 vector = m_SampledPositions[i0];
		Vector3 vector2 = (m_SampledPositions[i1] - m_SampledPositions[i0]) / (m_SampledTimes[i1] - m_SampledTimes[i0]);
		Vector3 vector3 = (m_SampledPositions[i2] - m_SampledPositions[i1]) / (m_SampledTimes[i2] - m_SampledTimes[i1]);
		Vector3 vector4 = (vector3 - vector2) / (m_SampledTimes[i2] - m_SampledTimes[i0]);
		return vector + vector2 * (t - m_SampledTimes[i0]) + vector4 * (t - m_SampledTimes[i0]) * (t - m_SampledTimes[i1]);
	}
}
