using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class BonfireCtrlModSeed1NetworkHelper : PrimitiveTypeNetworkHelper
{
	public BonfireCtrlMod targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "seed1";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<BonfireCtrlMod>();
		FieldInfo field = typeof(BonfireCtrlMod).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.seed1 = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.seed1;
	}
}
