using System;
using UnityEngine;

namespace GreenEffect;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
public class CreateButtonAttribute : PropertyAttribute
{
	private Type classType;

	private string buttonName = "";

	private string functionName = "";

	public Type ClassType
	{
		get
		{
			return classType;
		}
		set
		{
			classType = value;
		}
	}

	public string ButtonName
	{
		get
		{
			return buttonName;
		}
		set
		{
			buttonName = value;
		}
	}

	public string FunctionName
	{
		get
		{
			return functionName;
		}
		set
		{
			functionName = value;
		}
	}

	public bool OnlyInPlaying { get; private set; }

	public CreateButtonAttribute(string _FunctionToCall, string _buttonName, Type _Type, bool onlyInPlaying = false)
	{
		ButtonName = _buttonName;
		FunctionName = _FunctionToCall;
		ClassType = _Type;
		OnlyInPlaying = onlyInPlaying;
	}

	public CreateButtonAttribute(string _FunctionToCall, Type _Type, bool onlyInPlaying = false)
	{
		ButtonName = _FunctionToCall;
		FunctionName = _FunctionToCall;
		ClassType = _Type;
		OnlyInPlaying = onlyInPlaying;
	}
}
