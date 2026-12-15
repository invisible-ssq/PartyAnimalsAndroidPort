using System.Collections.Generic;
using MeshSlowMotion;
using UnityEngine;

namespace Recreate.Scripts.SlowMotion;

public class SlowMotionHelper
{
	private readonly string m_Name;

	private readonly List<Vector3> m_PositionBuf;

	private readonly List<Quaternion> m_RotationBuf;

	public SlowMotionHelper(string name)
	{
		m_Name = name;
		m_PositionBuf = new List<Vector3>();
		m_RotationBuf = new List<Quaternion>();
	}

	public void MyFixedUpdate(ref Vector3 position, ref Quaternion rotation)
	{
		if (SlowMotionManager.Singleton != null && SlowMotionManager.Singleton.isJustSwitched)
		{
			OnSlowMotionSwitched(position, rotation);
		}
		if (SlowMotionManager.Singleton != null && SlowMotionManager.Singleton.isSlowMotion && !SlowMotionManager.Singleton.IsUsingTimeScale)
		{
			StepSlowMotion(ref position, ref rotation);
		}
	}

	private void OnSlowMotionSwitched(Vector3 position, Quaternion rotation)
	{
		if (SlowMotionManager.Singleton.isSlowMotion && !SlowMotionManager.Singleton.IsUsingTimeScale)
		{
			m_PositionBuf.Clear();
			m_RotationBuf.Clear();
			m_PositionBuf.Add(position);
			m_RotationBuf.Add(rotation);
		}
	}

	private void StepSlowMotion(ref Vector3 position, ref Quaternion rotation)
	{
		if (m_PositionBuf.Count == 0)
		{
			Debug.LogFormat("[SlowMotionHelper] add fake slow motion data on {0}", m_Name);
			for (int i = 0; (float)i <= SlowMotionManager.Singleton.smPlayCount; i++)
			{
				m_PositionBuf.Add(new Vector3(10000f, 10000f, 0f));
				m_RotationBuf.Add(Quaternion.identity);
			}
		}
		m_PositionBuf.Add(position);
		m_RotationBuf.Add(rotation);
		int playIdx = SlowMotionManager.Singleton.playIdx;
		float percent = SlowMotionManager.Singleton.percent;
		if (playIdx < m_PositionBuf.Count - 1)
		{
			if (Vector3.Distance(m_PositionBuf[playIdx + 1], m_PositionBuf[playIdx]) > 2f)
			{
				position = m_PositionBuf[playIdx + 1];
				rotation = m_RotationBuf[playIdx + 1];
			}
			else
			{
				position = percent * (m_PositionBuf[playIdx + 1] - m_PositionBuf[playIdx]) + m_PositionBuf[playIdx];
				rotation = Quaternion.Slerp(m_RotationBuf[playIdx], m_RotationBuf[playIdx + 1], percent);
			}
		}
	}
}
