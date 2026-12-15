using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class YB35FrozenForSyncCenterIndexNetworkHelper : PrimitiveTypeNetworkHelper
{
	public YB35FrozenForSync targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "centerIndex";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<YB35FrozenForSync>();
		FieldInfo field = typeof(YB35FrozenForSync).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.centerIndex = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.centerIndex;
	}
}
