using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class ColorChangingCubeTeamColorNetworkHelper : PrimitiveTypeNetworkHelper
{
	public ColorChangingCube targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "TeamColor";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<ColorChangingCube>();
		FieldInfo field = typeof(ColorChangingCube).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.TeamColor = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.TeamColor;
	}
}
