using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class QuadCTFTeamGreenScoreNetworkHelper : PrimitiveTypeNetworkHelper
{
	public QuadCTF targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "TeamGreenScore";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<QuadCTF>();
		FieldInfo field = typeof(QuadCTF).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.TeamGreenScore = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.TeamGreenScore;
	}
}
