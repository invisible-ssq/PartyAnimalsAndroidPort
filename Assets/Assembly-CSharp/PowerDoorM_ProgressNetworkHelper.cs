using System;
using System.Reflection;
using Bolt;
using Suyi;
using UnityEngine;

[DisallowMultipleComponent]
public class PowerDoorM_ProgressNetworkHelper : PrimitiveTypeNetworkHelper
{
	public PowerDoor targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "m_Progress";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<PowerDoor>();
		FieldInfo field = typeof(PowerDoor).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.m_Progress = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.m_Progress;
	}
}
