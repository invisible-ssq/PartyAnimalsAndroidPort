using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class AlienSyncAlienStatusNetworkHelper : PrimitiveTypeNetworkHelper
{
	public AlienSync targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "alienStatus";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<AlienSync>();
		FieldInfo field = typeof(AlienSync).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.alienStatus = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.alienStatus;
	}
}
