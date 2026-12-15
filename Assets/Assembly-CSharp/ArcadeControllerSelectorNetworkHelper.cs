using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class ArcadeControllerSelectorNetworkHelper : PrimitiveTypeNetworkHelper
{
	public ArcadeController targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "Selector";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<ArcadeController>();
		FieldInfo field = typeof(ArcadeController).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.Selector = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.Selector;
	}
}
