using System.Collections.Generic;
using UnityEngine;

namespace XFurStudio2;

[CreateAssetMenu(fileName = "XFur Studio 2 Database", menuName = "XFur Studio 2/New Database Asset")]
public class XFurStudioDatabase : ScriptableObject
{
	public enum XFurRenderingMode
	{
		Standard,
		Universal,
		HighDefinition
	}

	private string databaseVersion = "v2.1.0";

	[SerializeField]
	protected List<Texture2D> xfurStrandMaps = new List<Texture2D>();

	public XFurRenderingMode RenderingMode = XFurRenderingMode.Standard;

	public bool MobileMode;

	public bool MultiProfileBlending = true;

	public bool BakeFurData;

	public bool Virtual3DStrands = true;

	[SerializeField]
	protected List<XFurStudioFurProfile> referenceFurProfiles = new List<XFurStudioFurProfile>();

	[SerializeField]
	protected Texture2DArray referencedFurStrands;

	[SerializeField]
	protected Shader XFShells;

	[SerializeField]
	protected Shader Basic8;

	[SerializeField]
	protected Shader Basic4;

	[SerializeField]
	protected Shader XFURP;

	[SerializeField]
	protected Shader XFHDRP;

	[SerializeField]
	protected Material XFShellsMaterial;

	[SerializeField]
	protected Material XFShellsMaterialDouble;

	[SerializeField]
	protected Material XFShellsMaterialFWD;

	[SerializeField]
	protected Material XFShellsMaterialFWDDouble;

	[SerializeField]
	protected Material Basic4Mat;

	[SerializeField]
	protected Material Basic8Mat;

	[SerializeField]
	protected Material URPShells;

	[SerializeField]
	protected Material URPShellsDouble;

	[SerializeField]
	protected Material HDRPShells;

	[SerializeField]
	protected Material HDRPShellsDouble;

	[SerializeField]
	protected Shader VFXProgressive;

	[SerializeField]
	protected Shader GPUPhysics;

	[SerializeField]
	protected Shader PainterFill;

	[SerializeField]
	protected Shader PainterUnwrap;

	[SerializeField]
	protected Shader PainterBase;

	public string Version => databaseVersion;

	public bool IsCreated { get; protected set; }

	public Material XFShellI => RenderingMode switch
	{
		XFurRenderingMode.Universal => URPShells, 
		XFurRenderingMode.HighDefinition => HDRPShells, 
		_ => XFShellsMaterial, 
	};

	public bool HasDoubleSide
	{
		get
		{
			if (RenderingMode == XFurRenderingMode.Universal)
			{
				return URPShellsDouble;
			}
			if (RenderingMode == XFurRenderingMode.HighDefinition)
			{
				return HDRPShellsDouble;
			}
			return (bool)XFShellDoubleI && (bool)XFShellDoubleF;
		}
	}

	public Material XFShellDoubleI => RenderingMode switch
	{
		XFurRenderingMode.Universal => URPShellsDouble, 
		XFurRenderingMode.HighDefinition => HDRPShellsDouble, 
		_ => XFShellsMaterialDouble, 
	};

	public Material XFShellF => RenderingMode switch
	{
		XFurRenderingMode.Universal => URPShells, 
		XFurRenderingMode.HighDefinition => HDRPShells, 
		_ => XFShellsMaterialFWD, 
	};

	public Material XFShellDoubleF => RenderingMode switch
	{
		XFurRenderingMode.Universal => URPShellsDouble, 
		XFurRenderingMode.HighDefinition => HDRPShellsDouble, 
		_ => XFShellsMaterialFWDDouble, 
	};

	public Material BasicShellsEight => Basic8Mat;

	public Material BasicShellsFour => Basic4Mat;

	public bool XFShellsReady => (bool)XFShellsMaterial && (bool)XFShells;

	public bool BasicReady => (bool)BasicShellsFour && (bool)BasicShellsEight && (bool)Basic8 && (bool)Basic4;

	public bool URPReady => (bool)XFURP && (bool)URPShells;

	public bool HDRPReady => (bool)XFHDRP && (bool)HDRPShells;

	public List<XFurStudioFurProfile> Profiles => referenceFurProfiles;

	public Texture2DArray ProfileStrands => referencedFurStrands;

	public string[] ProfileNames
	{
		get
		{
			if (referenceFurProfiles.Count < 1)
			{
				return new string[0];
			}
			List<string> list = new List<string>();
			for (int i = 0; i < referenceFurProfiles.Count; i++)
			{
				if ((bool)referenceFurProfiles[i])
				{
					list.Add(referenceFurProfiles[i].name);
				}
				else
				{
					list.Add("UNASSIGNED PROFILE");
				}
			}
			return list.ToArray();
		}
	}
}
