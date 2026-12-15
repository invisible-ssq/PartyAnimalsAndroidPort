using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class BonfireCtrlSeed2NetworkHelper : PrimitiveTypeNetworkHelper
{
	public BonfireCtrl targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "seed2";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<BonfireCtrl>();
		FieldInfo field = typeof(BonfireCtrl).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.seed2 = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.seed2;
	}
}
