using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RayFire;

[AddComponentMenu("RayFire/Rayfire Shatter")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-shatter-component/")]
public class RayfireShatter : MonoBehaviour
{
	[Header("Center")]
	[HideInInspector]
	public bool showCenter = false;

	[HideInInspector]
	public Vector3 centerPosition;

	[HideInInspector]
	public Quaternion centerDirection;

	[HideInInspector]
	public Vector3 centerRotation;

	[Header("Components")]
	[HideInInspector]
	public Transform transForm = null;

	[HideInInspector]
	public MeshFilter meshFilter = null;

	[HideInInspector]
	public MeshRenderer meshRenderer = null;

	[Header("Variables")]
	[HideInInspector]
	public Mesh[] meshes = null;

	[HideInInspector]
	public Vector3[] pivots = null;

	[HideInInspector]
	public List<Transform> rootChildList = new List<Transform>();

	[HideInInspector]
	public List<GameObject> fragmentsAll = new List<GameObject>();

	[HideInInspector]
	public List<GameObject> fragmentsLast = new List<GameObject>();

	[Header("Fragments")]
	public FragType type = FragType.Voronoi;

	public RFVoronoi voronoi = new RFVoronoi();

	public RFSplinters splinters = new RFSplinters();

	public RFSplinters slabs = new RFSplinters();

	public RFRadial radial = new RFRadial();

	[HideInInspector]
	public RFCustom custom = new RFCustom();

	public RFSlice slice = new RFSlice();

	public RFTets tets = new RFTets();

	[Header("Properties")]
	[Range(0f, 100f)]
	public int seed = 1;

	public bool repair = true;

	public bool decompose = false;

	public bool copyComponents = false;

	public RFSurface interior = new RFSurface();

	public RFGlue gluing = new RFGlue();

	[HideInInspector]
	public int shatterMode = 1;

	[Header("Preview")]
	[HideInInspector]
	public bool colorPreview = false;

	[HideInInspector]
	public bool scalePreview = true;

	[HideInInspector]
	public float previewScale = 0f;

	private void Reset()
	{
		ResetCenter();
	}

	private void DefineComponents()
	{
		transForm = GetComponent<Transform>();
		meshFilter = GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = base.gameObject.AddComponent<MeshFilter>();
		}
		meshFilter.sharedMesh.subMeshCount = 2;
		meshRenderer = GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
		}
	}

	public void Fragment()
	{
		DefineComponents();
		if (meshFilter == null)
		{
			Debug.Log("Warning: Object has no meshfilter");
			return;
		}
		meshes = null;
		pivots = null;
		fragmentsLast.Clear();
		RFFragment.CacheMeshes(ref meshes, ref pivots, this, interior);
		if (meshes != null)
		{
			fragmentsLast = CreateFragments();
			fragmentsAll.AddRange(fragmentsLast);
		}
	}

	private List<GameObject> CreateFragments()
	{
		if (meshes == null)
		{
			return null;
		}
		GameObject[] array = new GameObject[meshes.Length];
		string text = base.gameObject.name;
		string text2 = text + "_sh_";
		GameObject gameObject = new GameObject(text + "_root");
		gameObject.transform.position = transForm.position;
		gameObject.transform.rotation = transForm.rotation;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.parent = transForm.parent;
		rootChildList.Add(gameObject.transform);
		GameObject gameObject2;
		if (copyComponents)
		{
			gameObject2 = Object.Instantiate(base.gameObject);
			gameObject2.transform.rotation = Quaternion.identity;
			gameObject2.transform.localScale = Vector3.one;
			Object.DestroyImmediate(gameObject2.GetComponent<RayfireShatter>());
		}
		else
		{
			gameObject2 = new GameObject();
			gameObject2.AddComponent<MeshFilter>();
			gameObject2.AddComponent<MeshRenderer>();
		}
		MeshRenderer component = gameObject2.GetComponent<MeshRenderer>();
		RFSurface.SetMaterial(meshRenderer, interior, component, meshFilter);
		for (int i = 0; i < meshes.Length; i++)
		{
			if (meshes[i].vertexCount != 0)
			{
				GameObject gameObject3 = Object.Instantiate(gameObject2);
				gameObject3.name = text2 + (i + 1);
				gameObject3.transform.position = transForm.position + pivots[i];
				gameObject3.transform.parent = gameObject.transform;
				MeshFilter component2 = gameObject3.GetComponent<MeshFilter>();
				component2.sharedMesh = meshes[i];
				component2.sharedMesh.name = gameObject3.name;
				MeshCollider component3 = gameObject3.GetComponent<MeshCollider>();
				if (component3 != null)
				{
					component3.sharedMesh = meshes[i];
				}
				array[i] = gameObject3;
			}
		}
		Object.DestroyImmediate(gameObject2);
		meshes = null;
		pivots = null;
		return array.ToList();
	}

	public void DeleteFragmentsLast()
	{
		if (rootChildList.Count <= 0)
		{
			return;
		}
		rootChildList.RemoveAll((Transform t) => t.Equals(null));
		if (rootChildList.Count != 0)
		{
			Transform transform = rootChildList[rootChildList.Count - 1];
			Object.DestroyImmediate(transform.gameObject);
			rootChildList.RemoveAt(rootChildList.Count - 1);
			fragmentsLast.Clear();
			fragmentsAll.RemoveAll((GameObject t) => t.Equals(null));
		}
	}

	public void DeleteFragmentsAll()
	{
		if (rootChildList.Count <= 0)
		{
			return;
		}
		rootChildList.RemoveAll((Transform t) => t.Equals(null));
		if (rootChildList.Count == 0)
		{
			return;
		}
		foreach (Transform rootChild in rootChildList)
		{
			Object.DestroyImmediate(rootChild.gameObject);
		}
		rootChildList.Clear();
		fragmentsLast.Clear();
		fragmentsAll.Clear();
	}

	public void ResetCenter()
	{
		centerPosition = Vector3.zero;
		centerDirection = Quaternion.identity;
	}
}
