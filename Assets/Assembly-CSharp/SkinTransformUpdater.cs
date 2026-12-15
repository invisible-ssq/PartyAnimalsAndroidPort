using System;
using System.Collections.Generic;
using MeshSlowMotion;
using Recreate.Scripts.Network.DeJitter;
using UnityEngine;

public class SkinTransformUpdater : MonoBehaviour
{
	private static float s_fakePositionValue = 1000000f;

	private bool m_TeleportedInSlowMotion;

	private bool m_IsTargetSet;

	private Vector3 m_LastPosition;

	private Vector3 m_CurrentPosition;

	private Quaternion m_LastRotation;

	private Quaternion m_CurrentRotation;

	private float m_UpdateTimeOffset;

	private int m_FixedUpdateDiff;

	private bool m_IsForcedPosition;

	private Vector3 m_ForcedPosition;

	private Quaternion m_ForceRotation;

	private bool m_IsFirstFrame = true;

	private List<Vector3> m_PositionBuf;

	private List<Quaternion> m_RotationBuf;

	private bool m_IsFrozen;

	private bool m_DisableMeshSmooth = false;

	private TransformDeJitterBuffer m_Buffer;

	private Transform m_myTransform;

	private Vector3 m_ReplayPosition;

	private Quaternion m_ReplayRotation;

	public Transform partToFollow { get; set; }

	public bool willTeleport { get; private set; }

	public bool isInReplay { get; set; }

	private Transform myTransform
	{
		get
		{
			if ((object)m_myTransform == null)
			{
				m_myTransform = base.transform;
			}
			return m_myTransform;
		}
	}

	private void OnSlowMotionSwitched()
	{
		if (SlowMotionManager.Singleton.isSlowMotion && !SlowMotionManager.Singleton.IsUsingTimeScale)
		{
			m_PositionBuf.Clear();
			m_RotationBuf.Clear();
			m_PositionBuf.Add(m_CurrentPosition);
			m_RotationBuf.Add(m_CurrentRotation);
		}
		m_TeleportedInSlowMotion = false;
	}

	public void SetReplayTransform(Vector3 position, Quaternion rotation)
	{
		m_ReplayPosition = position;
		m_ReplayRotation = rotation;
	}

	public void ForcePositionAndRotation(Vector3 position, Quaternion rotation)
	{
		m_IsForcedPosition = true;
		m_ForcedPosition = position;
		m_ForceRotation = rotation;
	}

	public void ResetPositionAndRotation()
	{
		m_IsForcedPosition = false;
		myTransform.localPosition = partToFollow.localPosition;
		myTransform.localRotation = partToFollow.localRotation;
	}

	public void Freeze()
	{
		m_IsFrozen = true;
	}

	public void Unfreeze()
	{
		m_IsFrozen = false;
	}

	private void Awake()
	{
		m_PositionBuf = new List<Vector3>();
		m_RotationBuf = new List<Quaternion>();
		if (m_DisableMeshSmooth)
		{
			SingletonMonoBehaviour<MotionSmootherManager>.singleton.RegisterTransform(base.transform);
		}
	}

	public void FixedUpdateClientLogic()
	{
		if (partToFollow == null)
		{
			m_Buffer = null;
			return;
		}
		m_IsTargetSet = true;
		m_FixedUpdateDiff++;
		Vector3 localPosition = partToFollow.localPosition;
		Quaternion localRotation = partToFollow.localRotation;
		if (isInReplay)
		{
			m_LastPosition = m_CurrentPosition;
			m_LastRotation = m_CurrentRotation;
			m_CurrentPosition = m_ReplayPosition;
			m_CurrentRotation = m_ReplayRotation;
		}
		else
		{
			if (m_Buffer == null)
			{
				m_Buffer = new TransformDeJitterBuffer(localPosition, localRotation, base.name);
				m_Buffer.CalcValueInFixedUpdate(localPosition, localRotation);
				m_LastPosition = m_CurrentPosition;
				m_LastRotation = m_CurrentRotation;
				m_CurrentPosition = localPosition;
				m_CurrentRotation = localRotation;
			}
			else
			{
				m_Buffer.CalcValueInFixedUpdate(localPosition, localRotation);
				m_LastPosition = m_CurrentPosition;
				m_LastRotation = m_CurrentRotation;
				m_CurrentPosition = m_Buffer.position;
				m_CurrentRotation = m_Buffer.rotation;
			}
			if (SlowMotionManager.Singleton != null && SlowMotionManager.Singleton.isJustSwitched)
			{
				OnSlowMotionSwitched();
			}
			if (SlowMotionManager.Singleton != null && SlowMotionManager.Singleton.isSlowMotion && !SlowMotionManager.Singleton.IsUsingTimeScale)
			{
				StepSlowMotion();
			}
		}
		willTeleport = ShouldTeleport(m_CurrentPosition, m_LastPosition);
		if (!m_IsForcedPosition && !m_IsFrozen && !willTeleport)
		{
			myTransform.localPosition = m_CurrentPosition;
			myTransform.localRotation = m_CurrentRotation;
		}
	}

	public void UpdateLogic()
	{
		if (!m_IsTargetSet)
		{
			return;
		}
		if (m_IsForcedPosition)
		{
			Vector3 forcedPosition = m_ForcedPosition;
			Quaternion forceRotation = m_ForceRotation;
			myTransform.SetPositionAndRotation(forcedPosition, forceRotation);
		}
		else
		{
			if (m_IsFrozen)
			{
				return;
			}
			if (m_DisableMeshSmooth)
			{
				m_FixedUpdateDiff = 0;
				return;
			}
			m_UpdateTimeOffset = (float)m_FixedUpdateDiff * Time.fixedDeltaTime + m_UpdateTimeOffset - Time.deltaTime;
			if (m_UpdateTimeOffset > Time.fixedDeltaTime)
			{
				m_UpdateTimeOffset = Time.fixedDeltaTime;
			}
			else if (m_UpdateTimeOffset < 0f)
			{
				m_UpdateTimeOffset = 0f;
			}
			if (m_IsFirstFrame)
			{
				m_IsFirstFrame = false;
			}
			else if (Vector3.Distance(m_CurrentPosition, m_LastPosition) > 2f)
			{
				myTransform.localPosition = m_LastPosition;
				myTransform.localRotation = m_LastRotation;
			}
			else
			{
				float num = (Time.fixedDeltaTime - m_UpdateTimeOffset) / Time.fixedDeltaTime;
				myTransform.localPosition = num * (m_CurrentPosition - m_LastPosition) + m_LastPosition;
				myTransform.localRotation = Quaternion.Slerp(m_LastRotation, m_CurrentRotation, num);
			}
			m_FixedUpdateDiff = 0;
		}
	}

	private void OnDestroy()
	{
		if (m_DisableMeshSmooth && SingletonMonoBehaviour<MotionSmootherManager>.singleton != null)
		{
			SingletonMonoBehaviour<MotionSmootherManager>.singleton.RemoveTransform(base.transform);
		}
	}

	private void StepSlowMotion()
	{
		if (m_PositionBuf.Count == 0)
		{
			Debug.LogFormat("[SkinTransformUpdater] add fake slow motion data on {0}", base.name);
			for (int i = 0; (float)i <= SlowMotionManager.Singleton.smPlayCount; i++)
			{
				m_PositionBuf.Add(new Vector3(10000f, 10000f, 0f));
				m_RotationBuf.Add(Quaternion.identity);
			}
		}
		m_PositionBuf.Add(m_CurrentPosition);
		m_RotationBuf.Add(m_CurrentRotation);
		int playIdx = SlowMotionManager.Singleton.playIdx;
		float percent = SlowMotionManager.Singleton.percent;
		float nextStep = SlowMotionManager.Singleton.nextStep;
		if (playIdx >= m_PositionBuf.Count - 1)
		{
			return;
		}
		for (int j = 0; (double)j < Math.Ceiling(nextStep); j++)
		{
			if (m_TeleportedInSlowMotion)
			{
				willTeleport = false;
				break;
			}
			if (playIdx + j + 1 >= m_PositionBuf.Count)
			{
				willTeleport = false;
				break;
			}
			if (ShouldTeleport(m_PositionBuf[playIdx + j + 1], m_PositionBuf[playIdx + j]))
			{
				if ("Body_hip".Equals(base.name) && base.transform.parent != null)
				{
					Debug.LogFormat("[SkinTransformUpdater] {0} will teleport in next frame, current position {1}, next position {2}, playIdx = {3}, nextStep = {4}", base.transform.parent.name, m_PositionBuf[playIdx + j], m_PositionBuf[playIdx + j + 1], playIdx, nextStep);
				}
				willTeleport = true;
				m_TeleportedInSlowMotion = true;
				break;
			}
		}
		if (Vector3.Distance(m_PositionBuf[playIdx + 1], m_PositionBuf[playIdx]) > 2f)
		{
			m_CurrentPosition = m_PositionBuf[playIdx + 1];
			m_CurrentRotation = m_RotationBuf[playIdx + 1];
		}
		else
		{
			m_CurrentPosition = percent * (m_PositionBuf[playIdx + 1] - m_PositionBuf[playIdx]) + m_PositionBuf[playIdx];
			m_CurrentRotation = Quaternion.Slerp(m_RotationBuf[playIdx], m_RotationBuf[playIdx + 1], percent);
		}
	}

	private bool ShouldTeleport(Vector3 a, Vector3 b)
	{
		Vector3 vector = new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
		return Vector3.SqrMagnitude(vector) > 4f;
	}
}
