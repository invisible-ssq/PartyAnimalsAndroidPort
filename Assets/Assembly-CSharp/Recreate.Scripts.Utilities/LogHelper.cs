using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Recreate.Scripts.Utilities;

public class LogHelper : SingletonMonoBehaviour<LogHelper>
{
	private const int kMaxAttempt = 20;

	private FileStream m_FileStream;

	public string logDefaultFileName;

	private readonly object m_WriteLogLock = new object();

	private readonly object m_WriteLogExceptionLock = new object();

	private bool m_IsDebugBuild;

	private int m_CurrentFrameCount = 0;

	private StringBuilder m_StringBuilder = new StringBuilder();

	public string logFileFolderPath { get; set; }

	public string logRealPathname { get; set; }

	private void Start()
	{
		m_IsDebugBuild = UnityEngine.Debug.isDebugBuild;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		Application.logMessageReceivedThreaded += LogMessageReceivedThreaded;
		DateTime dateTimeUtcNow = HelperUtil.dateTimeUtcNow;
		m_StringBuilder.Clear();
		m_StringBuilder.AppendFormat("{0:d4}-{1:d2}-{2:d2}_{3:d2}-{4:d2}-{5:d2}-{6:d3}-{7}.log", dateTimeUtcNow.Year, dateTimeUtcNow.Month, dateTimeUtcNow.Day, dateTimeUtcNow.Hour, dateTimeUtcNow.Minute, dateTimeUtcNow.Second, dateTimeUtcNow.Millisecond, SystemInfo.deviceName);
		logDefaultFileName = m_StringBuilder.ToString();
		logFileFolderPath = (Application.isEditor ? Application.persistentDataPath : Path.GetFullPath("."));
		logRealPathname = Path.Combine(logFileFolderPath, logDefaultFileName);
		DeleteStaleLogs();
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(logDefaultFileName);
		string extension = Path.GetExtension(logDefaultFileName);
		bool flag = false;
		int num = 0;
		while (!flag && num < 20)
		{
			try
			{
				m_FileStream = new FileStream(logRealPathname, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite);
				flag = true;
			}
			catch (Exception)
			{
				flag = false;
				logRealPathname = $"{logFileFolderPath}/{fileNameWithoutExtension}_{num++}.{extension}";
			}
		}
		if (num >= 20)
		{
			UnityEngine.Debug.LogErrorFormat("Failed to create custom log file");
		}
		UnityEngine.Debug.LogFormat("[LogHelper] Log pathname:{0}", logRealPathname);
		UnityEngine.Debug.LogFormat("[LogHelper] Application.version:{0}", Application.version);
		UnityEngine.Debug.LogFormat("[LogHelper] systemMemorySize:{0} M", SystemInfo.systemMemorySize);
		UnityEngine.Debug.LogFormat("[LogHelper] graphicsDeviceName:{0}", SystemInfo.graphicsDeviceName);
		UnityEngine.Debug.LogFormat("[LogHelper] graphicsMemorySize:{0} M", SystemInfo.graphicsMemorySize);
		UnityEngine.Debug.LogFormat("[LogHelper] Screen.width:{0}, Screen.height:{1}", Screen.width, Screen.height);
	}

	private void Update()
	{
		m_CurrentFrameCount = Time.frameCount;
	}

	private void OnApplicationQuit()
	{
		UnityEngine.Debug.Log("[LogHelper] OnApplicationQuit");
	}

	private void LogMessageReceivedThreaded(string condition, string stackTrace, LogType type)
	{
		if (this == null || m_FileStream == null)
		{
			return;
		}
		try
		{
			lock (m_WriteLogLock)
			{
				DateTime dateTimeUtcNow = HelperUtil.dateTimeUtcNow;
				m_StringBuilder.Clear();
				m_StringBuilder.AppendFormat("{0:d2}-{1:d2} {2:d2}:{3:d2}:{4:d2}:{5:d3} [{6}] [{7}] [{8}] {9}\n", dateTimeUtcNow.Month, dateTimeUtcNow.Day, dateTimeUtcNow.Hour, dateTimeUtcNow.Minute, dateTimeUtcNow.Second, dateTimeUtcNow.Millisecond, type, m_CurrentFrameCount, Thread.CurrentThread.ManagedThreadId, condition);
				byte[] bytes = Encoding.UTF8.GetBytes(m_StringBuilder.ToString());
				if (bytes != null && bytes.Length != 0)
				{
					m_FileStream.Write(bytes, 0, bytes.Length);
				}
				if (m_IsDebugBuild)
				{
					if (!string.IsNullOrEmpty(stackTrace))
					{
						bytes = Encoding.UTF8.GetBytes(stackTrace + "\n");
						if (bytes != null && bytes.Length != 0)
						{
							m_FileStream.Write(bytes, 0, bytes.Length);
						}
					}
				}
				else
				{
					StackTrace stackTrace2 = new StackTrace();
					if (stackTrace2 != null)
					{
						bytes = Encoding.UTF8.GetBytes(string.Concat(stackTrace2, "\n"));
						if (bytes != null && bytes.Length != 0)
						{
							m_FileStream.Write(bytes, 0, bytes.Length);
						}
					}
				}
				m_FileStream.Flush();
			}
		}
		catch (Exception ex)
		{
			lock (m_WriteLogExceptionLock)
			{
				m_FileStream.Close();
				m_FileStream = null;
				Application.logMessageReceived -= LogMessageReceivedThreaded;
			}
			UnityEngine.Debug.LogErrorFormat("StreamWriter WriteLine exception:{0}", ex);
		}
	}

	private void DeleteStaleLogs()
	{
		try
		{
			string[] files = Directory.GetFiles(logFileFolderPath);
			string[] array = files;
			foreach (string fileName in array)
			{
				FileInfo fileInfo = new FileInfo(fileName);
				if (fileInfo.Name.EndsWith(".log") && fileInfo.LastAccessTime < DateTime.UtcNow.AddDays(-1.0))
				{
					UnityEngine.Debug.LogFormat("[LogHelper] DeleteStaleLogs Name:{0}", fileInfo.Name);
					fileInfo.Delete();
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogErrorFormat("[LogHelper] DeleteStaleLogs ex:{0}", ex);
		}
	}

	public string GetAllLogStr()
	{
		FileStream fileStream = new FileStream(logRealPathname, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		byte[] array = new byte[fileStream.Length];
		fileStream.Read(array, 0, array.Length);
		return Encoding.UTF8.GetString(array);
	}
}
