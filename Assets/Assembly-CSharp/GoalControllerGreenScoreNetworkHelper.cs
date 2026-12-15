using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class GoalControllerGreenScoreNetworkHelper : PrimitiveTypeNetworkHelper
{
	public GoalController targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "GreenScore";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<GoalController>();
		FieldInfo field = typeof(GoalController).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.GreenScore = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.GreenScore;
	}
}
