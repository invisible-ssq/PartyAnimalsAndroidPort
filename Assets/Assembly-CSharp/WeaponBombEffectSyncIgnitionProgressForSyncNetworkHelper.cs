using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class WeaponBombEffectSyncIgnitionProgressForSyncNetworkHelper : PrimitiveTypeNetworkHelper
{
	public WeaponBombEffectSync targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "ignitionProgressForSync";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<WeaponBombEffectSync>();
		FieldInfo field = typeof(WeaponBombEffectSync).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.ignitionProgressForSync = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.ignitionProgressForSync;
	}
}
