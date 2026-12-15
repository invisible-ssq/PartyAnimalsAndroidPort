using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[DisallowMultipleComponent]
[AddComponentMenu("RayFire/Rayfire Man")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-man-component/")]
public class RayfireMan : MonoBehaviour
{
	public static RayfireMan inst;

	[Space(2f)]
	[Header("Gravity")]
	public bool setGravity = false;

	[Range(0f, 1f)]
	public float multiplier = 1f;

	[Space(2f)]
	[Header("Infinite Fall")]
	public bool destroy = false;

	[Range(1f, 300f)]
	public float distance = 30f;

	[Space(2f)]
	[Header("Demolition")]
	[Range(0f, 5f)]
	public float globalSolidity = 1f;

	[Tooltip("Maximum time in milliseconds per frame allowed to be used for demolitions. Off if 0.")]
	[Range(0f, 0.1f)]
	public float timeQuota = 0.033f;

	[HideInInspector]
	public float maxTimeThisFrame = 0f;

	[Space(1f)]
	public RFManDemolition advancedDemolitionProperties = new RFManDemolition();

	[Space(2f)]
	[Header("Fragment pooling")]
	public bool enablePooling = true;

	[Range(1f, 300f)]
	public int poolLimit = 60;

	[HideInInspector]
	[Range(1f, 10f)]
	public int poolRate = 2;

	[HideInInspector]
	public List<RayfireRigid> poolList = new List<RayfireRigid>();

	[HideInInspector]
	public Transform poolRoot;

	[HideInInspector]
	public RayfireRigid poolInstance;

	[Header("About")]
	[HideInInspector]
	public Transform transForm;

	public static int buildMajor = 1;

	public static int buildMinor = 4;

	private bool nonRuntime = false;

	private void Awake()
	{
		SetInstance();
	}

	private void LateUpdate()
	{
		maxTimeThisFrame = 0f;
	}

	private void SetInstance()
	{
		if (inst == null)
		{
			inst = this;
		}
		if (inst != null)
		{
			if (inst == this)
			{
				SetVariables();
				StartPooling();
			}
			if (inst != this)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	private void SetVariables()
	{
		transForm = GetComponent<Transform>();
		advancedDemolitionProperties.currentAmount = 0;
		SetGravity();
	}

	private void SetGravity()
	{
		if (setGravity)
		{
			Physics.gravity = -9.81f * multiplier * Vector3.up;
		}
	}

	public static void RayFireManInit()
	{
		if (inst == null)
		{
			GameObject gameObject = new GameObject("RayFireMan");
			inst = gameObject.AddComponent<RayfireMan>();
		}
	}

	private void StartPooling()
	{
		CreatePoolRoot();
		CreateInstance();
		if (enablePooling)
		{
			StartCoroutine(StartPoolingCor());
		}
	}

	private void CreatePoolRoot()
	{
		if (poolRoot == null)
		{
			GameObject gameObject = new GameObject("Pool");
			poolRoot = gameObject.transform;
			poolRoot.position = transForm.position;
			poolRoot.parent = transForm;
		}
	}

	private IEnumerator StartPoolingCor()
	{
		poolList.Clear();
		while (enablePooling)
		{
			if (poolList.Count < poolLimit)
			{
				for (int i = 0; i < poolRate; i++)
				{
					poolList.Add(CreatePoolObject());
				}
			}
			yield return null;
		}
	}

	private RayfireRigid CreatePoolObject()
	{
		RayfireRigid rayfireRigid = Object.Instantiate(poolInstance);
		rayfireRigid.transform.parent = poolRoot;
		return rayfireRigid;
	}

	private void CreateInstance()
	{
		if (!(poolInstance != null))
		{
			poolInstance = CreateRigidInstance();
			poolInstance.transForm.position = transForm.position;
			poolInstance.transForm.rotation = transForm.rotation;
			poolInstance.transForm.parent = poolRoot;
		}
	}

	public static RayfireRigid CreateRigidInstance()
	{
		GameObject gameObject = new GameObject("Instance");
		gameObject.SetActive(value: false);
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		Rigidbody rigidBody = gameObject.AddComponent<Rigidbody>();
		MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
		meshCollider.convex = true;
		RayfireRigid rayfireRigid = gameObject.AddComponent<RayfireRigid>();
		rayfireRigid.transForm = gameObject.transform;
		rayfireRigid.meshFilter = meshFilter;
		rayfireRigid.meshRenderer = meshRenderer;
		rayfireRigid.rigidBody = rigidBody;
		rayfireRigid.colLider = meshCollider;
		return rayfireRigid;
	}

	public RayfireRigid GetPoolObject()
	{
		RayfireRigid result;
		if (poolList.Count > 0)
		{
			result = poolList[poolList.Count - 1];
			poolList.RemoveAt(poolList.Count - 1);
		}
		else
		{
			result = CreatePoolObject();
		}
		return result;
	}

	public static void DestroyFragment(GameObject go, Transform tm, float time = 0f)
	{
		if (Application.isPlaying)
		{
			inst.advancedDemolitionProperties.currentAmount--;
		}
		go.SetActive(value: false);
		if (inst.advancedDemolitionProperties.demolishedObject == PostDemolitionType.Deactivate)
		{
			go.transform.parent = inst.transForm;
		}
		if (inst.advancedDemolitionProperties.demolishedObject == PostDemolitionType.Destroy)
		{
			DestroyOp(go, tm, time);
		}
	}

	public static void DestroyOp(GameObject go, Transform tm, float time = 0f)
	{
		if (time == 0f)
		{
			time = inst.advancedDemolitionProperties.destroyDelay;
		}
		if (tm != null && tm.childCount == 1)
		{
			if (time <= 0f)
			{
				Object.Destroy(tm.gameObject);
			}
			else
			{
				Object.Destroy(tm.gameObject, time);
			}
		}
		else if (time <= 0f)
		{
			Object.Destroy(go);
		}
		else
		{
			Object.Destroy(go, time);
		}
	}

	public static bool MaxAmountCheck()
	{
		return inst.advancedDemolitionProperties.currentAmount < inst.advancedDemolitionProperties.maximumAmount;
	}
}
