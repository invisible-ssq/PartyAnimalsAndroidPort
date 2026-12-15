using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class QuadCTFCheckTimerNetworkHelper : PrimitiveTypeNetworkHelper
{
	public QuadCTF targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "CheckTimer";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<QuadCTF>();
		FieldInfo field = typeof(QuadCTF).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.CheckTimer = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.CheckTimer;
	}
}
