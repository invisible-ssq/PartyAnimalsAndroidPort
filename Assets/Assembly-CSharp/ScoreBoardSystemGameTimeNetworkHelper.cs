using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class ScoreBoardSystemGameTimeNetworkHelper : PrimitiveTypeNetworkHelper
{
	public ScoreBoardSystem targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "GameTime";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<ScoreBoardSystem>();
		FieldInfo field = typeof(ScoreBoardSystem).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.GameTime = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.GameTime;
	}
}
