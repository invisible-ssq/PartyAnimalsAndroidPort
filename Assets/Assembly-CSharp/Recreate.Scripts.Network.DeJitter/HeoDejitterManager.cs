using System;
using System.Collections.Generic;
using Network;
using UnityEngine;

namespace Recreate.Scripts.Network.DeJitter;

public class HeoDejitterManager : MonoBehaviour
{
	private static int s_MaxBufSize = 15;

	private static int s_MinBufSize = 6;

	public bool isDebugEnabled;

	private int m_OldPacketCount;

	private int m_OldFrameCount;

	private int m_AllFrameGapCount;

	private int m_FixedUpdateCount;

	private int m_RemoteFrameCount;

	private int m_OptimalBufSize = 6;

	private float m_Step;

	private readonly Queue<KeyValuePair<int, int>> m_PacketSteps = new Queue<KeyValuePair<int, int>>();

	private KeyValuePair<int, int>? m_PacketStep;

	private int m_SmoothCount;

	private int m_SmoothMinBufSize;

	private int m_MaxFrameGap;

	private int m_AvgFrameGap;

	private int m_FrameGap;

	private int m_GapCount;

	private long m_GapSum;

	private long m_GapSquareSum;

	private float m_FrameGapVariance;

	private int m_PacketDiff;

	public static HeoDejitterManager Singleton { get; private set; }

	private void Awake()
	{
		if (Singleton != null)
		{
			Debug.LogErrorFormat("[HeoSmoothManager](Awake) Duplicated HeoDejitterManager");
			UnityEngine.Object.Destroy(this);
		}
		Singleton = this;
		DejitterManager.Singleton.bufTargetSize = 1f;
	}

	private void FixedUpdate()
	{
		if (ClientManager.currentConnection == null)
		{
			return;
		}
		int packetsReceived = ClientManager.currentConnection._packetsReceived;
		int num = ClientManager.currentConnection.RemoteFrame + ClientManager.currentConnection.DejitterFrames;
		if (packetsReceived > m_OldPacketCount)
		{
			if (m_OldPacketCount > 0)
			{
				m_PacketDiff = packetsReceived - m_OldPacketCount;
				m_FrameGap = num - m_OldFrameCount;
				if (m_FrameGap > m_MaxFrameGap)
				{
					m_MaxFrameGap = m_FrameGap;
				}
				if (m_FixedUpdateCount > 200)
				{
					m_GapCount++;
					m_GapSum += m_FrameGap;
					m_GapSquareSum += m_FrameGap * m_FrameGap;
					m_AvgFrameGap = (int)(m_GapSum / m_GapCount);
					m_FrameGapVariance = ((float)m_GapSquareSum - (float)(m_GapSum * m_GapSum) / (float)m_GapCount) / (float)m_GapCount;
				}
				if (m_FrameGap > m_OptimalBufSize)
				{
					m_FrameGap = m_OptimalBufSize;
				}
				m_PacketSteps.Enqueue(new KeyValuePair<int, int>(m_PacketDiff, m_FrameGap));
			}
			m_OldPacketCount = packetsReceived;
			m_OldFrameCount = num;
		}
		DejitterManager.Singleton.interpolationCount = 0;
		if (m_PacketSteps.Count > 0 || m_PacketStep.HasValue)
		{
			if (!m_PacketStep.HasValue)
			{
				m_PacketStep = m_PacketSteps.Dequeue();
			}
			KeyValuePair<int, int> value = m_PacketStep.Value;
			if (value.Key - 1 == 0)
			{
				DejitterManager.Singleton.interpolationCount = value.Value;
				m_PacketStep = null;
			}
			else
			{
				m_PacketStep = new KeyValuePair<int, int>(value.Key - 1, value.Value);
			}
		}
		DejitterManager.Singleton.bufTargetSize += DejitterManager.Singleton.interpolationCount;
		m_RemoteFrameCount += DejitterManager.Singleton.interpolationCount;
		if ((int)DejitterManager.Singleton.bufTargetSize > 3 * m_OptimalBufSize)
		{
			m_Step = 2f;
		}
		else if ((int)DejitterManager.Singleton.bufTargetSize > m_OptimalBufSize)
		{
			m_Step = 1.1f;
		}
		else
		{
			m_Step = ((DejitterManager.Singleton.bufTargetSize >= 1f) ? 1f : 0f);
		}
		DejitterManager.Singleton.bufTargetSize -= m_Step;
		m_FixedUpdateCount++;
		if (m_FixedUpdateCount > 0 && m_FixedUpdateCount % 6000 == 0)
		{
			m_OptimalBufSize = m_AvgFrameGap + (int)Math.Ceiling(m_FrameGapVariance);
			if (m_OptimalBufSize > s_MaxBufSize)
			{
				m_OptimalBufSize = s_MaxBufSize;
			}
			if (m_OptimalBufSize < s_MinBufSize)
			{
				m_OptimalBufSize = s_MinBufSize;
			}
		}
	}

	private void OnGUI()
	{
		if (isDebugEnabled)
		{
			GUIStyle gUIStyle = new GUIStyle
			{
				fontSize = 30,
				normal = 
				{
					textColor = Color.red
				}
			};
			GUIStyle gUIStyle2 = new GUIStyle
			{
				fontSize = 30,
				normal = 
				{
					textColor = Color.blue
				}
			};
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 540, 300f, 20f), $"CalculatedRemoteFrames = {m_RemoteFrameCount}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 500, 300f, 20f), $"ReceivedRemoteFrame = {ClientManager.currentConnection.RemoteFrame}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 460, 300f, 20f), $"interpolationCount = {DejitterManager.Singleton.interpolationCount}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 420, 300f, 20f), $"m_PacketDiff = {m_PacketDiff}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 380, 300f, 20f), $"FrameGap = {m_FrameGap}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 340, 300f, 20f), $"OptimalBufSize = {m_OptimalBufSize}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 300, 300f, 20f), $"CurrentBufSize = {DejitterManager.Singleton.bufTargetSize:N}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 260, 300f, 20f), $"Step = {m_Step:N}", (m_Step == 1f) ? gUIStyle2 : gUIStyle);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 220, 300f, 20f), $"GapVariance = {m_FrameGapVariance:N}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 180, 300f, 20f), $"FrameGap = {m_FrameGap}", gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 140, 300f, 20f), $"FixedUpdateCount = {m_FixedUpdateCount}", gUIStyle2);
		}
	}

	private void OnDestroy()
	{
		if (Singleton == this)
		{
			Singleton = null;
		}
		else
		{
			Debug.LogErrorFormat("[HeoSmoothManager](OnDestroy) Duplicated HeoSmootherManager");
		}
		DejitterManager.Singleton.interpolationCount = 0;
		DejitterManager.Singleton.bufTargetSize = 0f;
	}
}
