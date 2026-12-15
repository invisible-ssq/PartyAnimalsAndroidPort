using System;
using UnityEngine;

namespace XFurStudio;

[Serializable]
public class XFur_SystemModule
{
	[SerializeField]
	protected XFurModuleState moduleState = XFurModuleState.AssetMode;

	[SerializeField]
	protected string moduleName;

	public XFur_System systemOwner;

	protected GUISkin pidiSkin;

	public string ModuleName => moduleName;

	public XFurModuleState State => moduleState;

	public bool Enabled => moduleState == XFurModuleState.Enabled;

	public virtual void Module_Start(XFur_System owner)
	{
		systemOwner = owner;
	}

	public virtual void Module_Execute()
	{
	}

	public virtual void Module_OnRender()
	{
	}

	public virtual void Module_UpdateFurData(ref MaterialPropertyBlock m)
	{
	}

	public virtual void Module_InstancedFurData(Material mat)
	{
	}

	public virtual void Module_End()
	{
	}
}
