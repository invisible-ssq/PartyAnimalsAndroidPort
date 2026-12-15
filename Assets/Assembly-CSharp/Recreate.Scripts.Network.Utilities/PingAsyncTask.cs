using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class PingAsyncTask : AsyncTask<string, long>
{
	private Action<long> m_Callback;

	public PingAsyncTask(Action<long> callback)
	{
		m_Callback = callback;
	}

	public void Start(string domain)
	{
		base.Execute(domain);
	}

	public override void Execute(params string[] param)
	{
		throw new InvalidOperationException($"Please use {GetType().Name}.Start() instead");
	}

	protected override long DoInBackground(params string[] param)
	{
		IPAddress[] hostAddresses;
		try
		{
			hostAddresses = Dns.GetHostAddresses(param[0]);
		}
		catch (Exception)
		{
			UnityEngine.Debug.LogWarningFormat("PingAsyncTask.DoInBackground: GetHostAddresses fail for domain = {0}", param[0]);
			return -1L;
		}
		if (hostAddresses != null && hostAddresses.Length != 0)
		{
			long num = ping(hostAddresses[0]);
			UnityEngine.Debug.LogFormat("PingAsyncTask.DoInBackground: ping ip = {0}, host = {1}, result = {2}", hostAddresses[0], param[0], num);
			return num;
		}
		UnityEngine.Debug.LogWarningFormat("PingAsyncTask.DoInBackground: cannot get addresses from domain = {0}", param[0]);
		return -1L;
	}

	protected override void OnPostExecute(long result)
	{
		if (m_Callback != null)
		{
			m_Callback(result);
		}
	}

	private long ping(IPAddress addr)
	{
		byte[] array = new byte[1024];
		Socket socket = ((Application.platform != RuntimePlatform.OSXPlayer && Application.platform != 0) ? new Socket(AddressFamily.InterNetwork, SocketType.Raw, ProtocolType.Icmp) : new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Icmp));
		socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, 2000);
		IPEndPoint iPEndPoint = new IPEndPoint(addr, 0);
		EndPoint remoteEP = iPEndPoint;
		ICMP iCMP = new ICMP
		{
			Type = 8,
			Code = 0,
			Checksum = 0
		};
		Buffer.BlockCopy(BitConverter.GetBytes((short)1), 0, iCMP.Message, 0, 2);
		Buffer.BlockCopy(BitConverter.GetBytes((short)1), 0, iCMP.Message, 2, 2);
		array = Encoding.ASCII.GetBytes("ping");
		Buffer.BlockCopy(array, 0, iCMP.Message, 4, array.Length);
		iCMP.MessageSize = array.Length + 4;
		int size = iCMP.MessageSize + 4;
		ushort checksum = iCMP.getChecksum();
		iCMP.Checksum = checksum;
		Stopwatch stopwatch = new Stopwatch();
		int num = 0;
		long num2 = 0L;
		for (int i = 0; i < 4; i++)
		{
			try
			{
				stopwatch.Start();
				socket.SendTo(iCMP.getBytes(), size, SocketFlags.None, iPEndPoint);
				array = new byte[1024];
				int num3 = socket.ReceiveFrom(array, ref remoteEP);
				stopwatch.Stop();
				num2 += stopwatch.ElapsedMilliseconds;
				num++;
			}
			catch (Exception)
			{
				stopwatch.Stop();
			}
		}
		socket.Close();
		if (num > 0)
		{
			return (int)(num2 / num) + 1;
		}
		return -1L;
	}
}
