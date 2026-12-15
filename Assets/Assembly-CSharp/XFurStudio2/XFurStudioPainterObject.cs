using UnityEngine;

namespace XFurStudio2;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody), typeof(SphereCollider))]
[ExecuteAlways]
public class XFurStudioPainterObject : MonoBehaviour
{
	public enum PainterShape
	{
		Spherical,
		Box
	}

	public PainterShape PainterObjectShape;

	public XFurStudioAPI.PaintDataMode PaintDataMode = XFurStudioAPI.PaintDataMode.SnowFX;

	public Vector4 ColorBlendMask;

	public bool InvertBrush;

	public float BrushOpacity = 1f;

	public float BrushHardness = 1f;

	public Color BrushColor = Color.white;

	public Vector3 BoxSize = Vector3.one;

	public float Radius = 0.5f;

	[SerializeField]
	protected BoxCollider bCollider;

	[SerializeField]
	protected SphereCollider sCollider;

	[SerializeField]
	protected Rigidbody bRigid;

	private Vector3 prevPos;

	private int testPos;

	private void Awake()
	{
		GetComponent<Rigidbody>().isKinematic = true;
	}

	private void Update()
	{
		if (testPos == 1)
		{
			prevPos = base.transform.position;
			testPos = 0;
		}
		else
		{
			testPos = 1;
		}
		if (!bCollider)
		{
			bCollider = GetComponent<BoxCollider>();
		}
		if (!sCollider)
		{
			sCollider = GetComponent<SphereCollider>();
		}
		if (!bRigid)
		{
			bRigid = GetComponent<Rigidbody>();
		}
		bRigid.isKinematic = true;
		Rigidbody rigidbody = bRigid;
		BoxCollider boxCollider = bCollider;
		HideFlags hideFlags2 = (sCollider.hideFlags = HideFlags.HideInInspector);
		HideFlags hideFlags4 = (boxCollider.hideFlags = hideFlags2);
		rigidbody.hideFlags = hideFlags4;
		bCollider.size = BoxSize;
		sCollider.radius = Radius;
		sCollider.enabled = PainterObjectShape == PainterShape.Spherical;
		bCollider.enabled = PainterObjectShape != PainterShape.Spherical;
		BoxCollider boxCollider2 = bCollider;
		bool isTrigger = (sCollider.isTrigger = true);
		boxCollider2.isTrigger = isTrigger;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
		if (PainterObjectShape == PainterShape.Spherical)
		{
			Gizmos.DrawSphere(base.transform.position, Radius);
		}
		else
		{
			Gizmos.DrawCube(base.transform.position, BoxSize);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		XFurStudioInstance componentInChildren = other.transform.root.GetComponentInChildren<XFurStudioInstance>();
		if (!componentInChildren || PainterObjectShape != 0)
		{
			return;
		}
		Color brushColor = BrushColor;
		float num = BrushOpacity;
		float brushHardness = BrushHardness;
		if (PaintDataMode == XFurStudioAPI.PaintDataMode.FurGrooming)
		{
			for (int i = 0; i < componentInChildren.FurDataProfiles.Length; i++)
			{
				if (componentInChildren.MainRenderer.isFurMaterial[i])
				{
					XFurStudioAPI.Groom(componentInChildren, i, base.transform.position, (base.transform.position - componentInChildren.transform.position).normalized, Radius, num, brushHardness, (base.transform.position - prevPos).normalized);
				}
			}
			return;
		}
		if (PaintDataMode == XFurStudioAPI.PaintDataMode.FurMask || PaintDataMode == XFurStudioAPI.PaintDataMode.FurMask || PaintDataMode == XFurStudioAPI.PaintDataMode.FurMask || PaintDataMode == XFurStudioAPI.PaintDataMode.FurMask)
		{
			brushColor = (InvertBrush ? Color.black : Color.white);
			if (PaintDataMode == XFurStudioAPI.PaintDataMode.FurMask)
			{
				num = 1f;
				brushHardness = 1f;
			}
		}
		else if (PaintDataMode == XFurStudioAPI.PaintDataMode.SnowFX || PaintDataMode == XFurStudioAPI.PaintDataMode.BloodFX || PaintDataMode == XFurStudioAPI.PaintDataMode.WaterFX)
		{
			num *= Time.deltaTime;
		}
		for (int j = 0; j < componentInChildren.FurDataProfiles.Length; j++)
		{
			if (componentInChildren.MainRenderer.isFurMaterial[j])
			{
				XFurStudioAPI.Paint(componentInChildren, PaintDataMode, j, base.transform.position, (base.transform.position - componentInChildren.transform.position).normalized, Radius, num, brushHardness, brushColor, Texture2D.whiteTexture);
			}
		}
	}
}
