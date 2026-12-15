using System;
using UnityEngine;

namespace XFurStudio2;

[Serializable]
public class XFurStudio2_LOD : XFurStudioModule
{
	public XFurRendererData[] lodRenderers = new XFurRendererData[0];

	[SerializeField]
	protected int[] furSamples = new int[1];

	public float MaxFurDistance = 150f;

	public float MinFurDistance = 2f;

	public Vector2Int FurSamplesRange = new Vector2Int(4, 32);

	public bool SwitchToBasicShells = false;

	public int BasicShellsSamples = 8;

	public Vector2 BasicShellsRegion = new Vector2(25f, 40f);

	private XFurStudioInstance.XFurRenderingMode prevRenderMode;

	private Camera mainCam;

	public bool IsFarLOD { get; private set; }

	public override void Setup(XFurStudioInstance xfurOwner, bool update = false)
	{
		if (!update)
		{
			moduleName = "Dynamic LOD";
			moduleStatus = 3;
			isEnabled = true;
			hasMobileMode = true;
			hasSRPMode = true;
		}
		xfurInstance = xfurOwner;
		if (lodRenderers.Length != 0)
		{
			SynchLodGroup();
		}
	}

	public void SynchLodGroup()
	{
		LODGroup component = base.Owner.GetComponent<LODGroup>();
		lodRenderers = new XFurRendererData[component.lodCount];
		for (int i = 0; i < lodRenderers.Length; i++)
		{
			lodRenderers[i].AssignRenderer(component.GetLODs()[i].renderers[0]);
		}
	}

	public override void Load()
	{
		if (furSamples.Length != xfurInstance.FurDataProfiles.Length)
		{
			furSamples = new int[xfurInstance.FurDataProfiles.Length];
		}
		for (int i = 0; i < furSamples.Length; i++)
		{
			furSamples[i] = xfurInstance.FurDataProfiles[i].FurSamples;
		}
	}

	public override void MainLoop()
	{
		float num = 0f;
		if (furSamples.Length != xfurInstance.FurDataProfiles.Length)
		{
			furSamples = new int[xfurInstance.FurDataProfiles.Length];
		}
		for (int i = 0; i < furSamples.Length; i++)
		{
			furSamples[i] = xfurInstance.FurDataProfiles[i].FurSamples;
		}
		if (Application.isPlaying && (bool)mainCam)
		{
			num = Vector3.Distance(xfurInstance.transform.position, mainCam.transform.position);
			if (SwitchToBasicShells && Application.isPlaying)
			{
				xfurInstance.RenderingMode = ((num > BasicShellsRegion.x) ? XFurStudioInstance.XFurRenderingMode.BasicShells : XFurStudioInstance.XFurRenderingMode.XFShells);
			}
			for (int j = 0; j < xfurInstance.FurDataProfiles.Length; j++)
			{
				xfurInstance.FurDataProfiles[j].FurSamples = (int)Mathf.Lerp((xfurInstance.RenderingMode == XFurStudioInstance.XFurRenderingMode.BasicShells) ? 4 : FurSamplesRange.x, (xfurInstance.RenderingMode == XFurStudioInstance.XFurRenderingMode.BasicShells) ? 8 : FurSamplesRange.y, 1f - Mathf.Clamp01((num - MinFurDistance) / MaxFurDistance));
			}
		}
		else
		{
			mainCam = Camera.main;
			if (mainCam == null)
			{
				mainCam = Camera.current;
			}
			for (int k = 0; k < xfurInstance.FurDataProfiles.Length; k++)
			{
				if (Application.isPlaying)
				{
					xfurInstance.FurDataProfiles[k].FurSamples = furSamples[k];
				}
				else
				{
					furSamples[k] = xfurInstance.FurDataProfiles[k].FurSamples;
				}
			}
		}
		IsFarLOD = num - MinFurDistance > (MaxFurDistance - MinFurDistance) * 0.65f;
		for (int l = 0; l < lodRenderers.Length; l++)
		{
			if ((bool)lodRenderers[l].renderer && lodRenderers[l].renderer.isVisible)
			{
				xfurInstance.CurrentFurRenderer = lodRenderers[l];
				break;
			}
		}
		base.Owner.skipRenderFrame = num > MaxFurDistance * 2f && lodRenderers.Length < 1;
		if (xfurInstance.RenderingMode != prevRenderMode && xfurInstance.RenderingMode != XFurStudioInstance.XFurRenderingMode.BasicShells)
		{
			XFurRendererData[] array = lodRenderers;
			for (int m = 0; m < array.Length; m++)
			{
				XFurRendererData xFurRendererData = array[m];
				if ((bool)xFurRendererData.renderer)
				{
					Material[] materials = xFurRendererData.materials;
					for (int n = 0; n < xFurRendererData.materials.Length; n++)
					{
						materials[n] = xfurInstance.MainRenderer.materials[n];
					}
					xFurRendererData.renderer.sharedMaterials = materials;
				}
			}
			prevRenderMode = xfurInstance.RenderingMode;
		}
		else
		{
			if (xfurInstance.RenderingMode == XFurStudioInstance.XFurRenderingMode.BasicShells)
			{
				return;
			}
			for (int num2 = 0; num2 < lodRenderers.Length; num2++)
			{
				if ((bool)lodRenderers[num2].renderer)
				{
					lodRenderers[num2].materials = lodRenderers[num2].renderer.sharedMaterials;
				}
			}
		}
	}
}
