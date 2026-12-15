using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class FakeMovingGroundTerrain1PosXNetworkHelper : PrimitiveTypeNetworkHelper
{
	public FakeMovingGround targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "terrain1PosX";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<FakeMovingGround>();
		FieldInfo field = typeof(FakeMovingGround).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.terrain1PosX = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.terrain1PosX;
	}
}
