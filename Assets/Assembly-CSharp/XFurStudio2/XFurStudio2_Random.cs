using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFurStudio2;

[Serializable]
public class XFurStudio2_Random : XFurStudioModule
{
	[Serializable]
	public class RandomizationSettings
	{
		public bool Enabled;

		public int RandomizationMode = 1;

		public bool RandomizeColorMap;

		public bool RandomizeColorMix;

		public bool RandomizeDataMaps;

		public bool RandomizeFurStrands;

		public XFurTemplate RandomizeTo = new XFurTemplate(withDefaults: true);

		public List<XFurStudioFurProfile> RandomProfiles = new List<XFurStudioFurProfile>();
	}

	public bool RandomizeOnLoad = true;

	public List<RandomizationSettings> RandomSettings = new List<RandomizationSettings>();

	public override void Setup(XFurStudioInstance xfurOwner, bool update = false)
	{
		if (!update)
		{
			moduleName = "Randomization";
			moduleStatus = 3;
			isEnabled = true;
			version = "2.0";
			experimentalFeatures = false;
			hasMobileMode = true;
			hasSRPMode = true;
		}
		xfurInstance = xfurOwner;
	}

	public XFurStudio2_Random()
	{
	}

	public XFurStudio2_Random(XFurStudio2_Random source)
	{
		RandomSettings = source.RandomSettings;
		RandomizeOnLoad = source.RandomizeOnLoad;
		moduleName = source.moduleName;
		moduleStatus = source.moduleStatus;
		isEnabled = source.isEnabled;
		version = source.version;
		experimentalFeatures = source.experimentalFeatures;
		hasMobileMode = source.hasMobileMode;
		hasSRPMode = source.hasSRPMode;
	}

	public override void Load()
	{
		base.Load();
		if (RandomizeOnLoad)
		{
			RandomizeProfiles();
		}
	}

	public void RandomizeProfiles()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		for (int i = 0; i < RandomSettings.Count; i++)
		{
			switch (RandomSettings[i].RandomizationMode)
			{
			case 0:
			{
				float t = UnityEngine.Random.Range(0f, 1f);
				int num = UnityEngine.Random.Range(0, 2);
				if (RandomSettings[i].RandomizeColorMap && (bool)RandomSettings[i].RandomizeTo.FurColorMap && num < 1)
				{
					xfurInstance.FurDataProfiles[i].FurColorMap = RandomSettings[i].RandomizeTo.FurColorMap;
				}
				if (RandomSettings[i].RandomizeDataMaps)
				{
					if ((bool)RandomSettings[i].RandomizeTo.FurData0 && num < 1)
					{
						xfurInstance.FurDataProfiles[i].FurData0 = RandomSettings[i].RandomizeTo.FurData0;
					}
					if ((bool)RandomSettings[i].RandomizeTo.FurData1 && num < 1)
					{
						xfurInstance.FurDataProfiles[i].FurData1 = RandomSettings[i].RandomizeTo.FurData1;
					}
				}
				if (RandomSettings[i].RandomizeColorMix)
				{
					if ((bool)RandomSettings[i].RandomizeTo.FurColorVariation && num < 1)
					{
						xfurInstance.FurDataProfiles[i].FurColorVariation = RandomSettings[i].RandomizeTo.FurColorVariation;
					}
					xfurInstance.FurDataProfiles[i].FurColorA = Color.Lerp(RandomSettings[i].RandomizeTo.FurColorA, xfurInstance.FurDataProfiles[i].FurColorA, t);
					xfurInstance.FurDataProfiles[i].FurColorB = Color.Lerp(RandomSettings[i].RandomizeTo.FurColorB, xfurInstance.FurDataProfiles[i].FurColorA, t);
					xfurInstance.FurDataProfiles[i].FurColorC = Color.Lerp(RandomSettings[i].RandomizeTo.FurColorC, xfurInstance.FurDataProfiles[i].FurColorA, t);
					xfurInstance.FurDataProfiles[i].FurColorD = Color.Lerp(RandomSettings[i].RandomizeTo.FurColorD, xfurInstance.FurDataProfiles[i].FurColorA, t);
				}
				if (RandomSettings[i].RandomizeFurStrands && (bool)RandomSettings[i].RandomizeTo.FurStrandsAsset && num < 1)
				{
					xfurInstance.FurDataProfiles[i].FurStrandsAsset = RandomSettings[i].RandomizeTo.FurStrandsAsset;
				}
				xfurInstance.FurDataProfiles[i].FurMainTint = Color.Lerp(RandomSettings[i].RandomizeTo.FurMainTint, xfurInstance.FurDataProfiles[i].FurMainTint, t);
				xfurInstance.FurDataProfiles[i].FurLength = Mathf.Lerp(RandomSettings[i].RandomizeTo.FurLength, xfurInstance.FurDataProfiles[i].FurLength, t);
				xfurInstance.FurDataProfiles[i].FurThickness = Mathf.Lerp(RandomSettings[i].RandomizeTo.FurThickness, xfurInstance.FurDataProfiles[i].FurThickness, t);
				xfurInstance.FurDataProfiles[i].FurThicknessCurve = Mathf.Lerp(RandomSettings[i].RandomizeTo.FurThicknessCurve, xfurInstance.FurDataProfiles[i].FurThicknessCurve, t);
				xfurInstance.FurDataProfiles[i].FurOcclusion = Mathf.Lerp(RandomSettings[i].RandomizeTo.FurOcclusion, xfurInstance.FurDataProfiles[i].FurOcclusion, t);
				xfurInstance.FurDataProfiles[i].FurOcclusionCurve = Mathf.Lerp(RandomSettings[i].RandomizeTo.FurOcclusionCurve, xfurInstance.FurDataProfiles[i].FurOcclusionCurve, t);
				xfurInstance.FurDataProfiles[i].FurShadowsTint = Color.Lerp(RandomSettings[i].RandomizeTo.FurShadowsTint, xfurInstance.FurDataProfiles[i].FurShadowsTint, t);
				break;
			}
			case 1:
				if (RandomSettings[i].RandomProfiles.Count > 0)
				{
					int index2 = UnityEngine.Random.Range(0, RandomSettings[i].RandomProfiles.Count);
					if (RandomSettings[i].RandomProfiles[index2] != null)
					{
						xfurInstance.SetFurData(i, RandomSettings[i].RandomProfiles[index2].FurTemplate, RandomSettings[i].RandomizeColorMap, RandomSettings[i].RandomizeDataMaps, RandomSettings[i].RandomizeColorMix, RandomSettings[i].RandomizeFurStrands);
					}
				}
				break;
			case 2:
			{
				if (RandomSettings[i].RandomProfiles.Count <= 0)
				{
					break;
				}
				int index = UnityEngine.Random.Range(0, RandomSettings[i].RandomProfiles.Count);
				float t = UnityEngine.Random.Range(0f, 1f);
				int num = UnityEngine.Random.Range(0, 2);
				if (RandomSettings[i].RandomizeColorMap && (bool)RandomSettings[i].RandomProfiles[index].FurTemplate.FurColorMap && num < 1)
				{
					xfurInstance.FurDataProfiles[i].FurColorMap = RandomSettings[i].RandomProfiles[index].FurTemplate.FurColorMap;
				}
				if (RandomSettings[i].RandomizeDataMaps)
				{
					if ((bool)RandomSettings[i].RandomProfiles[index].FurTemplate.FurData0 && num < 1)
					{
						xfurInstance.FurDataProfiles[i].FurData0 = RandomSettings[i].RandomProfiles[index].FurTemplate.FurData0;
					}
					if ((bool)RandomSettings[i].RandomProfiles[index].FurTemplate.FurData1 && num < 1)
					{
						xfurInstance.FurDataProfiles[i].FurData1 = RandomSettings[i].RandomProfiles[index].FurTemplate.FurData1;
					}
				}
				if (RandomSettings[i].RandomizeColorMix)
				{
					if ((bool)RandomSettings[i].RandomProfiles[index].FurTemplate.FurColorVariation && num < 1)
					{
						xfurInstance.FurDataProfiles[i].FurColorVariation = RandomSettings[i].RandomProfiles[index].FurTemplate.FurColorVariation;
					}
					xfurInstance.FurDataProfiles[i].FurColorA = Color.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurColorA, xfurInstance.FurDataProfiles[i].FurColorA, t);
					xfurInstance.FurDataProfiles[i].FurColorB = Color.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurColorB, xfurInstance.FurDataProfiles[i].FurColorA, t);
					xfurInstance.FurDataProfiles[i].FurColorC = Color.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurColorC, xfurInstance.FurDataProfiles[i].FurColorA, t);
					xfurInstance.FurDataProfiles[i].FurColorD = Color.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurColorD, xfurInstance.FurDataProfiles[i].FurColorA, t);
				}
				if (RandomSettings[i].RandomizeFurStrands && (bool)RandomSettings[i].RandomProfiles[index].FurTemplate.FurStrandsAsset && num < 1)
				{
					xfurInstance.FurDataProfiles[i].FurStrandsAsset = RandomSettings[i].RandomProfiles[index].FurTemplate.FurStrandsAsset;
				}
				xfurInstance.FurDataProfiles[i].FurMainTint = Color.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurMainTint, xfurInstance.FurDataProfiles[i].FurMainTint, t);
				xfurInstance.FurDataProfiles[i].FurLength = Mathf.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurLength, xfurInstance.FurDataProfiles[i].FurLength, t);
				xfurInstance.FurDataProfiles[i].FurThickness = Mathf.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurThickness, xfurInstance.FurDataProfiles[i].FurThickness, t);
				xfurInstance.FurDataProfiles[i].FurThicknessCurve = Mathf.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurThicknessCurve, xfurInstance.FurDataProfiles[i].FurThicknessCurve, t);
				xfurInstance.FurDataProfiles[i].FurOcclusion = Mathf.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurOcclusion, xfurInstance.FurDataProfiles[i].FurOcclusion, t);
				xfurInstance.FurDataProfiles[i].FurOcclusionCurve = Mathf.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurOcclusionCurve, xfurInstance.FurDataProfiles[i].FurOcclusionCurve, t);
				xfurInstance.FurDataProfiles[i].FurShadowsTint = Color.Lerp(RandomSettings[i].RandomProfiles[index].FurTemplate.FurShadowsTint, xfurInstance.FurDataProfiles[i].FurShadowsTint, t);
				break;
			}
			}
		}
	}

	public void RandomizeProfiles(int index)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		switch (RandomSettings[index].RandomizationMode)
		{
		case 0:
		{
			float t = UnityEngine.Random.Range(0f, 1f);
			int num = UnityEngine.Random.Range(0, 2);
			if (RandomSettings[index].RandomizeColorMap && (bool)RandomSettings[index].RandomizeTo.FurColorMap && num < 1)
			{
				xfurInstance.FurDataProfiles[index].FurColorMap = RandomSettings[index].RandomizeTo.FurColorMap;
			}
			if (RandomSettings[index].RandomizeDataMaps)
			{
				if ((bool)RandomSettings[index].RandomizeTo.FurData0 && num < 1)
				{
					xfurInstance.FurDataProfiles[index].FurData0 = RandomSettings[index].RandomizeTo.FurData0;
				}
				if ((bool)RandomSettings[index].RandomizeTo.FurData1 && num < 1)
				{
					xfurInstance.FurDataProfiles[index].FurData1 = RandomSettings[index].RandomizeTo.FurData1;
				}
			}
			if (RandomSettings[index].RandomizeColorMix)
			{
				if ((bool)RandomSettings[index].RandomizeTo.FurColorVariation && num < 1)
				{
					xfurInstance.FurDataProfiles[index].FurColorVariation = RandomSettings[index].RandomizeTo.FurColorVariation;
				}
				xfurInstance.FurDataProfiles[index].FurColorA = Color.Lerp(RandomSettings[index].RandomizeTo.FurColorA, xfurInstance.FurDataProfiles[index].FurColorA, t);
				xfurInstance.FurDataProfiles[index].FurColorB = Color.Lerp(RandomSettings[index].RandomizeTo.FurColorB, xfurInstance.FurDataProfiles[index].FurColorA, t);
				xfurInstance.FurDataProfiles[index].FurColorC = Color.Lerp(RandomSettings[index].RandomizeTo.FurColorC, xfurInstance.FurDataProfiles[index].FurColorA, t);
				xfurInstance.FurDataProfiles[index].FurColorD = Color.Lerp(RandomSettings[index].RandomizeTo.FurColorD, xfurInstance.FurDataProfiles[index].FurColorA, t);
			}
			if (RandomSettings[index].RandomizeFurStrands && (bool)RandomSettings[index].RandomizeTo.FurStrandsAsset && num < 1)
			{
				xfurInstance.FurDataProfiles[index].FurStrandsAsset = RandomSettings[index].RandomizeTo.FurStrandsAsset;
			}
			xfurInstance.FurDataProfiles[index].FurMainTint = Color.Lerp(RandomSettings[index].RandomizeTo.FurMainTint, xfurInstance.FurDataProfiles[index].FurMainTint, t);
			xfurInstance.FurDataProfiles[index].FurLength = Mathf.Lerp(RandomSettings[index].RandomizeTo.FurLength, xfurInstance.FurDataProfiles[index].FurLength, t);
			xfurInstance.FurDataProfiles[index].FurThickness = Mathf.Lerp(RandomSettings[index].RandomizeTo.FurThickness, xfurInstance.FurDataProfiles[index].FurThickness, t);
			xfurInstance.FurDataProfiles[index].FurThicknessCurve = Mathf.Lerp(RandomSettings[index].RandomizeTo.FurThicknessCurve, xfurInstance.FurDataProfiles[index].FurThicknessCurve, t);
			xfurInstance.FurDataProfiles[index].FurOcclusion = Mathf.Lerp(RandomSettings[index].RandomizeTo.FurOcclusion, xfurInstance.FurDataProfiles[index].FurOcclusion, t);
			xfurInstance.FurDataProfiles[index].FurOcclusionCurve = Mathf.Lerp(RandomSettings[index].RandomizeTo.FurOcclusionCurve, xfurInstance.FurDataProfiles[index].FurOcclusionCurve, t);
			xfurInstance.FurDataProfiles[index].FurShadowsTint = Color.Lerp(RandomSettings[index].RandomizeTo.FurShadowsTint, xfurInstance.FurDataProfiles[index].FurShadowsTint, t);
			break;
		}
		case 1:
			if (RandomSettings[index].RandomProfiles.Count > 0)
			{
				int index3 = UnityEngine.Random.Range(0, RandomSettings[index].RandomProfiles.Count);
				if (RandomSettings[index].RandomProfiles[index3] != null)
				{
					xfurInstance.SetFurData(index, RandomSettings[index].RandomProfiles[index3].FurTemplate, RandomSettings[index].RandomizeColorMap, RandomSettings[index].RandomizeDataMaps, RandomSettings[index].RandomizeColorMix, RandomSettings[index].RandomizeFurStrands);
				}
			}
			break;
		case 2:
		{
			if (RandomSettings[index].RandomProfiles.Count <= 0)
			{
				break;
			}
			int index2 = UnityEngine.Random.Range(0, RandomSettings[index].RandomProfiles.Count);
			float t = UnityEngine.Random.Range(0f, 1f);
			int num = UnityEngine.Random.Range(0, 2);
			if (RandomSettings[index].RandomizeColorMap && (bool)RandomSettings[index].RandomProfiles[index2].FurTemplate.FurColorMap && num < 1)
			{
				xfurInstance.FurDataProfiles[index].FurColorMap = RandomSettings[index].RandomProfiles[index2].FurTemplate.FurColorMap;
			}
			if (RandomSettings[index].RandomizeDataMaps)
			{
				if ((bool)RandomSettings[index].RandomProfiles[index2].FurTemplate.FurData0 && num < 1)
				{
					xfurInstance.FurDataProfiles[index].FurData0 = RandomSettings[index].RandomProfiles[index2].FurTemplate.FurData0;
				}
				if ((bool)RandomSettings[index].RandomProfiles[index2].FurTemplate.FurData1 && num < 1)
				{
					xfurInstance.FurDataProfiles[index].FurData1 = RandomSettings[index].RandomProfiles[index2].FurTemplate.FurData1;
				}
			}
			if (RandomSettings[index].RandomizeColorMix)
			{
				if ((bool)RandomSettings[index].RandomProfiles[index2].FurTemplate.FurColorVariation && num < 1)
				{
					xfurInstance.FurDataProfiles[index].FurColorVariation = RandomSettings[index].RandomProfiles[index2].FurTemplate.FurColorVariation;
				}
				xfurInstance.FurDataProfiles[index].FurColorA = Color.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurColorA, xfurInstance.FurDataProfiles[index].FurColorA, t);
				xfurInstance.FurDataProfiles[index].FurColorB = Color.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurColorB, xfurInstance.FurDataProfiles[index].FurColorA, t);
				xfurInstance.FurDataProfiles[index].FurColorC = Color.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurColorC, xfurInstance.FurDataProfiles[index].FurColorA, t);
				xfurInstance.FurDataProfiles[index].FurColorD = Color.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurColorD, xfurInstance.FurDataProfiles[index].FurColorA, t);
			}
			if (RandomSettings[index].RandomizeFurStrands && (bool)RandomSettings[index].RandomProfiles[index2].FurTemplate.FurStrandsAsset && num < 1)
			{
				xfurInstance.FurDataProfiles[index].FurStrandsAsset = RandomSettings[index].RandomProfiles[index2].FurTemplate.FurStrandsAsset;
			}
			xfurInstance.FurDataProfiles[index].FurMainTint = Color.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurMainTint, xfurInstance.FurDataProfiles[index].FurMainTint, t);
			xfurInstance.FurDataProfiles[index].FurLength = Mathf.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurLength, xfurInstance.FurDataProfiles[index].FurLength, t);
			xfurInstance.FurDataProfiles[index].FurThickness = Mathf.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurThickness, xfurInstance.FurDataProfiles[index].FurThickness, t);
			xfurInstance.FurDataProfiles[index].FurThicknessCurve = Mathf.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurThicknessCurve, xfurInstance.FurDataProfiles[index].FurThicknessCurve, t);
			xfurInstance.FurDataProfiles[index].FurOcclusion = Mathf.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurOcclusion, xfurInstance.FurDataProfiles[index].FurOcclusion, t);
			xfurInstance.FurDataProfiles[index].FurOcclusionCurve = Mathf.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurOcclusionCurve, xfurInstance.FurDataProfiles[index].FurOcclusionCurve, t);
			xfurInstance.FurDataProfiles[index].FurShadowsTint = Color.Lerp(RandomSettings[index].RandomProfiles[index2].FurTemplate.FurShadowsTint, xfurInstance.FurDataProfiles[index].FurShadowsTint, t);
			break;
		}
		}
	}
}
