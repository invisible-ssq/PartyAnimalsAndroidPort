using System;
using System.Collections.Generic;
using AK.Wwise;
using UnityEngine;
using UnityEngine.Serialization;

[AddComponentMenu("Wwise/AkBank")]
[ExecuteInEditMode]
[DefaultExecutionOrder(-75)]
public class AkBank : AkTriggerHandler
{
	public Bank data = new Bank();

	public bool decodeBank = false;

	public bool loadAsynchronous = false;

	public bool saveDecodedBank = false;

	public List<int> unloadTriggerList = new List<int> { -358577003 };

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("bankName")]
	private string bankNameInternal;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("valueGuid")]
	private byte[] valueGuidInternal;

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public string bankName => (data == null) ? string.Empty : data.Name;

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

	protected override void Awake()
	{
		base.Awake();
		RegisterTriggers(unloadTriggerList, UnloadBank);
	}

	protected override void Start()
	{
		base.Start();
		if (unloadTriggerList.Contains(1281810935))
		{
			UnloadBank(null);
		}
	}

	public override void HandleEvent(GameObject in_gameObject)
	{
		if (!loadAsynchronous)
		{
			data.Load(decodeBank, saveDecodedBank);
		}
		else
		{
			data.LoadAsync();
		}
	}

	public void UnloadBank(GameObject in_gameObject)
	{
		data.Unload();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UnregisterTriggers(unloadTriggerList, UnloadBank);
	}
}
