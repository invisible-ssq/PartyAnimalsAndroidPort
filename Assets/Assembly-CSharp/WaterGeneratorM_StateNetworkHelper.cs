using System;
using System.Reflection;
using Bolt;
using Suyi;
using UnityEngine;

[DisallowMultipleComponent]
public class WaterGeneratorM_StateNetworkHelper : PrimitiveTypeNetworkHelper
{
	public WaterGenerator targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "m_State";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<WaterGenerator>();
		FieldInfo field = typeof(WaterGenerator).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.m_State = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.m_State;
	}
}
