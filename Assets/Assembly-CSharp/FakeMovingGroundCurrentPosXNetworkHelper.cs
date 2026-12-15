using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class FakeMovingGroundCurrentPosXNetworkHelper : PrimitiveTypeNetworkHelper
{
	public FakeMovingGround targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "currentPosX";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<FakeMovingGround>();
		FieldInfo field = typeof(FakeMovingGround).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.currentPosX = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.currentPosX;
	}
}
