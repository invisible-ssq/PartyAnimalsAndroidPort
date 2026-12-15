using System;
using UnityEngine;

namespace XFurStudio2;

[Serializable]
public class XFurStudioModule
{
	public enum ModuleQuality
	{
		VeryLow,
		Low,
		Normal,
		High
	}

	[SerializeField]
	protected bool isEnabled;

	public string moduleName;

	public int moduleStatus;

	public bool experimentalFeatures;

	public string version = "2.0";

	public bool hasMobileMode;

	public bool hasSRPMode;

	public bool criticalError;

	public string name = "XFur Module";

	[SerializeField]
	protected XFurStudioInstance xfurInstance;

	public bool enabled => isEnabled;

	public XFurStudioInstance Owner => xfurInstance;

	public string ModuleStatus
	{
		get
		{
			if (criticalError)
			{
				return "Critical Error";
			}
			return (moduleStatus - (experimentalFeatures ? 1 : 0)) switch
			{
				0 => "Experimental", 
				1 => "Preview", 
				2 => "Beta", 
				3 => "Stable", 
				_ => "Experimental", 
			};
		}
	}

	public static implicit operator bool(XFurStudioModule other)
	{
		return other != null;
	}

	public virtual void Setup(XFurStudioInstance xfurOwner, bool update = false)
	{
		xfurInstance = xfurOwner;
	}

	public virtual void Load()
	{
	}

	public virtual void MainLoop()
	{
	}

	public virtual void MainRenderLoop(MaterialPropertyBlock block, int furProfileIndex)
	{
	}

	public virtual void Unload()
	{
	}

	public virtual void UnloadResources()
	{
	}

	public virtual void Enable()
	{
		if (!isEnabled)
		{
			isEnabled = true;
			Load();
		}
	}

	public virtual void Disable()
	{
		if (isEnabled)
		{
			isEnabled = false;
			Unload();
			UnloadResources();
		}
	}
}
