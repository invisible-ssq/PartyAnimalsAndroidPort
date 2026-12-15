using System;
using UnityEngine;

namespace GreenEffect;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class ProgressBarAttribute : PropertyAttribute
{
	public string name;

	public ProgressBarAttribute(string name)
	{
		this.name = name;
	}
}
