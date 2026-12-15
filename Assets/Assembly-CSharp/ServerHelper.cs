using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class ServerHelper
{
	private static List<string> s_args = null;

	public static List<string> CommandLineArgs
	{
		get
		{
			if (s_args == null)
			{
				string commandLine = Environment.CommandLine;
				s_args = new List<string>(commandLine.Split(' '));
			}
			return s_args;
		}
	}

	public static bool IsHeadlessMode()
	{
		bool flag = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
		Debug.LogFormat("isHeadlessMode = {0}", flag);
		return flag || CommandLineArgs.Contains("-batchmode");
	}
}
