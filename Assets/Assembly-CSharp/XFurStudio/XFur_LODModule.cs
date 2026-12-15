using System;
using UnityEngine;

namespace XFurStudio;

[Serializable]
public class XFur_LODModule : XFur_SystemModule
{
	public enum XFur_LODMode
	{
		Quality,
		Performance
	}

	[SerializeField]
	protected XFur_LODMode lodMode;

	private float timer;

	public float maxDistance = 32f;

	public int XFur_LODLevel;

	private int lodStep = 24;

	private bool loadedR;

	private int[] furRenders = new int[32];

	public override void Module_Start(XFur_System owner)
	{
		systemOwner = owner;
		for (int i = 0; i < owner.materialProfiles.Length; i++)
		{
			furRenders[i] = (int)owner.materialProfiles[i].fullShadowLayers;
		}
	}

	public override void Module_End()
	{
	}

	public override void Module_Execute()
	{
		lodStep = 24;
		if (base.State != XFurModuleState.Enabled)
		{
			XFur_LODLevel = 99;
			if (!loadedR)
			{
				XFur_MaterialProperties[] materialProfiles = systemOwner.materialProfiles;
				foreach (XFur_MaterialProperties xFur_MaterialProperties in materialProfiles)
				{
					Renderer[] subRenders = xFur_MaterialProperties.subRenders;
					foreach (Renderer renderer in subRenders)
					{
						if ((bool)renderer)
						{
							renderer.enabled = true;
						}
					}
				}
			}
			loadedR = true;
			return;
		}
		loadedR = false;
		if (Time.timeSinceLevelLoad < timer)
		{
			return;
		}
		timer = Time.timeSinceLevelLoad + UnityEngine.Random.Range(0.25f, 0.6f);
		float num = Vector3.Distance(Camera.main.transform.position, systemOwner.transform.position) * 100f / maxDistance;
		num = 100f - num;
		if (!systemOwner.rend.isVisible)
		{
			num = 0f;
		}
		if (lodMode == XFur_LODMode.Quality)
		{
			int num2 = systemOwner.database.highQualityShaders.Length;
			float num3 = 80f / (float)num2;
			int num4 = -1;
			for (int k = 0; k < num2; k++)
			{
				if (num < num3 * (float)(k + 1))
				{
					num4 = k;
					break;
				}
			}
			if (num4 == -1)
			{
				XFur_MaterialProperties[] materialProfiles2 = systemOwner.materialProfiles;
				foreach (XFur_MaterialProperties xFur_MaterialProperties2 in materialProfiles2)
				{
					xFur_MaterialProperties2.furmatSamples = num2 - 1;
					Renderer[] subRenders2 = xFur_MaterialProperties2.subRenders;
					foreach (Renderer renderer2 in subRenders2)
					{
						if ((bool)renderer2)
						{
							renderer2.enabled = true;
						}
					}
					lodStep = 24;
					num4 = num2;
					if (XFur_LODLevel != num4)
					{
						systemOwner.XFur_SwitchMaterialSamples(xFur_MaterialProperties2);
					}
				}
			}
			else
			{
				XFur_MaterialProperties[] materialProfiles3 = systemOwner.materialProfiles;
				foreach (XFur_MaterialProperties xFur_MaterialProperties3 in materialProfiles3)
				{
					xFur_MaterialProperties3.furmatSamples = num4;
					if (num < 8f)
					{
						xFur_MaterialProperties3.fullShadowLayers = Mathf.Clamp((float)furRenders[xFur_MaterialProperties3.furmatIndex] * 0.1f, 6f, 32f);
						lodStep = 3;
					}
					else if (num < 16f)
					{
						xFur_MaterialProperties3.fullShadowLayers = Mathf.Clamp((float)furRenders[xFur_MaterialProperties3.furmatIndex] * 0.25f, 6f, 32f);
						lodStep = 6;
					}
					else if (num < 25f)
					{
						xFur_MaterialProperties3.fullShadowLayers = Mathf.Clamp((float)furRenders[xFur_MaterialProperties3.furmatIndex] * 0.3f, 6f, 32f);
						lodStep = 9;
					}
					else if (num < 35f)
					{
						xFur_MaterialProperties3.fullShadowLayers = Mathf.Clamp((float)furRenders[xFur_MaterialProperties3.furmatIndex] * 0.45f, 6f, 32f);
						lodStep = 12;
					}
					else if (num < 50f)
					{
						xFur_MaterialProperties3.fullShadowLayers = Mathf.Clamp((float)furRenders[xFur_MaterialProperties3.furmatIndex] * 0.6f, 6f, 32f);
						lodStep = 15;
					}
					else if (num < 65f)
					{
						xFur_MaterialProperties3.fullShadowLayers = Mathf.Clamp((float)furRenders[xFur_MaterialProperties3.furmatIndex] * 0.75f, 6f, 32f);
						lodStep = 18;
					}
					else if (num < 75f)
					{
						xFur_MaterialProperties3.fullShadowLayers = Mathf.Clamp((float)furRenders[xFur_MaterialProperties3.furmatIndex] * 0.85f, 6f, 32f);
						lodStep = 21;
					}
					else
					{
						xFur_MaterialProperties3.fullShadowLayers = furRenders[xFur_MaterialProperties3.furmatIndex];
						lodStep = 24;
					}
					if (XFur_LODLevel != num4)
					{
						systemOwner.XFur_SwitchMaterialSamples(xFur_MaterialProperties3);
					}
				}
			}
			if (XFur_LODLevel != num4)
			{
				XFur_LODLevel = num4;
			}
		}
		if (lodMode != XFur_LODMode.Performance)
		{
			return;
		}
		int num5 = systemOwner.database.highQualityShaders.Length;
		float num6 = 120f / (float)num5;
		int num7 = -1;
		for (int num8 = 0; num8 < num5; num8++)
		{
			if (num < num6 * (float)(num8 + 1) + num6 * 0.2f)
			{
				num7 = num8;
				break;
			}
		}
		if (num7 == -1)
		{
			XFur_MaterialProperties[] materialProfiles4 = systemOwner.materialProfiles;
			foreach (XFur_MaterialProperties xFur_MaterialProperties4 in materialProfiles4)
			{
				xFur_MaterialProperties4.furmatSamples = num5 - 1;
				num7 = num5;
				Renderer[] subRenders3 = xFur_MaterialProperties4.subRenders;
				foreach (Renderer renderer3 in subRenders3)
				{
					if ((bool)renderer3)
					{
						renderer3.enabled = true;
					}
				}
				lodStep = 24;
				systemOwner.XFur_SwitchMaterialSamples(xFur_MaterialProperties4);
			}
		}
		else
		{
			XFur_MaterialProperties[] materialProfiles5 = systemOwner.materialProfiles;
			foreach (XFur_MaterialProperties xFur_MaterialProperties5 in materialProfiles5)
			{
				xFur_MaterialProperties5.furmatSamples = num7;
				if (num < 8f)
				{
					for (int num12 = 0; num12 < xFur_MaterialProperties5.subRenders.Length; num12++)
					{
						if ((bool)xFur_MaterialProperties5.subRenders[num12])
						{
							xFur_MaterialProperties5.subRenders[num12].enabled = num12 < 1;
						}
					}
					lodStep = 3;
				}
				else if (num < 16f)
				{
					for (int num13 = 0; num13 < xFur_MaterialProperties5.subRenders.Length; num13++)
					{
						if ((bool)xFur_MaterialProperties5.subRenders[num13])
						{
							xFur_MaterialProperties5.subRenders[num13].enabled = num13 < 2;
						}
					}
					lodStep = 6;
				}
				else if (num < 25f)
				{
					for (int num14 = 0; num14 < xFur_MaterialProperties5.subRenders.Length; num14++)
					{
						if ((bool)xFur_MaterialProperties5.subRenders[num14])
						{
							xFur_MaterialProperties5.subRenders[num14].enabled = num14 < 3;
						}
					}
					lodStep = 9;
				}
				else if (num < 35f)
				{
					for (int num15 = 0; num15 < xFur_MaterialProperties5.subRenders.Length; num15++)
					{
						if ((bool)xFur_MaterialProperties5.subRenders[num15])
						{
							xFur_MaterialProperties5.subRenders[num15].enabled = num15 < 4;
						}
					}
					lodStep = 12;
				}
				else if (num < 60f)
				{
					for (int num16 = 0; num16 < xFur_MaterialProperties5.subRenders.Length; num16++)
					{
						if ((bool)xFur_MaterialProperties5.subRenders[num16])
						{
							xFur_MaterialProperties5.subRenders[num16].enabled = num16 < 5;
						}
					}
					lodStep = 15;
				}
				else if (num < 80f)
				{
					for (int num17 = 0; num17 < xFur_MaterialProperties5.subRenders.Length; num17++)
					{
						if ((bool)xFur_MaterialProperties5.subRenders[num17])
						{
							xFur_MaterialProperties5.subRenders[num17].enabled = num17 < 6;
						}
					}
					lodStep = 18;
				}
				else if (num < 90f)
				{
					for (int num18 = 0; num18 < xFur_MaterialProperties5.subRenders.Length; num18++)
					{
						if ((bool)xFur_MaterialProperties5.subRenders[num18])
						{
							xFur_MaterialProperties5.subRenders[num18].enabled = num18 < 7;
						}
					}
					lodStep = 21;
				}
				else
				{
					for (int num19 = 0; num19 < xFur_MaterialProperties5.subRenders.Length; num19++)
					{
						if ((bool)xFur_MaterialProperties5.subRenders[num19])
						{
							xFur_MaterialProperties5.subRenders[num19].enabled = true;
						}
					}
					lodStep = 24;
				}
				systemOwner.XFur_SwitchMaterialSamples(xFur_MaterialProperties5);
			}
		}
		if (XFur_LODLevel != num7)
		{
			XFur_LODLevel = num7;
		}
	}

	public override void Module_UpdateFurData(ref MaterialPropertyBlock m)
	{
		m.SetFloat("_FurStep", lodStep);
	}

	private float GetScreenSizePercentage(Camera cam)
	{
		float num = systemOwner.rend.bounds.extents.magnitude * 57.29578f / (Vector3.Distance(systemOwner.transform.position, cam.transform.position) / 60f);
		return num / (float)Screen.width * 10f;
	}
}
