using System;
using UnityEngine;

public abstract class WwiseObjectReference : ScriptableObject
{
	[AkShowOnly]
	[SerializeField]
	private string objectName = string.Empty;

	[AkShowOnly]
	[SerializeField]
	private uint id = 0u;

	[AkShowOnly]
	[SerializeField]
	private string guid = string.Empty;

	public Guid Guid => string.IsNullOrEmpty(guid) ? Guid.Empty : new Guid(guid);

	public string ObjectName => objectName;

	public virtual string DisplayName => ObjectName;

	public uint Id => id;

	public abstract WwiseObjectType WwiseObjectType { get; }
}
