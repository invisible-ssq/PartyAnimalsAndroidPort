using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class PulseWaveIsChargingNetworkHelper : PrimitiveTypeNetworkHelper
{
	public PulseWave targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "isCharging";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<PulseWave>();
		FieldInfo field = typeof(PulseWave).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.isCharging = (bool)value;
	}

	public override object GetValue()
	{
		return targetScript.isCharging;
	}
}
