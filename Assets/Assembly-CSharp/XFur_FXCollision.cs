using System.Collections.Generic;
using UnityEngine;
using XFurStudio;

[ExecuteInEditMode]
public class XFur_FXCollision : MonoBehaviour
{
	[HideInInspector]
	public SphereCollider fxCollider;

	public FXToApply effectToApply;

	public FXApplyMode contactMode = FXApplyMode.Constant;

	[Range(0f, 1f)]
	public float effectIntensity = 1f;

	public float effectRadius = 0.1f;

	private Mesh m;

	private float timer = 0f;

	private void OnEnable()
	{
		if (!fxCollider)
		{
			fxCollider = base.gameObject.AddComponent<SphereCollider>();
			fxCollider.isTrigger = true;
			fxCollider.hideFlags = HideFlags.HideInInspector;
		}
		else
		{
			fxCollider.hideFlags = HideFlags.HideInInspector;
		}
	}

	private void Start()
	{
		m = new Mesh();
	}

	private void Update()
	{
		fxCollider.radius = effectRadius;
	}

	private void OnTriggerEnter(Collider other)
	{
		XFur_System componentInChildren;
		if (contactMode == FXApplyMode.Constant || !(componentInChildren = other.transform.root.GetComponentInChildren<XFur_System>()) || !componentInChildren)
		{
			return;
		}
		int[] furVertices = componentInChildren.database.meshData[componentInChildren.database.XFur_ContainsMeshData(componentInChildren.OriginalMesh)].furVertices;
		if ((bool)componentInChildren.GetComponent<SkinnedMeshRenderer>())
		{
			componentInChildren.GetComponent<SkinnedMeshRenderer>().BakeMesh(m);
		}
		else
		{
			m = componentInChildren.Mesh;
		}
		Vector3[] vertices = m.vertices;
		List<int> list = new List<int>();
		for (int i = 0; i < furVertices.Length; i++)
		{
			if (Vector3.Distance(componentInChildren.transform.TransformPoint(vertices[furVertices[i]]), base.transform.TransformPoint(fxCollider.center)) < fxCollider.radius)
			{
				list.Add(furVertices[i]);
			}
		}
		componentInChildren.fxModule.ApplyEffect((int)effectToApply, list.ToArray(), effectIntensity);
	}

	private void OnTriggerStay(Collider other)
	{
		if (contactMode == FXApplyMode.OnEnter || !(Time.timeSinceLevelLoad > timer))
		{
			return;
		}
		XFur_System componentInChildren;
		if ((bool)(componentInChildren = other.transform.root.GetComponentInChildren<XFur_System>()) && (bool)componentInChildren)
		{
			int[] furVertices = componentInChildren.database.meshData[componentInChildren.database.XFur_ContainsMeshData(componentInChildren.OriginalMesh)].furVertices;
			if ((bool)componentInChildren.GetComponent<SkinnedMeshRenderer>())
			{
				componentInChildren.GetComponent<SkinnedMeshRenderer>().BakeMesh(m);
			}
			else
			{
				m = componentInChildren.Mesh;
			}
			Vector3[] vertices = m.vertices;
			List<int> list = new List<int>();
			for (int i = 0; i < furVertices.Length; i++)
			{
				if (Vector3.Distance(componentInChildren.transform.TransformPoint(vertices[furVertices[i]]), base.transform.TransformPoint(fxCollider.center)) < fxCollider.radius)
				{
					list.Add(furVertices[i]);
				}
			}
			componentInChildren.fxModule.ApplyEffect((int)effectToApply, list.ToArray(), effectIntensity);
		}
		timer += Random.Range(0.1f, 0.5f);
	}

	private void OnDisable()
	{
		if ((bool)fxCollider)
		{
			Object.DestroyImmediate(fxCollider);
		}
	}
}
