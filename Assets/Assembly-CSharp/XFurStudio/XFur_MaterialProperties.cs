using System;
using UnityEngine;

namespace XFurStudio;

[Serializable]
public class XFur_MaterialProperties
{
	public float fullShadowLayers = 8f;

	public bool enableFullShadows;

	public float buffShadowLayers;

	public Material originalMat;

	public Material buffOriginalMat = null;

	public int furmatType;

	public int furmatIndex = 0;

	public int furmatSamples = 2;

	public int furmatTriplanar;

	public int furmatRenderSkin = 1;

	public int furmatForceUV2Grooming;

	public int furmatCollision = 1;

	public int furmatShadowsMode = 0;

	public int furmatReadBaseSkin = 0;

	public int furmatReadBaseFur = 0;

	public int furmatReadFurNoise = 0;

	public float furmatAnisoOffset = 0.5f;

	public float furmatTriplanarScale = 0.5f;

	public Texture2D furmatBaseTex;

	public Texture2D furmatNormalmap;

	public Texture2D furmatGlossSpecular;

	public Texture2D furmatOcclusion;

	public Texture2D furmatFurColorMap;

	public Texture2D furmatFurNoiseMap;

	public Texture2D furmatData0;

	public Texture2D furmatData1;

	public Texture2D furmatPainter;

	public Color furmatSpecular = new Color(0.2f, 0.2f, 0.2f, 1f);

	public Color furmatFurSpecular = new Color(0.2f, 0.2f, 0.2f, 1f);

	public Color furmatBaseColor = Color.white;

	public Color furmatFurColorA = Color.white;

	public Color furmatFurColorB = Color.white;

	public float furmatSmoothness = 0.25f;

	public float furmatFurSmoothness = 0.25f;

	public float furmatFurOcclusion = 0.5f;

	public float furmatFurCutoff = 0.25f;

	public float furmatFurLength = 0.25f;

	public float furmatFurThickness = 0.25f;

	public float furmatUV1 = 1f;

	public float furmatFurUV1 = 2f;

	public float furmatFurUV2 = 4f;

	public bool originalSynch;

	public Color furmatFurRim = Color.gray;

	public float furmatFurRimPower = 0.2f;

	public Renderer[] subRenders = new Renderer[0];

	public Vector4 furmatDirection = new Vector4(0.2f, 0.2f, 0.2f, 0.2f);

	public float furmatPowerUpIntensity = 0f;

	public bool useTriplanarFur
	{
		get
		{
			return furmatTriplanar == 1;
		}
		set
		{
			furmatTriplanar = ((!value) ? 1 : 0);
		}
	}

	public bool isStandardMaterial => furmatType != 2;

	public float furLength
	{
		get
		{
			return furmatFurLength;
		}
		set
		{
			furmatFurLength = value;
		}
	}

	public float furThickness
	{
		get
		{
			return furmatFurThickness;
		}
		set
		{
			furmatFurThickness = value;
		}
	}

	public float furOcclusion
	{
		get
		{
			return furmatFurOcclusion;
		}
		set
		{
			furmatFurOcclusion = value;
		}
	}

	public float furGlossiness
	{
		get
		{
			return furmatFurSmoothness;
		}
		set
		{
			furmatFurSmoothness = value;
		}
	}

	public float furAnisoOffset
	{
		get
		{
			return furmatAnisoOffset;
		}
		set
		{
			furmatAnisoOffset = value;
		}
	}

	public float furCutoff
	{
		get
		{
			return furmatFurCutoff;
		}
		set
		{
			furmatFurCutoff = value;
		}
	}

	public float furRimPower
	{
		get
		{
			return furmatFurRimPower;
		}
		set
		{
			furmatFurRimPower = value;
		}
	}

	public Texture2D skinTexture
	{
		get
		{
			return furmatBaseTex;
		}
		set
		{
			furmatBaseTex = value;
		}
	}

	public Texture2D skinNormalmap
	{
		get
		{
			return furmatNormalmap;
		}
		set
		{
			furmatNormalmap = value;
		}
	}

	public Texture2D furColorMap
	{
		get
		{
			return furmatFurColorMap;
		}
		set
		{
			furmatFurColorMap = value;
		}
	}

	public Texture2D furDataMap
	{
		get
		{
			return furmatData0;
		}
		set
		{
			furmatData0 = value;
		}
	}

	public Texture2D furGroomMap
	{
		get
		{
			return furmatData1;
		}
		set
		{
			furmatData1 = value;
		}
	}

	public Texture2D furGenMapA
	{
		get
		{
			return furmatFurNoiseMap;
		}
		set
		{
			furmatFurNoiseMap = value;
		}
	}

	public Color skinColor
	{
		get
		{
			return furmatBaseColor;
		}
		set
		{
			furmatBaseColor = value;
		}
	}

	public Color specColor
	{
		get
		{
			return furmatSpecular;
		}
		set
		{
			furmatSpecular = value;
		}
	}

	public Color furSpecColor
	{
		get
		{
			return furmatFurSpecular;
		}
		set
		{
			furmatFurSpecular = value;
		}
	}

	public Color furRimColor
	{
		get
		{
			return furmatFurRim;
		}
		set
		{
			furmatFurRim = value;
		}
	}

	public Color furColorA
	{
		get
		{
			return furmatFurColorA;
		}
		set
		{
			furmatFurColorA = value;
		}
	}

	public Color furColorB
	{
		get
		{
			return furmatFurColorB;
		}
		set
		{
			furmatFurColorB = value;
		}
	}

	public float furTriplanarScale
	{
		get
		{
			return furmatTriplanarScale;
		}
		set
		{
			furmatTriplanarScale = value;
		}
	}

	public float mainUVScale
	{
		get
		{
			return furmatUV1;
		}
		set
		{
			furmatUV1 = value;
		}
	}

	public float furUVScale
	{
		get
		{
			return furmatFurUV1;
		}
		set
		{
			furmatFurUV1 = value;
		}
	}

	public float furUVScale2
	{
		get
		{
			return furmatFurUV2;
		}
		set
		{
			furmatFurUV2 = value;
		}
	}

	public float furPowerUpIntensity
	{
		get
		{
			return furmatPowerUpIntensity;
		}
		set
		{
			furmatPowerUpIntensity = value;
		}
	}

	public bool lowQualityLod { get; set; }

	public void SynchToOriginalMat()
	{
		if (originalMat == buffOriginalMat)
		{
			return;
		}
		buffOriginalMat = originalMat;
		if (!originalMat.shader.name.Contains("XFur"))
		{
			furmatType = 0;
			return;
		}
		furmatType = (originalMat.shader.name.Contains("Legacy") ? 1 : 2);
		if (furmatType == 2)
		{
			if (furmatReadBaseSkin == 0)
			{
				furmatBaseColor = originalMat.GetColor("_BaseColor");
				furmatBaseTex = (Texture2D)originalMat.GetTexture("_BaseTex");
				furmatOcclusion = (Texture2D)originalMat.GetTexture("_OcclusionMap");
				furmatNormalmap = (Texture2D)originalMat.GetTexture("_Normalmap");
				furmatGlossSpecular = (Texture2D)originalMat.GetTexture("_GlossSpecular");
				furmatSpecular = originalMat.GetColor("_BaseSpecular");
				furmatSmoothness = originalMat.GetFloat("_BaseSmoothness");
				furmatBaseTex = (Texture2D)originalMat.GetTexture("_BaseTex");
			}
			if (furmatReadBaseFur == 0)
			{
				furmatFurColorA = originalMat.GetColor("_FurColorA");
				furmatFurColorB = originalMat.GetColor("_FurColorB");
				furmatFurRim = originalMat.GetColor("_RimColor");
				furmatFurSpecular = originalMat.GetColor("_FurSpecular");
				furmatData0 = (Texture2D)originalMat.GetTexture("_FurData0");
				furmatData1 = (Texture2D)originalMat.GetTexture("_FurData1");
				furmatFurRimPower = originalMat.GetFloat("_FurRimStrength");
				furmatFurLength = originalMat.GetFloat("_FurLength");
				furmatFurThickness = originalMat.GetFloat("_FurThin");
				furmatFurOcclusion = originalMat.GetFloat("_FurOcclusion");
				furmatFurCutoff = originalMat.GetFloat("_FurCutoff");
				furmatUV1 = originalMat.GetFloat("_UV0Scale1");
				furmatFurUV1 = originalMat.GetFloat("_UV1Scale1");
				furmatFurUV2 = originalMat.GetFloat("_UV1Scale2");
				furmatFurSmoothness = originalMat.GetFloat("_FurSmoothness");
				furmatDirection = originalMat.GetVector("_FurDirection");
				furmatForceUV2Grooming = (int)originalMat.GetFloat("_UV2Grooming");
				furmatTriplanarScale = originalMat.GetFloat("_TriplanarScale");
				furmatTriplanar = (int)originalMat.GetFloat("_TriplanarMode");
				furmatPowerUpIntensity = originalMat.GetFloat("_PowerUpIntensity");
			}
			if (furmatReadFurNoise == 0)
			{
				furmatFurNoiseMap = (Texture2D)originalMat.GetTexture("_FurNoiseMap");
			}
		}
	}

	public void CopyTo(ref XFur_MaterialProperties dest)
	{
		dest.furAnisoOffset = furAnisoOffset;
		dest.skinColor = skinColor;
		dest.skinTexture = skinTexture;
		dest.furmatCollision = furmatCollision;
		dest.furDataMap = furDataMap;
		dest.furGroomMap = furGroomMap;
		dest.furColorA = furColorA;
		dest.furColorB = furColorB;
		dest.furmatFurColorMap = furmatFurColorMap;
		dest.furmatFurCutoff = furmatFurCutoff;
		dest.furmatFurLength = furmatFurLength;
		dest.furmatFurNoiseMap = furmatFurNoiseMap;
		dest.furmatFurOcclusion = furmatFurOcclusion;
		dest.furmatFurRim = furmatFurRim;
		dest.furmatFurRimPower = furmatFurRimPower;
		dest.furmatFurSmoothness = furmatFurSmoothness;
		dest.furmatFurSpecular = furmatFurSpecular;
		dest.furmatFurThickness = furmatFurThickness;
		dest.furmatFurUV1 = furmatFurUV1;
		dest.furmatFurUV2 = furmatFurUV2;
		dest.furmatGlossSpecular = furmatGlossSpecular;
		dest.furmatNormalmap = furmatNormalmap;
		dest.furmatOcclusion = furmatOcclusion;
		dest.furmatSmoothness = furmatSmoothness;
		dest.furmatSpecular = furmatSpecular;
		dest.furmatUV1 = furmatUV1;
		dest.furmatPowerUpIntensity = furmatPowerUpIntensity;
	}
}
