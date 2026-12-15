using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class PuffBallInflateIsLeakingNetworkHelper : PrimitiveTypeNetworkHelper
{
	public PuffBallInflate targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "isLeaking";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<PuffBallInflate>();
		FieldInfo field = typeof(PuffBallInflate).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.isLeaking = (bool)value;
	}

	public override object GetValue()
	{
		return targetScript.isLeaking;
	}
}
