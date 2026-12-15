using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class GearBase : MonoBehaviour
{
	[Header("Root Bone Only Exist On This Gear")]
	public List<Transform> rootBoneOnlyOnThisGears;

	private SkinnedMeshRenderer m_targetSkin;

	public SkinnedMeshRenderer skinnedMeshRenderer;

	[Header("Name Of The Parent Of Root Bone")]
	public string parentBoneName;

	[Header("Any Constraint On This Gear")]
	public List<string> names;

	public List<ParentConstraint> parentConstraints;

	public List<int> indexes;

	private Dictionary<string, List<ParentConstraint>> m_nameToParentConstraintDic;

	private Dictionary<string, List<int>> nameToSourceIndexDic;

	[Header("Smoke Parameters")]
	public Color colorInSmoke = Color.black;

	[Range(0f, 1f)]
	public float colorPercentInSmoke = 0.1f;

	public SkinnedMeshRenderer targetSkin
	{
		get
		{
			return m_targetSkin;
		}
		set
		{
			if (m_targetSkin != value)
			{
				m_targetSkin = value;
				if (value != null)
				{
					AttachToTargetSkin();
					OnSetTargetSkin();
				}
			}
		}
	}

	private Dictionary<string, List<ParentConstraint>> nameToParentConstraintDic
	{
		get
		{
			if (m_nameToParentConstraintDic == null)
			{
				m_nameToParentConstraintDic = new Dictionary<string, List<ParentConstraint>>();
				nameToSourceIndexDic = new Dictionary<string, List<int>>();
				for (int i = 0; i < names.Count; i++)
				{
					if (m_nameToParentConstraintDic.ContainsKey(names[i]))
					{
						m_nameToParentConstraintDic[names[i]].Add(parentConstraints[i]);
						nameToSourceIndexDic[names[i]].Add(indexes[i]);
						continue;
					}
					List<ParentConstraint> value = new List<ParentConstraint> { parentConstraints[i] };
					m_nameToParentConstraintDic.Add(names[i], value);
					List<int> value2 = new List<int> { indexes[i] };
					nameToSourceIndexDic.Add(names[i], value2);
				}
			}
			return m_nameToParentConstraintDic;
		}
	}

	protected virtual void OnSetTargetSkin()
	{
		DynamicBone[] components = GetComponents<DynamicBone>();
		DynamicBone[] array = components;
		foreach (DynamicBone dynamicBone in array)
		{
			dynamicBone.m_Colliders = targetSkin.transform.parent.GetComponent<GearMananger>().dynamicBoneColliders;
		}
	}

	private void AttachToTargetSkin()
	{
		List<Transform> list = new List<Transform>();
		Transform rootBone = null;
		Transform[] bones = skinnedMeshRenderer.bones;
		foreach (Transform item in bones)
		{
			list.Add(item);
		}
		Transform[] bones2 = targetSkin.bones;
		foreach (Transform transform in bones2)
		{
			for (int k = 0; k < list.Count; k++)
			{
				if (transform.name == list[k].name)
				{
					list[k] = transform;
				}
				if (transform.name == skinnedMeshRenderer.rootBone.name)
				{
					rootBone = transform;
				}
			}
			if (transform.name == parentBoneName)
			{
				foreach (Transform rootBoneOnlyOnThisGear in rootBoneOnlyOnThisGears)
				{
					Vector3 localPosition = rootBoneOnlyOnThisGear.localPosition;
					Quaternion localRotation = rootBoneOnlyOnThisGear.localRotation;
					Vector3 localScale = rootBoneOnlyOnThisGear.localScale;
					rootBoneOnlyOnThisGear.parent = transform;
					rootBoneOnlyOnThisGear.localPosition = localPosition;
					rootBoneOnlyOnThisGear.localRotation = localRotation;
					rootBoneOnlyOnThisGear.localScale = localScale;
				}
			}
			if (!nameToParentConstraintDic.ContainsKey(transform.name))
			{
				continue;
			}
			foreach (ParentConstraint item2 in nameToParentConstraintDic[transform.name])
			{
				foreach (int item3 in nameToSourceIndexDic[transform.name])
				{
					ConstraintSource source = item2.GetSource(item3);
					source.sourceTransform = transform;
					item2.SetSource(item3, source);
				}
			}
		}
		skinnedMeshRenderer.bones = list.ToArray();
		skinnedMeshRenderer.rootBone = rootBone;
	}

	protected virtual void Start()
	{
	}

	protected virtual void Update()
	{
	}

	private void OnDestroy()
	{
		foreach (Transform rootBoneOnlyOnThisGear in rootBoneOnlyOnThisGears)
		{
			if (rootBoneOnlyOnThisGear != null)
			{
				Object.Destroy(rootBoneOnlyOnThisGear.gameObject);
			}
		}
	}
}
