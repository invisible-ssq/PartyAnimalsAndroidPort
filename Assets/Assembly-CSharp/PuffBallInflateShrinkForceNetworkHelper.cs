using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class PuffBallInflateShrinkForceNetworkHelper : PrimitiveTypeNetworkHelper
{
	public PuffBallInflate targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "ShrinkForce";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<PuffBallInflate>();
		FieldInfo field = typeof(PuffBallInflate).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.ShrinkForce = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.ShrinkForce;
	}
}
