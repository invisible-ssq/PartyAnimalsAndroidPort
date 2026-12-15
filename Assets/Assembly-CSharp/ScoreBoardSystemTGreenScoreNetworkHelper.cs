using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class ScoreBoardSystemTGreenScoreNetworkHelper : PrimitiveTypeNetworkHelper
{
	public ScoreBoardSystem targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "TGreenScore";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<ScoreBoardSystem>();
		FieldInfo field = typeof(ScoreBoardSystem).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.TGreenScore = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.TGreenScore;
	}
}
