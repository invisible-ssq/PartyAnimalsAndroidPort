using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class MoveCloudAndParticlePlaneVelocityNetworkHelper : PrimitiveTypeNetworkHelper
{
	public MoveCloudAndParticle targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedVector3NetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "planeVelocity";
		syncType = OptionalTypes.Vector3;
		targetScript = GetComponent<MoveCloudAndParticle>();
		FieldInfo field = typeof(MoveCloudAndParticle).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.planeVelocity = (Vector3)value;
	}

	public override object GetValue()
	{
		return targetScript.planeVelocity;
	}
}
