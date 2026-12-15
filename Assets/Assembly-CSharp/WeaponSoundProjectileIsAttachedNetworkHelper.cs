using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class WeaponSoundProjectileIsAttachedNetworkHelper : PrimitiveTypeNetworkHelper
{
	public WeaponSoundProjectile targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "isAttached";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<WeaponSoundProjectile>();
		FieldInfo field = typeof(WeaponSoundProjectile).GetField(fieldName);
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
