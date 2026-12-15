using System.Collections;
using System.Collections.Generic;
using RayFire;
using UnityEngine;

[AddComponentMenu("RayFire/Rayfire Activator")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-activator-component/")]
public class RayfireActivator : MonoBehaviour
{
	public enum ActivationType
	{
		OnEnter,
		OnExit
	}

	public enum AnimationType
	{
		ByPositionList,
		ByStaticLine,
		ByDynamicLine
	}

	public enum GizmoType
	{
		Sphere,
		Box,
		Collider
	}

	[Header("Gizmo")]
	public bool showGizmo = true;

	public GizmoType gizmoType = GizmoType.Sphere;

	[Range(0.1f, 100f)]
	public float sphereRadius = 5f;

	public Vector3 boxSize = new Vector3(5f, 2f, 5f);

	[Header("Activation")]
	public ActivationType type = ActivationType.OnEnter;

	[Range(0f, 100f)]
	public float delay = 0f;

	[Header("Animation")]
	[Range(0.1f, 100f)]
	public float duration = 3f;

	[Range(1f, 50f)]
	public float scaleAnimation = 1f;

	public AnimationType positionAnimation = AnimationType.ByPositionList;

	public LineRenderer line;

	public List<Vector3> positionList;

	private bool animating = false;

	private float pathRatio = 0f;

	private float lineLength = 0f;

	private List<float> checkpoints = new List<float>();

	private float delta;

	private float deltaRatioStep;

	private float distDeltaStep;

	private float distRatio;

	private float timePassed;

	private int activeSegment;

	private Vector3 positionStart;

	private Vector3 scaleStart;

	private void Awake()
	{
		ColliderCheck();
		positionStart = base.transform.position;
		scaleStart = base.transform.localScale;
	}

	private void OnTriggerEnter(Collider coll)
	{
		if (type == ActivationType.OnEnter)
		{
			ActivationCheck(coll);
		}
	}

	private void OnTriggerExit(Collider coll)
	{
		if (type == ActivationType.OnExit)
		{
			ActivationCheck(coll);
		}
	}

	private void ActivationCheck(Collider coll)
	{
		RayfireRigid component = coll.gameObject.GetComponent<RayfireRigid>();
		if (component != null && component.physics.byActivator && (component.simulationType == SimType.Inactive || component.simulationType == SimType.Kinematic))
		{
			if (delay <= 0f)
			{
				component.Activate();
			}
			else
			{
				StartCoroutine(DelayedActivationCor(component));
			}
		}
	}

	private IEnumerator DelayedActivationCor(RayfireRigid scrRigid)
	{
		yield return new WaitForSeconds(delay);
		if (scrRigid != null)
		{
			scrRigid.Activate();
		}
	}

	private void ColliderCheck()
	{
		if (gizmoType == GizmoType.Sphere)
		{
			SphereCollider sphereCollider = base.gameObject.AddComponent<SphereCollider>();
			sphereCollider.isTrigger = true;
			sphereCollider.radius = sphereRadius;
		}
		if (gizmoType == GizmoType.Box)
		{
			BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.size = boxSize;
		}
		if (gizmoType == GizmoType.Collider)
		{
			Collider[] components = GetComponents<Collider>();
			if (components.Length == 0)
			{
				Debug.Log(base.gameObject.name + " has no activation collider", base.gameObject);
			}
			Collider[] array = components;
			foreach (Collider collider in array)
			{
				collider.isTrigger = true;
			}
		}
	}

	public void TriggerAnimation()
	{
		if (!animating)
		{
			SetAnimation();
			if (positionList.Count < 2 && scaleAnimation == 1f)
			{
				Debug.Log("Position list is empty and scale is not animated");
			}
			else
			{
				StartCoroutine(AnimationCor());
			}
		}
	}

	private void SetAnimation()
	{
		if (positionAnimation == AnimationType.ByStaticLine || positionAnimation == AnimationType.ByDynamicLine)
		{
			SetWorldPointsByLine();
		}
		SetCheckPoints();
	}

	private void SetWorldPointsByLine()
	{
		if (line == null)
		{
			Debug.Log("Path line is not defined");
			return;
		}
		positionList = new List<Vector3>();
		for (int i = 0; i < line.positionCount; i++)
		{
			positionList.Add(line.transform.TransformPoint(line.GetPosition(i)));
		}
		if (line.loop)
		{
			positionList.Add(positionList[0]);
		}
	}

	private void SetCheckPoints()
	{
		if (positionList.Count < 2)
		{
			return;
		}
		lineLength = 0f;
		List<float> list = new List<float>();
		if (positionList.Count >= 2)
		{
			for (int i = 0; i < positionList.Count - 1; i++)
			{
				float num = Vector3.Distance(positionList[i], positionList[i + 1]);
				list.Add(num);
				lineLength += num;
			}
		}
		float num2 = 0f;
		checkpoints = new List<float>();
		for (int j = 0; j < list.Count; j++)
		{
			float num3 = list[j] / lineLength * 100f;
			checkpoints.Add(num2);
			num2 += num3;
		}
		checkpoints.Add(100f);
	}

	private IEnumerator AnimationCor()
	{
		if (animating)
		{
			yield break;
		}
		animating = true;
		if (positionList.Count >= 2)
		{
			base.transform.position = positionList[0];
		}
		while (timePassed < duration)
		{
			if (!animating)
			{
				yield break;
			}
			if (positionAnimation == AnimationType.ByDynamicLine)
			{
				SetAnimation();
			}
			delta = Time.deltaTime;
			timePassed += delta;
			if (positionList.Count >= 2)
			{
				deltaRatioStep = delta / duration;
				distDeltaStep = lineLength * deltaRatioStep;
				distRatio = distDeltaStep / lineLength * 100f;
				pathRatio += distRatio;
				activeSegment = GetSegment(pathRatio);
				Vector3 stepPos = Vector3.Lerp(t: (checkpoints[activeSegment + 1] - pathRatio) / (checkpoints[activeSegment + 1] - checkpoints[activeSegment]), a: positionList[activeSegment + 1], b: positionList[activeSegment]);
				base.transform.position = stepPos;
			}
			if (scaleAnimation > 1f)
			{
				Vector3 newScale = Vector3.Lerp(t: timePassed / duration, b: new Vector3(scaleAnimation, scaleAnimation, scaleAnimation), a: scaleStart);
				base.transform.localScale = newScale;
			}
			yield return null;
		}
		ResetData();
	}

	private int GetSegment(float ration)
	{
		if (checkpoints.Count > 2)
		{
			for (int i = 0; i < checkpoints.Count - 1; i++)
			{
				if (ration > checkpoints[i] && ration < checkpoints[i + 1])
				{
					return i;
				}
			}
			return checkpoints.Count - 2;
		}
		return 0;
	}

	private void ResetData()
	{
		animating = false;
		pathRatio = 0f;
		lineLength = 0f;
		checkpoints.Clear();
		delta = 0f;
		deltaRatioStep = 0f;
		distDeltaStep = 0f;
		distRatio = 0f;
		timePassed = 0f;
		activeSegment = 0;
	}

	public void StopAnimation()
	{
		animating = false;
	}

	public void ResetAnimation()
	{
		ResetData();
		base.transform.position = positionStart;
	}

	public void AddPosition(Vector3 newPos)
	{
		if (positionList.Count > 0 && newPos == positionList[positionList.Count - 1])
		{
			Debug.Log("Activator at the same position");
		}
		else if (positionList.Count == 0 || newPos != positionList[positionList.Count - 1])
		{
			positionList.Add(newPos);
		}
	}
}
