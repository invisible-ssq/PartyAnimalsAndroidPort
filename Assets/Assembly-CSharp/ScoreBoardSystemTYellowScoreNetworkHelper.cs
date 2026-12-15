using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class ScoreBoardSystemTYellowScoreNetworkHelper : PrimitiveTypeNetworkHelper
{
	public ScoreBoardSystem targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "TYellowScore";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<ScoreBoardSystem>();
		FieldInfo field = typeof(ScoreBoardSystem).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.TYellowScore = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.TYellowScore;
	}
}
