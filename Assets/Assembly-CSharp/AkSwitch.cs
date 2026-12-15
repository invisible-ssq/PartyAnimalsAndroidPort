using System;
using AK.Wwise;
using UnityEngine;
using UnityEngine.Serialization;

[AddComponentMenu("Wwise/AkSwitch")]
[DefaultExecutionOrder(-10)]
public class AkSwitch : AkDragDropTriggerHandler
{
	public Switch data = new Switch();

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("valueID")]
	private int valueIdInternal = 0;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("groupID")]
	private int groupIdInternal = 0;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("valueGuid")]
	private byte[] valueGuidInternal;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("groupGuid")]
	private byte[] groupGuidInternal;

	protected override BaseType WwiseType => data;

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public int valueID => (int)((data != null) ? data.Id : 0);

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public int groupID => (int)((data != null) ? data.GroupId : 0);

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public byte[] valueGuid
	{
		get
		{
			if (data == null)
			{
				return null;
			}
			WwiseObjectReference objectReference = data.ObjectReference;
			return (!objectReference) ? null : objectReference.Guid.ToByteArray();
		}
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public byte[] groupGuid
	{
		get
		{
			if (data == null)
			{
				return null;
			}
			WwiseObjectReference groupWwiseObjectReference = data.GroupWwiseObjectReference;
			return (!groupWwiseObjectReference) ? null : groupWwiseObjectReference.Guid.ToByteArray();
		}
	}

	public override void HandleEvent(GameObject in_gameObject)
	{
		data.SetValue((useOtherObject && in_gameObject != null) ? in_gameObject : base.gameObject);
	}
}
