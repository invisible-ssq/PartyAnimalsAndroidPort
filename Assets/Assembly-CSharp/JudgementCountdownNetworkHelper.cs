using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class JudgementCountdownNetworkHelper : PrimitiveTypeNetworkHelper
{
	public Judgement targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "countdown";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<Judgement>();
		FieldInfo field = typeof(Judgement).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.countdown = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.countdown;
	}
}
