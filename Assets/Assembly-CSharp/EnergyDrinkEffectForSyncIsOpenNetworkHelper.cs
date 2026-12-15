using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class EnergyDrinkEffectForSyncIsOpenNetworkHelper : PrimitiveTypeNetworkHelper
{
	public EnergyDrinkEffectForSync targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "isOpen";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<EnergyDrinkEffectForSync>();
		FieldInfo field = typeof(EnergyDrinkEffectForSync).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.isOpen = (bool)value;
	}

	public override object GetValue()
	{
		return targetScript.isOpen;
	}
}
