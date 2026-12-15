using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class WeaponSoundPlungerIsAttachedNetworkHelper : PrimitiveTypeNetworkHelper
{
	public WeaponSoundPlunger targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "isAttached";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<WeaponSoundPlunger>();
		FieldInfo field = typeof(WeaponSoundPlunger).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.isAttached = (bool)value;
	}

	public override object GetValue()
	{
		return targetScript.isAttached;
	}
}
