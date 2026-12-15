using System;
using UnityEngine;

namespace XFurStudio;

[Serializable]
public class XFur_CoatingModule : XFur_SystemModule
{
	public XFur_CoatingSettings[] coatingSettings = new XFur_CoatingSettings[0];

	public bool profileVariation;

	public bool randomizeAllParameters;

	public override void Module_Start(XFur_System owner)
	{
		systemOwner = owner;
		if (!systemOwner || !systemOwner.database)
		{
			return;
		}
		if (coatingSettings.Length != systemOwner.OriginalMesh.subMeshCount)
		{
			coatingSettings = new XFur_CoatingSettings[systemOwner.OriginalMesh.subMeshCount];
			for (int i = 0; i < coatingSettings.Length; i++)
			{
				coatingSettings[i] = new XFur_CoatingSettings();
				systemOwner.materialProfiles[i].CopyTo(ref coatingSettings[i].originalP);
			}
		}
		for (int j = 0; j < coatingSettings.Length; j++)
		{
			if (coatingSettings[j].originalP == null)
			{
				coatingSettings[j].originalP = new XFur_MaterialProperties();
			}
			systemOwner.materialProfiles[j].CopyTo(ref coatingSettings[j].originalP);
			coatingSettings[j].originalP.originalMat = systemOwner.materialProfiles[j].originalMat;
		}
		if (Application.isPlaying && base.State == XFurModuleState.Enabled)
		{
			RandomizeFur();
		}
	}

	public override void Module_Execute()
	{
	}

	public override void Module_End()
	{
	}

	public void RandomizeFur()
	{
		for (int i = 0; i < coatingSettings.Length; i++)
		{
			if (systemOwner.materialProfiles[i].furmatType == 2 && coatingSettings[i].coatingProfiles.Length != 0)
			{
				int num = UnityEngine.Random.Range(0, coatingSettings[i].coatingProfiles.Length);
				systemOwner.LoadXFurProfileAsset(coatingSettings[i].coatingProfiles[num], i);
				if (randomizeAllParameters && coatingSettings[i].coatingProfiles.Length > 1)
				{
					XFur_CoatingProfile xFur_CoatingProfile = coatingSettings[i].coatingProfiles[num];
					XFur_CoatingProfile xFur_CoatingProfile2 = coatingSettings[i].coatingProfiles[UnityEngine.Random.Range(0, coatingSettings[i].coatingProfiles.Length)];
					float t = UnityEngine.Random.Range(0f, 1f);
					systemOwner.materialProfiles[i].furLength = Mathf.Lerp(xFur_CoatingProfile.profile.furLength, xFur_CoatingProfile2.profile.furLength, t);
					systemOwner.materialProfiles[i].furThickness = Mathf.Lerp(xFur_CoatingProfile.profile.furThickness, xFur_CoatingProfile2.profile.furThickness, t);
					systemOwner.materialProfiles[i].furGlossiness = Mathf.Lerp(xFur_CoatingProfile.profile.furGlossiness, xFur_CoatingProfile2.profile.furGlossiness, t);
					systemOwner.materialProfiles[i].furOcclusion = Mathf.Lerp(xFur_CoatingProfile.profile.furOcclusion, xFur_CoatingProfile2.profile.furOcclusion, t);
					systemOwner.materialProfiles[i].furAnisoOffset = Mathf.Lerp(xFur_CoatingProfile.profile.furAnisoOffset, xFur_CoatingProfile2.profile.furAnisoOffset, t);
					systemOwner.materialProfiles[i].furRimPower = Mathf.Lerp(xFur_CoatingProfile.profile.furRimPower, xFur_CoatingProfile2.profile.furRimPower, t);
					systemOwner.materialProfiles[i].furColorA = Color.Lerp(xFur_CoatingProfile.profile.furColorA, xFur_CoatingProfile2.profile.furColorA, t);
					systemOwner.materialProfiles[i].furColorB = Color.Lerp(xFur_CoatingProfile.profile.furColorB, xFur_CoatingProfile2.profile.furColorB, t);
					systemOwner.materialProfiles[i].furSpecColor = Color.Lerp(xFur_CoatingProfile.profile.furSpecColor, xFur_CoatingProfile2.profile.furSpecColor, t);
					systemOwner.materialProfiles[i].furRimColor = Color.Lerp(xFur_CoatingProfile.profile.furRimColor, xFur_CoatingProfile2.profile.furRimColor, t);
				}
				if (profileVariation)
				{
					systemOwner.materialProfiles[i].furColorA = Color.Lerp(coatingSettings[i].coatingProfiles[num].furColorA_Min, coatingSettings[i].coatingProfiles[num].furColorA_Max, UnityEngine.Random.Range(0f, 1.1f));
					systemOwner.materialProfiles[i].furColorB = Color.Lerp(coatingSettings[i].coatingProfiles[num].furColorB_Min, coatingSettings[i].coatingProfiles[num].furColorB_Max, UnityEngine.Random.Range(0f, 1.1f));
				}
			}
		}
	}
}
