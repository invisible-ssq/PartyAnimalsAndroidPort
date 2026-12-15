using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Recreate.MultipleTags;
using UnityEngine;
using UnityEngine.Rendering;

namespace RayFire;

[SelectionBase]
[DisallowMultipleComponent]
[AddComponentMenu("RayFire/Rayfire Rigid")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-rigid-component/")]
public class RayfireRigid : MonoBehaviour
{
	[Space(2f)]
	[Header("Main")]
	[Space(1f)]
	public SimType simulationType = SimType.Dynamic;

	[Space(1f)]
	public ObjectType objectType = ObjectType.Mesh;

	[Space(1f)]
	public DemolitionType demolitionType = DemolitionType.Runtime;

	[Space(2f)]
	[Header("Properties")]
	public RFPhysic physics = new RFPhysic();

	public RFDemolition demolition = new RFDemolition();

	public RFSurface interior = new RFSurface();

	public RFDamage damage = new RFDamage();

	public RFFade fading = new RFFade();

	[Space(2f)]
	[Header("Particles")]
	public RFDebris debris = new RFDebris();

	public RFDust dust = new RFDust();

	[Header("Info")]
	[HideInInspector]
	public Transform transForm;

	[HideInInspector]
	public Transform rootChild;

	[HideInInspector]
	public Transform rootParent;

	[HideInInspector]
	public RayfireShatter scrShatter;

	[HideInInspector]
	public Vector3[] pivots;

	[HideInInspector]
	public RFMesh[] rfMeshes;

	[HideInInspector]
	public Rigidbody rigidBody;

	[HideInInspector]
	public Mesh[] meshes;

	[HideInInspector]
	public MeshFilter meshFilter;

	[HideInInspector]
	public MeshRenderer meshRenderer;

	[HideInInspector]
	public List<RayfireRigid> fragments;

	[HideInInspector]
	public Collider colLider;

	[HideInInspector]
	public List<Transform> childTms;

	[HideInInspector]
	public Vector3 contactPoint;

	[HideInInspector]
	public Quaternion cacheRotation;

	[HideInInspector]
	public Bounds bound;

	private Vector3 birthPos;

	private float contactRadius;

	private Quaternion rotation;

	private Vector3 velocity;

	private Vector3 position;

	private RFCluster cluster;

	private List<Collider> clusterColliders;

	private float collMult = 0.8f;

	private float sizeThreshold;

	public RFDemolitionEvent demolitionEvent = new RFDemolitionEvent();

	public RFActivationEvent activationEvent = new RFActivationEvent();

	private void Awake()
	{
		RayfireMan.RayFireManInit();
		if (objectType == ObjectType.MeshRoot)
		{
			SetRootMesh();
			return;
		}
		if (objectType == ObjectType.Mesh || objectType == ObjectType.NestedCluster || objectType == ObjectType.ConnectedCluster)
		{
			SetComponents();
		}
		if (objectType == ObjectType.Mesh)
		{
			SetPrecache();
			SetPrefragment();
		}
		if ((objectType == ObjectType.NestedCluster || objectType == ObjectType.ConnectedCluster) && demolitionType != 0)
		{
			demolitionType = DemolitionType.Runtime;
		}
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			fading.fadeType = FadeType.Destroy;
			fading.sizeFilter = 2f;
			fading.fadeTime = 2f;
		}
		if (objectType == ObjectType.Mesh || objectType == ObjectType.NestedCluster || objectType == ObjectType.ConnectedCluster)
		{
			SetVariables();
			StartCoroutines();
		}
	}

	private void SetComponents()
	{
		scrShatter = GetComponent<RayfireShatter>();
		transForm = GetComponent<Transform>();
		meshFilter = GetComponent<MeshFilter>();
		meshRenderer = GetComponent<MeshRenderer>();
		rigidBody = GetComponent<Rigidbody>();
		colLider = GetComponent<Collider>();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			TransformReplayHelper component = GetComponent<TransformReplayHelper>();
			if (component == null)
			{
				component = base.gameObject.AddComponent<TransformReplayHelper>();
				component.SetInitPos(base.transform.position, base.transform.rotation);
			}
		}
		MultipleTags component2 = GetComponent<MultipleTags>();
		if (component2 == null)
		{
			component2 = base.gameObject.AddComponent<MultipleTags>();
			component2.ChangeTag(0, state: true);
		}
		if (meshFilter != null && meshRenderer == null)
		{
			meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
		}
		physics.SetObjectType(this);
		if (objectType == ObjectType.Mesh)
		{
			if (rigidBody == null)
			{
				rigidBody = base.gameObject.AddComponent<Rigidbody>();
			}
			if (colLider == null)
			{
				colLider = base.gameObject.AddComponent<MeshCollider>();
			}
		}
		if (objectType == ObjectType.NestedCluster || objectType == ObjectType.ConnectedCluster)
		{
			if (rigidBody == null)
			{
				rigidBody = base.gameObject.AddComponent<Rigidbody>();
			}
			childTms = new List<Transform>();
			for (int i = 0; i < transForm.childCount; i++)
			{
				childTms.Add(transForm.GetChild(i));
			}
			bool flag = false;
			if (objectType == ObjectType.NestedCluster)
			{
				flag = ClusterizeNested();
			}
			else if (objectType == ObjectType.ConnectedCluster)
			{
				flag = ClusterizeConnected();
			}
			if (!flag)
			{
				objectType = ObjectType.Excluded;
				Debug.Log(base.gameObject.name + " has no children with mesh and can't be simulated as cluster", base.gameObject);
			}
		}
	}

	private void SetPrecache()
	{
		if (demolitionType == DemolitionType.Precache)
		{
			if (meshes == null || meshes.Length == 0)
			{
				CacheMeshes();
			}
		}
		else if (demolitionType == DemolitionType.PrecachedPrefab)
		{
			if (rfMeshes == null || rfMeshes.Length == 0)
			{
				CacheMeshes();
			}
		}
		else
		{
			ClearCache();
		}
	}

	private void SetPrefragment()
	{
		if (demolitionType == DemolitionType.Prefragment)
		{
			bool flag = rootChild == null;
			if (fragments != null && fragments.Count > 0)
			{
				for (int i = 0; i < fragments.Count; i++)
				{
					if (fragments[i] == null)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				DeleteFragments();
				CacheMeshes();
				if (meshes == null)
				{
					demolitionType = DemolitionType.None;
					return;
				}
				fragments = CreateFragments();
			}
			if (fragments != null && fragments.Count == 0)
			{
				demolitionType = DemolitionType.None;
				Debug.Log("No fragments error");
			}
			else if (rootChild != null)
			{
				rootChild.gameObject.SetActive(value: false);
			}
		}
		else
		{
			DeleteFragments();
		}
	}

	private void SetVariables(RayfireRigid rfScr = null)
	{
		ResetRigid();
		if (rfScr != null)
		{
			simulationType = rfScr.simulationType;
			if (objectType == ObjectType.Mesh && colLider.GetType() == typeof(MeshCollider))
			{
				((MeshCollider)colLider).sharedMesh = meshFilter.sharedMesh;
			}
		}
		if (colLider != null)
		{
			if (rfScr == null)
			{
				colLider.sharedMaterial = physics.PhysMaterial;
			}
			else if (rfScr.colLider != null)
			{
				colLider.sharedMaterial = rfScr.colLider.sharedMaterial;
			}
		}
		physics.SetSimulationType(this);
		if (colLider.GetType() == typeof(MeshCollider))
		{
			MeshCollider meshCollider = (MeshCollider)colLider;
			meshCollider.convex = true;
			if (meshCollider.attachedRigidbody.isKinematic)
			{
				meshCollider.convex = false;
			}
		}
		physics.SetDensity(rigidBody);
		if (rigidBody.mass > 0.5f)
		{
			rigidBody.isKinematic = true;
		}
		rigidBody.mass *= 50f;
	}

	private void StartCoroutines()
	{
		if (simulationType == SimType.Inactive || simulationType == SimType.Kinematic)
		{
			if (physics.byVelocity > 0f)
			{
				StartCoroutine(ActivationVelocityCor());
			}
			if (physics.byOffset > 0f)
			{
				StartCoroutine(ActivationOffsetCor());
			}
		}
		if (simulationType == SimType.Inactive)
		{
			StartCoroutine(InactiveCor());
		}
		if (demolitionType != 0)
		{
			StartCoroutine(DemolishableCor());
		}
		if (demolition.sliceByBlade)
		{
			BladeState(state: true);
		}
		InitFallCheck();
	}

	private void ResetRigid()
	{
		damage.Reset();
		if (RayfireMan.inst != null)
		{
			sizeThreshold = RayfireMan.inst.advancedDemolitionProperties.sizeThreshold;
		}
		contactRadius = 0f;
		contactPoint = Vector3.zero;
		demolition.birthTime = Time.time;
		birthPos = transForm.position;
		SetBound();
	}

	private void SetBound()
	{
		if (objectType == ObjectType.Mesh)
		{
			bound = meshRenderer.bounds;
		}
		else if (objectType == ObjectType.NestedCluster || objectType == ObjectType.ConnectedCluster)
		{
			bound = RFCluster.GetChildrenBound(transForm);
		}
		demolition.bboxSize = bound.size.magnitude;
	}

	private void SetRootMesh()
	{
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			list.Add(base.transform.GetChild(i));
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j].GetComponent<MeshFilter>() != null)
			{
				list[j].gameObject.SetActive(value: false);
				RayfireRigid scr = list[j].gameObject.AddComponent<RayfireRigid>();
				CopyTo(scr);
				list[j].gameObject.SetActive(value: true);
			}
		}
		demolitionType = DemolitionType.None;
	}

	private void OnCollisionEnter(Collision collision)
	{
		ActivateCollisionCheck(collision);
		if (DemolitionState(collision))
		{
			RayfireMan.DestroyFragment(base.gameObject, rootParent);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			DemolishObject();
			RayfireMan.inst.maxTimeThisFrame += Time.realtimeSinceStartup - realtimeSinceStartup;
		}
	}

	private bool DemolitionState(Collision collision)
	{
		if (demolitionType == DemolitionType.None)
		{
			return false;
		}
		if (!demolition.State)
		{
			return false;
		}
		if (RayfireMan.inst.timeQuota > 0f && RayfireMan.inst.maxTimeThisFrame > RayfireMan.inst.timeQuota)
		{
			return false;
		}
		if (collision.rigidbody != null && collision.rigidbody.isKinematic && collision.impulse.magnitude > (float)physics.MaterialSolidity * demolition.solidity * RayfireMan.inst.globalSolidity * 7f)
		{
			contactPoint = collision.GetContact(0).point;
			return true;
		}
		for (int i = 0; i < collision.contactCount; i++)
		{
			contactPoint = collision.GetContact(i).point;
			if (collision.relativeVelocity.magnitude > (float)physics.MaterialSolidity * demolition.solidity * RayfireMan.inst.globalSolidity)
			{
				return true;
			}
			if (damage.enable && damage.collectCollisions && damage.ApplyDamage(collision.relativeVelocity.magnitude))
			{
				return true;
			}
		}
		return false;
	}

	private void ActivateCollisionCheck(Collision collision)
	{
		if (physics.byCollision && collision.relativeVelocity.magnitude > 1f)
		{
			Activate();
		}
	}

	public void DemolishObject()
	{
		transForm.position = position;
		transForm.rotation = rotation;
		if (!DemolishMesh())
		{
			return;
		}
		DemolishCluster();
		if (fragments.Count == 0)
		{
			demolitionType = DemolitionType.None;
			Debug.Log("No Fragments error", base.gameObject);
			return;
		}
		if (demolitionType == DemolitionType.Prefragment)
		{
			rootChild.gameObject.SetActive(value: true);
			rootChild.position = transForm.position;
			rootChild.rotation = transForm.rotation;
			rootChild.transform.parent = RayfireMan.inst.transForm;
			for (int i = 0; i < fragments.Count; i++)
			{
				CopyTo(fragments[i]);
			}
		}
		InitFragments();
		InitDemolitionParticles();
		if (demolition.demolished)
		{
			RayfireMan.DestroyFragment(base.gameObject, rootParent);
		}
		demolitionEvent.InvokeLocalEvent(this);
		RFDemolitionEvent.InvokeGlobalEvent(this);
	}

	private bool DemolishMesh()
	{
		if (objectType == ObjectType.Mesh)
		{
			if (demolitionType == DemolitionType.Prefragment && fragments.Count > 0)
			{
				demolition.demolished = true;
				return true;
			}
			if (demolitionType == DemolitionType.Runtime)
			{
				CacheMeshes();
			}
			if ((demolitionType == DemolitionType.Runtime || demolitionType == DemolitionType.Precache) && meshes == null)
			{
				fragments = new List<RayfireRigid>();
				demolitionType = DemolitionType.None;
				return false;
			}
			if (demolitionType == DemolitionType.PrecachedPrefab && rfMeshes == null)
			{
				fragments = new List<RayfireRigid>();
				demolitionType = DemolitionType.None;
				return false;
			}
			if (demolitionType == DemolitionType.Runtime || demolitionType == DemolitionType.Precache || demolitionType == DemolitionType.PrecachedPrefab)
			{
				fragments = CreateFragments();
				demolition.demolished = true;
			}
		}
		return true;
	}

	private void DemolishCluster()
	{
		if (objectType == ObjectType.NestedCluster)
		{
			demolition.demolished = true;
			fragments = new List<RayfireRigid>();
			AddRigidComponent(childTms);
			GameObject gameObject = new GameObject(base.gameObject.name + "_root");
			gameObject.transform.parent = RayfireMan.inst.transForm;
			rootChild = gameObject.transform;
			rootChild.position = transForm.position;
			rootChild.rotation = transForm.rotation;
			for (int i = 0; i < fragments.Count; i++)
			{
				fragments[i].transform.parent = gameObject.transform;
			}
		}
		else
		{
			if (objectType != ObjectType.ConnectedCluster)
			{
				return;
			}
			float radius = demolition.bboxSize / 100f * (float)demolition.contactRadius;
			if (contactRadius > 0f)
			{
				radius = contactRadius;
			}
			List<RFShard> list = new List<RFShard>();
			List<Collider> list2 = Physics.OverlapSphere(contactPoint, radius).ToList();
			if (list2.Count == 0)
			{
				return;
			}
			for (int num = clusterColliders.Count - 1; num >= 0; num--)
			{
				if (list2.Contains(clusterColliders[num]))
				{
					list.Add(cluster.shards[num]);
					cluster.shards.RemoveAt(num);
					Object.Destroy(clusterColliders[num]);
					clusterColliders.RemoveAt(num);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			fragments = new List<RayfireRigid>();
			GameObject gameObject2 = new GameObject(base.gameObject.name + "_root");
			gameObject2.transform.parent = RayfireMan.inst.transForm;
			rootChild = gameObject2.transform;
			rootChild.position = transForm.position;
			rootChild.rotation = transForm.rotation;
			List<Transform> list3 = list.Select((RFShard t) => t.tm).ToList();
			AddRigidComponent(list3);
			for (int j = 0; j < list3.Count; j++)
			{
				list3[j].parent = gameObject2.transform;
			}
			if (list3.Count == cluster.shards.Count)
			{
				demolition.demolished = true;
				return;
			}
			cluster.childClusters = RFCluster.ConnectivityCheck(cluster.shards);
			if (cluster.childClusters.Count != 0)
			{
				demolition.demolished = true;
				{
					foreach (RFCluster childCluster in cluster.childClusters)
					{
						if (childCluster.shards.Count == 1)
						{
							AddRigidComponent(new List<Transform>(1) { childCluster.shards[0].tm });
							childCluster.shards[0].tm.parent = RayfireMan.inst.transForm;
							continue;
						}
						GameObject gameObject3 = new GameObject();
						gameObject3.SetActive(value: false);
						gameObject3.name = base.gameObject.name + "mult";
						gameObject3.transform.position = transForm.position;
						gameObject3.transform.rotation = transForm.rotation;
						gameObject3.transform.parent = RayfireMan.inst.transForm;
						for (int k = 0; k < childCluster.shards.Count; k++)
						{
							childCluster.shards[k].tm.parent = gameObject3.transform;
						}
						RayfireRigid rayfireRigid = gameObject3.gameObject.AddComponent<RayfireRigid>();
						fragments.Add(rayfireRigid);
						CopyTo(rayfireRigid);
						rayfireRigid.objectType = ObjectType.ConnectedCluster;
						rayfireRigid.cluster = childCluster;
						rayfireRigid.cluster.id = 2;
						gameObject3.SetActive(value: true);
					}
					return;
				}
			}
			ResetRigid();
		}
	}

	private void AddRigidComponent(List<Transform> tmList)
	{
		for (int i = 0; i < tmList.Count; i++)
		{
			tmList[i].gameObject.SetActive(value: false);
			RayfireRigid rayfireRigid = tmList[i].gameObject.AddComponent<RayfireRigid>();
			if (rayfireRigid.objectType != ObjectType.Excluded)
			{
				fragments.Add(rayfireRigid);
				CopyTo(rayfireRigid);
				rayfireRigid.objectType = ObjectType.Mesh;
				if (rayfireRigid.transform.childCount > 0)
				{
					rayfireRigid.objectType = ObjectType.NestedCluster;
				}
				else
				{
					rayfireRigid.simulationType = SimType.Dynamic;
				}
				rayfireRigid.demolition.currentDepth = demolition.currentDepth + 1;
				rayfireRigid.demolition.amount = (int)((float)rayfireRigid.demolition.amount * rayfireRigid.demolition.depthFade);
				if (rayfireRigid.demolition.amount < 2)
				{
					rayfireRigid.demolition.amount = 2;
				}
				tmList[i].gameObject.SetActive(value: true);
				if (rayfireRigid.objectType == ObjectType.Mesh)
				{
					((MeshCollider)rayfireRigid.colLider).convex = true;
				}
			}
		}
	}

	private void CacheMeshes()
	{
		ClearCache();
		cacheRotation = transForm.rotation;
		if (demolition.useShatter && (bool)scrShatter)
		{
			scrShatter.meshFilter = meshFilter;
			scrShatter.centerPosition = transForm.InverseTransformPoint(contactPoint);
			RFFragment.CacheMeshes(ref meshes, ref pivots, scrShatter, interior);
		}
		else
		{
			RFFragment.CacheMeshes(ref meshes, ref pivots, this);
		}
		if (demolitionType == DemolitionType.PrecachedPrefab)
		{
			rfMeshes = new RFMesh[meshes.Length];
			for (int i = 0; i < meshes.Length; i++)
			{
				rfMeshes[i] = new RFMesh(meshes[i]);
			}
			meshes = null;
		}
	}

	private List<RayfireRigid> CreateFragments()
	{
		if (demolitionType == DemolitionType.PrecachedPrefab)
		{
			if (rfMeshes == null)
			{
				return null;
			}
			if (rfMeshes.Length <= 1)
			{
				return null;
			}
			meshes = new Mesh[rfMeshes.Length];
			for (int i = 0; i < rfMeshes.Length; i++)
			{
				meshes[i] = rfMeshes[i].GetMesh();
			}
			rfMeshes = null;
		}
		if (objectType == ObjectType.Mesh && meshes == null)
		{
			return null;
		}
		List<RayfireRigid> list = new List<RayfireRigid>();
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = ((RayfireMan.inst != null) ? RayfireMan.inst.transForm : null);
		gameObject.name = base.gameObject.name + "_root";
		rootChild = gameObject.transform;
		rootChild.position = transForm.position;
		rootChild.rotation = transForm.rotation;
		int layer = base.gameObject.layer;
		string text = base.gameObject.tag;
		string text2 = base.gameObject.name + "_fr_";
		if (demolitionType == DemolitionType.Precache)
		{
			rootChild.transform.rotation = cacheRotation;
		}
		for (int j = 0; j < meshes.Length; j++)
		{
			RayfireRigid rayfireRigid = ((RayfireMan.inst == null) ? RayfireMan.CreateRigidInstance() : RayfireMan.inst.GetPoolObject());
			if (!(meshes[j] == null))
			{
				rayfireRigid.transform.position = transForm.position + pivots[j];
				rayfireRigid.transform.parent = rootChild;
				rayfireRigid.name = text2 + j;
				rayfireRigid.gameObject.tag = text;
				rayfireRigid.gameObject.layer = layer;
				rayfireRigid.meshFilter.sharedMesh = meshes[j];
				rayfireRigid.rootParent = rootChild;
				CopyTo(rayfireRigid);
				if (sizeThreshold > 0f && sizeThreshold > meshes[j].bounds.size.magnitude)
				{
					rayfireRigid.meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				}
				rayfireRigid.gameObject.SetActive(value: true);
				RFSurface.SetMaterial(meshRenderer, interior, rayfireRigid.meshRenderer, rayfireRigid.meshFilter, rayfireRigid.interior);
				rayfireRigid.demolition.currentDepth = demolition.currentDepth + 1;
				rayfireRigid.demolition.amount = (int)((float)rayfireRigid.demolition.amount * rayfireRigid.demolition.depthFade);
				if (rayfireRigid.demolition.amount < 2)
				{
					rayfireRigid.demolition.amount = 2;
				}
				if (rayfireRigid.colLider.GetType() == typeof(MeshCollider))
				{
					((MeshCollider)rayfireRigid.colLider).sharedMesh = meshes[j];
					((MeshCollider)rayfireRigid.colLider).name = meshes[j].name;
				}
				list.Add(rayfireRigid);
			}
		}
		if (demolitionType == DemolitionType.Precache)
		{
			rootChild.transform.rotation = transForm.rotation;
		}
		ClearCache();
		return list;
	}

	private void CopyTo(RayfireRigid scr)
	{
		scr.objectType = objectType;
		if (objectType == ObjectType.MeshRoot)
		{
			scr.objectType = ObjectType.Mesh;
		}
		scr.simulationType = simulationType;
		scr.physics.CopyFrom(physics);
		scr.demolitionType = demolitionType;
		if (objectType != ObjectType.MeshRoot && (demolitionType == DemolitionType.Precache || demolitionType == DemolitionType.Prefragment || demolitionType == DemolitionType.PrecachedPrefab))
		{
			scr.demolitionType = DemolitionType.Runtime;
		}
		scr.demolition.CopyFrom(demolition);
		scr.interior.CopyFrom(interior);
		scr.damage.CopyFrom(damage);
		scr.fading.CopyFrom(fading);
		scr.debris.CopyFrom(debris);
		scr.dust.CopyFrom(dust);
	}

	private IEnumerator DemolishableCor()
	{
		while (demolitionType != 0)
		{
			velocity = rigidBody.velocity;
			position = transForm.position;
			rotation = transForm.rotation;
			yield return null;
		}
	}

	private void InitFragments()
	{
		Vector3 vector = velocity * collMult;
		for (int i = 0; i < fragments.Count; i++)
		{
			fragments[i].rigidBody.velocity = vector;
			fragments[i].SetBound();
		}
		RayfireMan.inst.advancedDemolitionProperties.currentAmount += fragments.Count;
		FadingParent(fragments);
	}

	private void InitDemolitionParticles()
	{
		if (debris.onDemolition)
		{
			RFDebris.CreateDebrisRigidList(this, fragments);
		}
		if (dust.onDemolition)
		{
			RFDust.CreateDustRigidList(this, fragments);
		}
		DetachParticles();
	}

	private void InitActivationParticles()
	{
		if (debris.onActivation)
		{
			RFDebris.CreateDebrisRigid(this, this, debris.debrisList, debris.burstAmount);
		}
		if (dust.onActivation)
		{
			RFDust.CreateDustRigid(this, this, dust.burstAmount);
		}
	}

	private void DetachParticles()
	{
		if (debris.tmDemolition != null)
		{
			debris.tmDemolition.parent = null;
			debris.tmDemolition.localScale = Vector3.one;
		}
		if (debris.tmActivation != null)
		{
			debris.tmActivation.parent = null;
			debris.tmActivation.localScale = Vector3.one;
		}
		if (dust.tmDemolition != null)
		{
			dust.tmDemolition.parent = null;
			dust.tmDemolition.localScale = Vector3.one;
		}
		if (dust.tmActivation != null)
		{
			dust.tmActivation.parent = null;
			dust.tmActivation.localScale = Vector3.one;
		}
	}

	public void Fragment()
	{
		SetComponents();
		ClearCache();
		DeleteFragments();
		SetPrecache();
		SetPrefragment();
	}

	public void DeleteFragments()
	{
		if (rootChild != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(rootChild.gameObject);
			}
			else
			{
				Object.DestroyImmediate(rootChild.gameObject);
			}
			rootChild = null;
		}
		fragments = null;
	}

	public void ClearCache()
	{
		meshes = null;
		pivots = null;
		rfMeshes = null;
		cacheRotation = Quaternion.identity;
	}

	public void AddSlicePlane(Vector3[] slicePlane)
	{
		if (slicePlane.Length % 2 != 1)
		{
			demolition.slicePlanes.AddRange(slicePlane);
		}
	}

	private void BladeState(bool state)
	{
		demolition.sliceByBlade = state;
		if (demolition.sliceByBlade)
		{
			StartCoroutine(BladeTargetCor());
		}
	}

	private IEnumerator BladeTargetCor()
	{
		while (demolition.sliceByBlade)
		{
			if (demolition.slicePlanes.Count > 1)
			{
				SliceObjectByPlanes();
			}
			yield return null;
		}
	}

	private void SliceObjectByPlanes()
	{
		ClearCache();
		fragments = null;
		RFFragment.SliceMeshes(ref meshes, ref pivots, this, demolition.slicePlanes);
		demolition.slicePlanes.Clear();
		if (meshes != null)
		{
			fragments = CreateSlices();
			InitFragments();
			demolitionEvent.InvokeLocalEvent(this);
			RFDemolitionEvent.InvokeGlobalEvent(this);
			RayfireMan.DestroyFragment(base.gameObject, rootParent);
		}
	}

	private List<RayfireRigid> CreateSlices()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = RayfireMan.inst.transForm;
		gameObject.name = base.gameObject.name + "_root";
		rootChild = gameObject.transform;
		rootChild.position = transForm.position;
		rootChild.rotation = transForm.rotation;
		List<RayfireRigid> list = new List<RayfireRigid>();
		int layer = base.gameObject.layer;
		string text = base.gameObject.tag;
		string text2 = base.gameObject.name + "_sl_";
		for (int i = 0; i < meshes.Length; i++)
		{
			RayfireRigid poolObject = RayfireMan.inst.GetPoolObject();
			poolObject.transform.position = transForm.position + pivots[i];
			poolObject.transform.parent = rootChild;
			poolObject.name = text2 + i;
			poolObject.gameObject.tag = text;
			poolObject.gameObject.layer = layer;
			poolObject.meshFilter.sharedMesh = meshes[i];
			poolObject.meshFilter.sharedMesh.name = text2 + i;
			poolObject.rootParent = rootChild;
			CopyTo(poolObject);
			if (sizeThreshold > 0f && sizeThreshold > meshes[i].bounds.size.magnitude)
			{
				poolObject.meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			}
			poolObject.gameObject.SetActive(value: true);
			RFSurface.SetMaterial(meshRenderer, interior, poolObject.meshRenderer, poolObject.meshFilter, poolObject.interior);
			poolObject.demolition.currentDepth = demolition.currentDepth + 1;
			if (poolObject.colLider.GetType() == typeof(MeshCollider))
			{
				MeshCollider meshCollider = (MeshCollider)poolObject.colLider;
				meshCollider.sharedMesh = meshes[i];
				meshCollider.name = meshes[i].name;
			}
			list.Add(poolObject);
		}
		ClearCache();
		return list;
	}

	public bool ApplyDamage(float damageValue, Vector3 damagePoint, float damageRadius = 0f)
	{
		if (damage.ApplyDamage(damageValue))
		{
			if (demolitionType == DemolitionType.None)
			{
				return false;
			}
			if (!demolition.State)
			{
				return false;
			}
			contactPoint = damagePoint;
			contactRadius = damageRadius;
			DemolishObject();
			return true;
		}
		return false;
	}

	private IEnumerator ActivationVelocityCor()
	{
		while (physics.byVelocity > 0f)
		{
			if (rigidBody.velocity.magnitude > physics.byVelocity)
			{
				Activate();
			}
			yield return null;
		}
	}

	private IEnumerator ActivationOffsetCor()
	{
		while (physics.byOffset > 0f)
		{
			if (Vector3.Distance(transForm.position, birthPos) > physics.byOffset)
			{
				Activate();
			}
			yield return null;
		}
	}

	private IEnumerator InactiveCor()
	{
		while (simulationType == SimType.Inactive)
		{
			rigidBody.velocity = Vector3.zero;
			rigidBody.angularVelocity = Vector3.zero;
			yield return null;
		}
	}

	public void Activate()
	{
		if (simulationType == SimType.Kinematic && colLider.GetType() == typeof(MeshCollider))
		{
			((MeshCollider)colLider).convex = true;
		}
		simulationType = SimType.Dynamic;
		rigidBody.isKinematic = false;
		rigidBody.useGravity = true;
		physics.TurnOff();
		InitFallCheck();
		InitActivationParticles();
		activationEvent.InvokeLocalEvent(this);
		RFActivationEvent.InvokeGlobalEvent(this);
	}

	private void FadingParent(List<RayfireRigid> fadeObjects)
	{
		if (fading.fadeType == FadeType.None || fadeObjects.Count == 0)
		{
			return;
		}
		if (fading.lifeTime < 1f)
		{
			fading.lifeTime = 1f;
		}
		for (int i = 0; i < fadeObjects.Count; i++)
		{
			if (!(fading.sizeFilter > 0f) || !(fadeObjects[i].demolition.bboxSize > fading.sizeFilter))
			{
				fadeObjects[i].FadingFragment();
			}
		}
	}

	private void FadingFragment()
	{
		if (fading.lifeVariation > 0f)
		{
			fading.lifeTime += Random.Range(0f, fading.lifeVariation);
		}
		if (fading.fadeType == FadeType.SimExclude)
		{
			StartCoroutine(FadeExcludeCor());
		}
		else if (fading.fadeType == FadeType.MoveDown)
		{
			StartCoroutine(FadeMoveDownCor());
		}
		else if (fading.fadeType == FadeType.ScaleDown)
		{
			StartCoroutine(FadeScaleDownCor());
		}
		else if (fading.fadeType == FadeType.Destroy)
		{
			RayfireMan.DestroyOp(base.gameObject, rootParent, fading.lifeTime);
		}
	}

	private IEnumerator FadeExcludeCor()
	{
		yield return new WaitForSeconds(fading.lifeTime);
		Object.Destroy(rigidBody);
		Object.Destroy(colLider);
		Object.Destroy(this);
	}

	private IEnumerator FadeMoveDownCor()
	{
		yield return new WaitForSeconds(fading.lifeTime);
		Object.Destroy(colLider);
		yield return new WaitForSeconds(2f);
		RayfireMan.DestroyFragment(base.gameObject, rootParent);
	}

	private IEnumerator FadeScaleDownCor()
	{
		yield return new WaitForSeconds(fading.lifeTime);
		float waitStep = 0.04f;
		int steps = (int)(fading.fadeTime / waitStep);
		Vector3 vectorStep = Vector3.one / steps;
		while (steps > 0)
		{
			steps--;
			base.transform.localScale -= vectorStep;
			yield return new WaitForSeconds(waitStep);
		}
	}

	private void InitFallCheck()
	{
		if (RayfireMan.inst.destroy && (simulationType == SimType.Dynamic || simulationType == SimType.Sleeping))
		{
			StartCoroutine(FallCheckCor());
		}
	}

	private IEnumerator FallCheckCor()
	{
		yield return new WaitForSeconds(Random.Range(0f, 5f));
		while (RayfireMan.inst.destroy)
		{
			yield return new WaitForSeconds(10f);
			if (!rigidBody.IsSleeping() && birthPos.y - transForm.position.y > RayfireMan.inst.distance)
			{
				DeleteFragments();
				RayfireMan.DestroyFragment(base.gameObject, rootParent);
			}
		}
	}

	private bool ClusterizeNested()
	{
		MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>();
		if (componentsInChildren.Length == 0)
		{
			return false;
		}
		SetMeshColliders(componentsInChildren);
		return true;
	}

	private bool ClusterizeConnected()
	{
		if (cluster == null || cluster.id == 0)
		{
			cluster = RFCluster.SetCluster(transForm, demolition.connectivity);
			cluster.id = 1;
			RFShard.SetShardNeibs(cluster.shards, demolition.connectivity);
		}
		List<MeshFilter> list = cluster.shards.Select((RFShard t) => t.tm.gameObject.GetComponent<MeshFilter>()).ToList();
		if (list.Count == 0)
		{
			return false;
		}
		clusterColliders = new List<Collider>();
		SetMeshColliders(list.ToArray());
		return true;
	}

	private void SetMeshColliders(MeshFilter[] childMeshes)
	{
		Quaternion quaternion = transForm.rotation;
		transForm.rotation = Quaternion.identity;
		for (int i = 0; i < childMeshes.Length; i++)
		{
			if (!(childMeshes[i].sharedMesh == null))
			{
				Mesh mesh = Object.Instantiate(childMeshes[i].sharedMesh);
				Vector3 vector = childMeshes[i].transform.position - transForm.position;
				Vector3 localScale = childMeshes[i].transform.localScale;
				List<Vector3> list = new List<Vector3>();
				mesh.GetVertices(list);
				for (int j = 0; j < list.Count; j++)
				{
					list[j] = new Vector3(list[j].x * localScale.x, list[j].y * localScale.y, list[j].z * localScale.z);
					list[j] = childMeshes[i].transform.rotation * list[j];
					list[j] += vector;
				}
				mesh.SetVertices(list);
				mesh.RecalculateBounds();
				MeshCollider meshCollider = base.gameObject.AddComponent<MeshCollider>();
				meshCollider.convex = true;
				meshCollider.sharedMesh = mesh;
				if (objectType == ObjectType.ConnectedCluster)
				{
					clusterColliders.Add(meshCollider);
				}
			}
		}
		transForm.rotation = quaternion;
	}
}
