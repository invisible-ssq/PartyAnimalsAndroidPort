using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class StereoSpeakerScaleChangedNetworkHelper : PrimitiveTypeNetworkHelper
{
	public StereoSpeaker targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "ScaleChanged";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<StereoSpeaker>();
		FieldInfo field = typeof(StereoSpeaker).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.ScaleChanged = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.ScaleChanged;
	}
}
