using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class SyncFieldAttribute : PropertyAttribute
{
	public bool alwaysSync = false;
}
