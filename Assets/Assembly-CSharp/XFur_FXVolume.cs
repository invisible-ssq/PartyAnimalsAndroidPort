using System.Collections.Generic;
using UnityEngine;
using XFurStudio;

[ExecuteInEditMode]
public class XFur_FXVolume : MonoBehaviour
{
	public enum FXToApply
	{
		Blood,
		Snow,
		Water
	}

	[HideInInspector]
	public BoxCollider fxCollider;

	public FXToApply effectToApply;

	[Range(0f, 1f)]
	public float effectIntensity = 1f;

	public Vector3 effectSize = new Vector3(1f, 1f, 1f);

	private Mesh m;

	private float timer = 0f;

	private void OnEnable()
	{
		if (!fxCollider)
		{
			fxCollider = base.gameObject.AddComponent<BoxCollider>();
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

	private void OnDrawGizmos()
	{
		Gizmos.color = new Color(1f, 0f, 1f, 0.45f);
		Gizmos.DrawCube(base.transform.position, effectSize);
	}

	private void Update()
	{
		fxCollider.size = effectSize;
	}

	private void OnTriggerStay(Collider other)
	{
		if (!(Time.timeSinceLevelLoad > timer))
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
				if (ContainsPoint(componentInChildren.transform.TransformPoint(vertices[furVertices[i]])))
				{
					list.Add(furVertices[i]);
				}
			}
			componentInChildren.fxModule.ApplyEffect((int)effectToApply, list.ToArray(), effectIntensity);
		}
		timer += Random.Range(0.1f, 0.5f);
	}

	public bool ContainsPoint(Vector3 point)
	{
		Vector3 vector = base.transform.InverseTransformPoint(point);
		if (vector.x < effectSize.x * 0.5f && vector.x > effectSize.x * -0.5f && vector.y < effectSize.y * 0.5f && vector.y > effectSize.y * -0.5f && vector.z < effectSize.z * 0.5f && vector.z > effectSize.z * -0.5f)
		{
			return true;
		}
		return false;
	}
}
