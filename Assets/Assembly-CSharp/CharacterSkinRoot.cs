using System.Collections.Generic;
using UnityEngine;

public class CharacterSkinRoot : MonoBehaviour
{
	public Transform hip;

	public Transform chest01;

	public Transform head01;

	public Transform lThigh;

	public Transform lCalfL01;

	public Transform rThigh;

	public Transform rCalf01;

	public Transform waist02;

	public Transform lArm;

	public Transform lUpperArm01;

	public Transform lForeArm01;

	public Transform rArm;

	public Transform rUpperArm01;

	public Transform rForeArm01;

	public SkinTransformUpdater rootSkinTransformUpdater;

	public SkinTransformUpdater hipSkinTransformUpdater;

	public SkinTransformUpdater chest01SkinTransformUpdater;

	public SkinTransformUpdater head01SkinTransformUpdater;

	public SkinTransformUpdater lThighSkinTransformUpdater;

	public SkinTransformUpdater lCalfL01SkinTransformUpdater;

	public SkinTransformUpdater rThighSkinTransformUpdater;

	public SkinTransformUpdater rCalf01SkinTransformUpdater;

	public SkinTransformUpdater waist02SkinTransformUpdater;

	public SkinTransformUpdater lArmSkinTransformUpdater;

	public SkinTransformUpdater lUpperArm01SkinTransformUpdater;

	public SkinTransformUpdater lForeArm01SkinTransformUpdater;

	public SkinTransformUpdater rArmSkinTransformUpdater;

	public SkinTransformUpdater rUpperArm01SkinTransformUpdater;

	public SkinTransformUpdater rForeArm01SkinTransformUpdater;

	public List<SkinTransformUpdater> allSkinTransformUpdaterList = new List<SkinTransformUpdater>();

	private void Awake()
	{
		AutoCreateSingleton<SkinTransformUpdaterManager>.singleton.AddSkinRoot(this);
	}

	private void Reset()
	{
		allSkinTransformUpdaterList.Clear();
		SkinTransformUpdater[] componentsInChildren = GetComponentsInChildren<SkinTransformUpdater>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			allSkinTransformUpdaterList.Add(componentsInChildren[i]);
		}
		hip = base.transform.Find("Body_hip");
		chest01 = hip.Find("Body_Chest_01");
		lThigh = hip.Find("Body_L_Thigh");
		lCalfL01 = hip.Find("Body_Calf_L_01");
		rThigh = hip.Find("Body_R_Thigh");
		rCalf01 = hip.Find("Body_Calf_R_01");
		waist02 = hip.Find("Body_Waist_02");
		head01 = chest01.Find("Body_Head_01");
		lArm = chest01.Find("Body_L_Arm");
		rArm = chest01.Find("Body_R_Arm");
		lUpperArm01 = lArm.Find("Body_UpperArm_L_01");
		lForeArm01 = lArm.Find("Body_ForeArm_L_01");
		rUpperArm01 = rArm.Find("Body_UpperArm_R_01");
		rForeArm01 = rArm.Find("Body_ForeArm_R_01");
		rootSkinTransformUpdater = GetComponent<SkinTransformUpdater>();
		hipSkinTransformUpdater = hip.GetComponent<SkinTransformUpdater>();
		chest01SkinTransformUpdater = chest01.GetComponent<SkinTransformUpdater>();
		lThighSkinTransformUpdater = lThigh.GetComponent<SkinTransformUpdater>();
		lCalfL01SkinTransformUpdater = lCalfL01.GetComponent<SkinTransformUpdater>();
		rThighSkinTransformUpdater = rThigh.GetComponent<SkinTransformUpdater>();
		rCalf01SkinTransformUpdater = rCalf01.GetComponent<SkinTransformUpdater>();
		waist02SkinTransformUpdater = waist02.GetComponent<SkinTransformUpdater>();
		head01SkinTransformUpdater = head01.GetComponent<SkinTransformUpdater>();
		lArmSkinTransformUpdater = lArm.GetComponent<SkinTransformUpdater>();
		rArmSkinTransformUpdater = rArm.GetComponent<SkinTransformUpdater>();
		lUpperArm01SkinTransformUpdater = lUpperArm01.GetComponent<SkinTransformUpdater>();
		lForeArm01SkinTransformUpdater = lForeArm01.GetComponent<SkinTransformUpdater>();
		rUpperArm01SkinTransformUpdater = rUpperArm01.GetComponent<SkinTransformUpdater>();
		rForeArm01SkinTransformUpdater = rForeArm01.GetComponent<SkinTransformUpdater>();
	}

	private void Update()
	{
		for (int i = 0; i < allSkinTransformUpdaterList.Count; i++)
		{
			SkinTransformUpdater skinTransformUpdater = allSkinTransformUpdaterList[i];
			if (skinTransformUpdater != null)
			{
				skinTransformUpdater.UpdateLogic();
			}
		}
	}

	public void FixedUpdateClientLogic()
	{
		for (int i = 0; i < allSkinTransformUpdaterList.Count; i++)
		{
			SkinTransformUpdater skinTransformUpdater = allSkinTransformUpdaterList[i];
			if (skinTransformUpdater != null)
			{
				skinTransformUpdater.FixedUpdateClientLogic();
			}
		}
	}
}
