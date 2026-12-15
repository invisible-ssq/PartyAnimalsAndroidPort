using System;
using UnityEngine;

namespace XFurStudio2;

[Serializable]
public struct XFurTemplate
{
	public bool DoubleSided;

	public bool ProbeUse;

	public float FurLength;

	public float FurThickness;

	public float FurThicknessCurve;

	public float FurOcclusion;

	public float FurOcclusionCurve;

	public float FurRimPower;

	public float FurSmoothness;

	public XFurStudioStrandsAsset FurStrandsAsset;

	public Texture FurColorVariation;

	public Color FurMainTint;

	public Color FurColorA;

	public Color FurColorB;

	public Color FurColorC;

	public Color FurColorD;

	public Color FurShadowsTint;

	public Color FurRim;

	public float FurRimBoost;

	public float FurUnderColorMod;

	public float FurOverColorMod;

	public float FurCurlAmountX;

	public float FurCurlAmountY;

	public float FurCurlSizeX;

	public float FurCurlSizeY;

	private bool SetupProperties;

	public bool ReceiveShadows;

	public bool CastShadows;

	public int FurSamples;

	public float FurUVTiling;

	public Texture FurColorMap;

	public Texture FurData0;

	public Texture FurData1;

	public float SelfWindStrength;

	public Texture SkinColorMap;

	public Texture SkinNormalMap;

	public Color SkinColor;

	public float SkinSmoothness;

	public XFurTemplate(bool withDefaults)
	{
		DoubleSided = false;
		ProbeUse = true;
		ReceiveShadows = (CastShadows = true);
		FurLength = 0.1f;
		FurThickness = 1f;
		FurSmoothness = 0.2f;
		FurThicknessCurve = 0.5f;
		FurShadowsTint = Color.black;
		FurOcclusion = 1f;
		FurOcclusionCurve = 0.5f;
		FurUnderColorMod = 0.25f;
		FurOverColorMod = 0.5f;
		FurStrandsAsset = null;
		FurSamples = 30;
		FurColorMap = null;
		FurColorVariation = null;
		FurData0 = null;
		FurData1 = null;
		FurUVTiling = 2f;
		SelfWindStrength = 1f;
		SkinSmoothness = 0.3f;
		SkinColorMap = null;
		SkinNormalMap = null;
		FurRimPower = 2.5f;
		FurRim = (SkinColor = (FurMainTint = (FurColorA = (FurColorB = (FurColorC = (FurColorD = Color.white))))));
		FurRimBoost = 1f;
		FurCurlAmountX = (FurCurlAmountY = (FurCurlSizeX = (FurCurlSizeY = 0f)));
		SetupProperties = true;
	}
}
