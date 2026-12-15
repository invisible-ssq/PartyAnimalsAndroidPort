#define ENABLE_PROFILER
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

namespace Network;

public class EntityPriorityCalculator
{
	private class ConnectionState
	{
		public int lastFrameCount = -100;

		public Plane[] planes;

		public bool characterAlwaysSyncState = false;
	}

	private float m_MinPriority = -1000f;

	private float m_MaxPriority = 50f;

	private float m_NearPlane = 0.01f;

	private float m_FarPlane = 1000f;

	private float m_Fov = 90f;

	private float m_Aspect = 1.7777778f;

	private int m_FrameCount;

	private Dictionary<BoltConnection, LastPriorityInfo> m_LastPriorityInfos = new Dictionary<BoltConnection, LastPriorityInfo>();

	private Dictionary<BoltConnection, ConnectionState> m_ConnectionStates = new Dictionary<BoltConnection, ConnectionState>();

	private const int kLastBoundsBufferSize = 2;

	public float CalculatePriorityForConnection(BoltConnection connection, int skipped, Vector3 position, Bounds bounds, bool always, int fixedFrameCount)
	{
		Profiler.BeginSample("EntityPriorityCalculator.Calculate");
		float maxPriority = m_MaxPriority;
		m_FrameCount = fixedFrameCount;
		Profiler.EndSample();
		return maxPriority;
	}
}
