using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class WeaponSoundEnergyDrinkStartDrinkingNetworkHelper : PrimitiveTypeNetworkHelper
{
	public WeaponSoundEnergyDrink targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "startDrinking";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<WeaponSoundEnergyDrink>();
		FieldInfo field = typeof(WeaponSoundEnergyDrink).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.startDrinking = (bool)value;
	}

	public override object GetValue()
	{
		return targetScript.startDrinking;
	}
}
