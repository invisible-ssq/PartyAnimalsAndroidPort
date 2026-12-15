using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Network.OrchestratorAgent;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class PingRoomAsyncTask : AsyncTask<IPEndPoint, int>
{
	private static int s_pingPort = 5758;

	private readonly UdpClient m_UdpClient;

	private readonly HeoGameProperty m_RoomProperty;

	private IPEndPoint m_Target;

	public PingRoomAsyncTask(HeoGameProperty roomProperty)
	{
		m_UdpClient = new UdpClient(0)
		{
			Client = 
			{
				ReceiveTimeout = 500
			}
		};
		m_RoomProperty = roomProperty;
	}

	public void Start()
	{
		base.Execute(new IPEndPoint(IPAddress.Parse(m_RoomProperty.ip), s_pingPort));
	}

	public override void Execute(params IPEndPoint[] ipEndPoints)
	{
		throw new InvalidOperationException($"Please use {GetType().Name}.Start() instead");
	}

	protected override int DoInBackground(params IPEndPoint[] param)
	{
		m_UdpClient.Connect(param[0]);
		Stopwatch stopwatch = new Stopwatch();
		int num = DateTime.UtcNow.Millisecond;
		int num2 = 0;
		long num3 = 0L;
		for (int i = 0; i < 5; i++)
		{
			try
			{
				byte[] bytes = BitConverter.GetBytes(num);
				stopwatch.Start();
				m_UdpClient.Send(bytes, bytes.Length);
				IPEndPoint remoteEP = (IPEndPoint)m_UdpClient.Client.LocalEndPoint;
				byte[] array = m_UdpClient.Receive(ref remoteEP);
				stopwatch.Stop();
				if (array.Length == 4 && BitConverter.ToInt32(array, 0) == num)
				{
					num3 += stopwatch.ElapsedMilliseconds;
					num2++;
				}
				num++;
				stopwatch.Reset();
			}
			catch (Exception ex)
			{
				if (ex.GetType() == typeof(SocketException))
				{
					UnityEngine.Debug.LogFormat("PingRoomAsyncTask.DoInBackground: SocketException = {0}", ex);
					stopwatch.Stop();
					stopwatch.Reset();
					continue;
				}
				throw ex;
			}
		}
		if (num2 > 0)
		{
			return (int)(num3 / num2) + 1;
		}
		return -1;
	}

	protected override void OnPostExecute(int result)
	{
		if (result == 0)
		{
			UnityEngine.Debug.LogErrorFormat("[PingRoomAsyncTask] Room {0} : ping result is 0, this is illegal.So force to -1, which stands for error");
			m_RoomProperty.ping = -1;
			return;
		}
		m_RoomProperty.ping = result;
		UnityEngine.Debug.LogFormat("[PingRoomAsyncTask] Room {0} : ping is {1}", m_RoomProperty, result);
	}
}
