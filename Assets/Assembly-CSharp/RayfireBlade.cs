using RayFire;
using UnityEngine;

[AddComponentMenu("RayFire/Rayfire Blade")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-blade-component/")]
public class RayfireBlade : MonoBehaviour
{
	public enum CutType
	{
		Enter,
		Exit,
		EnterExit
	}

	public CutType cutType = CutType.Exit;

	public PlaneType sliceType = PlaneType.XY;

	[HideInInspector]
	public Vector3[] enterPlane = null;

	[HideInInspector]
	public Vector3[] exitPlane = null;

	[HideInInspector]
	public Collider colLider = null;

	[Header("Filters")]
	[HideInInspector]
	public int mask = -1;

	[HideInInspector]
	public string tagFilter = "Untagged";

	public RFSliceEvent sliceEvent = new RFSliceEvent();

	private void Awake()
	{
		DefineComponents();
	}

	private void OnTriggerEnter(Collider col)
	{
		if (cutType == CutType.Enter)
		{
			Slice(col.gameObject, GetSlicePlane());
		}
		else if (cutType == CutType.EnterExit)
		{
			enterPlane = GetSlicePlane();
		}
	}

	private void OnTriggerExit(Collider col)
	{
		if (cutType == CutType.Exit)
		{
			Slice(col.gameObject, GetSlicePlane());
		}
		else if (cutType == CutType.EnterExit)
		{
			exitPlane = GetSlicePlane();
			Slice(slicePlane: new Vector3[2]
			{
				(enterPlane[0] + exitPlane[0]) / 2f,
				(enterPlane[1] + exitPlane[1]) / 2f
			}, targetObject: col.gameObject);
		}
	}

	private void Slice(GameObject targetObject, Vector3[] slicePlane)
	{
		if ((!(tagFilter != "Untagged") || !(targetObject.tag != tagFilter)) && LayerCheck(targetObject.layer))
		{
			RayfireRigid component = targetObject.GetComponent<RayfireRigid>();
			if (!(component == null) && component.demolitionType != 0 && component.demolition.sliceByBlade && component.demolition.available && component.demolition.State)
			{
				component.AddSlicePlane(slicePlane);
				sliceEvent.InvokeLocalEvent(this);
				RFSliceEvent.InvokeGlobalEvent(this);
			}
		}
	}

	private Vector3[] GetSlicePlane()
	{
		Vector3[] array = new Vector3[2]
		{
			base.transform.position,
			default(Vector3)
		};
		if (sliceType == PlaneType.XY)
		{
			array[1] = base.transform.forward;
		}
		else if (sliceType == PlaneType.XZ)
		{
			array[1] = base.transform.up;
		}
		else if (sliceType == PlaneType.YZ)
		{
			array[1] = base.transform.right;
		}
		return array;
	}

	private bool LayerCheck(int layerId)
	{
		return mask == (mask | (1 << layerId));
	}

	private void DefineComponents()
	{
		colLider = GetComponent<Collider>();
		if (colLider == null)
		{
			colLider = base.gameObject.AddComponent<MeshCollider>();
			((MeshCollider)colLider).convex = true;
		}
		colLider.isTrigger = true;
	}
}
