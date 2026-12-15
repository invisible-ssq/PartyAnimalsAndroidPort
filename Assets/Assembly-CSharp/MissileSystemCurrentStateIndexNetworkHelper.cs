using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class MissileSystemCurrentStateIndexNetworkHelper : PrimitiveTypeNetworkHelper
{
	public MissileSystem targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "currentStateIndex";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<MissileSystem>();
		FieldInfo field = typeof(MissileSystem).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.currentStateIndex = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.currentStateIndex;
	}
}
