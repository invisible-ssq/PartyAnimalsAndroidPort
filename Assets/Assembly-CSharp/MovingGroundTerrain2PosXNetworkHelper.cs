using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class MovingGroundTerrain2PosXNetworkHelper : PrimitiveTypeNetworkHelper
{
	public MovingGround targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "terrain2PosX";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<MovingGround>();
		FieldInfo field = typeof(MovingGround).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.terrain2PosX = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.terrain2PosX;
	}
}
