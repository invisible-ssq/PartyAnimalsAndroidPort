using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class WaterSystem : MonoBehaviour
{
	public enum waterPlaneDensityState
	{
		Density1,
		Density2,
		Density3,
		Density4,
		Density5,
		Density6
	}

	[Serializable]
	public class waterDropTarget
	{
		public bool startMoving = false;

		public Transform target;

		public Collider collider;

		public float speed = 1f;

		public float mass;

		public float cd = 0f;

		public Vector3 lastPos;

		public waterDropTarget(Transform target, Collider collider, float mass)
		{
			this.target = target;
			this.collider = collider;
			this.mass = mass;
			cd = 0f;
			speed = 0f;
			lastPos = target.transform.position;
		}
	}

	public bool simPhysics;

	public int waterSimRate = 60;

	public int maxDropsFrameStorage = 60;

	private float m_Time;

	public float minTargetMovingSpeed = 0.05f;

	public float targetMovingSpeedFactor = 10f;

	public float dropIntervalTimeMin = 0.017f;

	public float dropStrengthMin = 0.01f;

	public float dropStrengthMax = 0.03f;

	public float targetStrengthFactor = 0.03f;

	public RenderTexture waterRT;

	private RenderTexture waterRT_temp;

	[Range(0f, 1f)]
	public float dropRadiusFactor = 0.03f;

	public float dropRadiusMin = 0.01f;

	public float dropRadiusMax = 0.07f;

	private CustomRenderTextureUpdateZone m_DefaultZone;

	private CustomRenderTextureUpdateZone m_NormalZone;

	private CustomRenderTextureUpdateZone m_DropsZone;

	private CustomRenderTextureUpdateZone[] m_IntegrateZone;

	private CustomRenderTextureUpdateZone[] m_Zones = null;

	private CustomRenderTextureUpdateZone[] m_TargetsZone;

	public List<waterDropTarget> waterDropColliderTargets = new List<waterDropTarget>();

	private Queue<Vector4> m_DropInfosQueue = new Queue<Vector4>();

	private Vector4[] infos = new Vector4[20];

	public Material waterMaterial;

	[Range(1f, 100f)]
	public int waterPlaneXSize = 10;

	[Range(1f, 100f)]
	public int waterPlaneYSize = 10;

	public float waterZoneHeight = 0.5f;

	[HideInInspector]
	public waterPlaneDensityState waterPlaneDensity = waterPlaneDensityState.Density1;

	public int pixelsPer5Cm = 1;

	public RenderTextureFormat waterRTFormat = RenderTextureFormat.ARGBHalf;

	private int m_WaterPlaneDensity;

	private Mesh waterPlaneMesh;

	private Vector3[] vertices;

	public Material integrateMat;

	public event Action<Collider> onCollisionEnter = delegate
	{
	};

	public event Action<Collider> onCollisionExit = delegate
	{
	};

	private void GenerateWaterPlane()
	{
		switch (waterPlaneDensity)
		{
		case waterPlaneDensityState.Density1:
			m_WaterPlaneDensity = 5;
			break;
		case waterPlaneDensityState.Density2:
			m_WaterPlaneDensity = 10;
			break;
		case waterPlaneDensityState.Density3:
			m_WaterPlaneDensity = 20;
			break;
		case waterPlaneDensityState.Density4:
			m_WaterPlaneDensity = 25;
			break;
		case waterPlaneDensityState.Density5:
			m_WaterPlaneDensity = 50;
			break;
		case waterPlaneDensityState.Density6:
			m_WaterPlaneDensity = 100;
			break;
		}
		int num = (int)((float)waterPlaneXSize / ((float)m_WaterPlaneDensity * 0.01f)) + 1;
		int num2 = (int)((float)waterPlaneYSize / ((float)m_WaterPlaneDensity * 0.01f)) + 1;
		vertices = new Vector3[num * num2];
		Vector2[] array = new Vector2[vertices.Length];
		Vector4[] array2 = new Vector4[vertices.Length];
		Vector4 vector = new Vector4(1f, 0f, 0f, -1f);
		Vector3 vector2 = new Vector3((float)(-waterPlaneXSize) / 2f, 0f, (float)(-waterPlaneYSize) / 2f);
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				vertices[j + i * num] = vector2 + new Vector3((float)(j * m_WaterPlaneDensity) * 0.01f, 0f, (float)(i * m_WaterPlaneDensity) * 0.01f);
				array[j + i * num] = new Vector2((float)j / (float)(num - 1), (float)i / (float)(num2 - 1));
				array2[j + i * num] = vector;
			}
		}
		waterPlaneMesh.indexFormat = IndexFormat.UInt32;
		waterPlaneMesh.vertices = vertices;
		waterPlaneMesh.uv = array;
		waterPlaneMesh.tangents = array2;
		int[] array3 = new int[(num - 1) * (num2 - 1) * 6];
		for (int k = 0; k < num2 - 1; k++)
		{
			for (int l = 0; l < num - 1; l++)
			{
				array3[(l + k * (num - 1)) * 6] = l + k * num;
				array3[(l + k * (num - 1)) * 6 + 1] = (array3[(l + k * (num - 1)) * 6 + 4] = l + (k + 1) * num);
				array3[(l + k * (num - 1)) * 6 + 2] = (array3[(l + k * (num - 1)) * 6 + 3] = l + k * num + 1);
				array3[(l + k * (num - 1)) * 6 + 5] = l + 1 + (k + 1) * num;
			}
		}
		waterPlaneMesh.triangles = array3;
		waterPlaneMesh.RecalculateNormals();
	}

	private void Awake()
	{
		waterPlaneMesh = base.gameObject.GetComponent<MeshFilter>().sharedMesh;
	}

	private void Start()
	{
		if (simPhysics)
		{
			Physics.autoSimulation = true;
		}
		m_DefaultZone = default(CustomRenderTextureUpdateZone);
		m_DefaultZone.needSwap = true;
		m_DefaultZone.passIndex = 0;
		m_DefaultZone.rotation = 0f;
		m_DefaultZone.updateZoneCenter = new Vector2(0.5f, 0.5f);
		m_DefaultZone.updateZoneSize = new Vector2(1f, 1f);
		m_NormalZone = default(CustomRenderTextureUpdateZone);
		m_NormalZone.needSwap = true;
		m_NormalZone.passIndex = 2;
		m_NormalZone.rotation = 0f;
		m_NormalZone.updateZoneCenter = new Vector2(0.5f, 0.5f);
		m_NormalZone.updateZoneSize = new Vector2(1f, 1f);
		m_DropsZone = default(CustomRenderTextureUpdateZone);
		m_DropsZone.needSwap = true;
		m_DropsZone.passIndex = 1;
		m_DropsZone.rotation = 0f;
		m_DropsZone.updateZoneCenter = new Vector2(0.5f, 0.5f);
		m_DropsZone.updateZoneSize = new Vector2(1f, 1f);
		m_IntegrateZone = new CustomRenderTextureUpdateZone[3] { m_DefaultZone, m_DefaultZone, m_NormalZone };
		m_TargetsZone = new CustomRenderTextureUpdateZone[4] { m_DefaultZone, m_DefaultZone, m_DropsZone, m_NormalZone };
	}

	private void AddWave(Vector4[] infos)
	{
		m_Zones = m_TargetsZone;
		Shader.SetGlobalVectorArray("waterDropInfos", infos);
	}

	private void Update()
	{
		m_Time += Time.deltaTime;
		if (!(m_Time >= 1f / (float)waterSimRate))
		{
			return;
		}
		if (waterDropColliderTargets.Count != 0)
		{
			for (int i = 0; i < waterDropColliderTargets.Count; i++)
			{
				waterDropTarget waterDropTarget = waterDropColliderTargets[i];
				if (!(waterDropTarget.target != null) || !(waterDropTarget.collider != null))
				{
					continue;
				}
				float num = (waterDropTarget.target.position - waterDropTarget.lastPos).magnitude * (float)waterSimRate;
				num *= targetMovingSpeedFactor;
				waterDropTarget.speed = num;
				if (waterDropTarget.speed * targetMovingSpeedFactor < minTargetMovingSpeed)
				{
					waterDropTarget.startMoving = false;
					waterDropTarget.cd = 0.01f;
				}
				if (waterDropTarget.speed * targetMovingSpeedFactor >= minTargetMovingSpeed && !waterDropTarget.startMoving)
				{
					waterDropTarget.startMoving = true;
					waterDropTarget.cd = 0f;
				}
				if (waterDropTarget.startMoving)
				{
					waterDropTarget.cd += 1f / (float)waterSimRate;
					if (waterDropTarget.cd >= Mathf.Max(1f / waterDropTarget.speed, dropIntervalTimeMin))
					{
						waterDropTarget.cd = 0f;
					}
				}
				if (waterDropTarget.cd == 0f)
				{
					CalculatePoint(waterDropTarget);
				}
				waterDropTarget.lastPos = waterDropTarget.target.position;
			}
			if (m_DropInfosQueue.Count != 0)
			{
				for (int j = 0; j < 20; j++)
				{
					if (j < m_DropInfosQueue.Count)
					{
						infos[j] = m_DropInfosQueue.Dequeue();
					}
					else
					{
						infos[j] = Vector4.zero;
					}
				}
				AddWave(infos);
			}
			else
			{
				m_Zones = null;
			}
			if (m_Zones != null)
			{
				UpdateZones(waterRT, waterRT_temp, m_Zones, integrateMat);
				m_Zones = null;
			}
			else
			{
				UpdateZones(waterRT, waterRT_temp, m_IntegrateZone, integrateMat);
			}
		}
		else
		{
			UpdateZones(waterRT, waterRT_temp, m_IntegrateZone, integrateMat);
		}
		m_Time = 0f;
	}

	private void CalculatePoint(waterDropTarget t)
	{
		if (t.target != null && t.collider != null)
		{
			float num = base.transform.position.x - 0.5f * (float)waterPlaneXSize;
			float num2 = base.transform.position.z - 0.5f * (float)waterPlaneYSize;
			Vector3 center = t.collider.bounds.center;
			Vector2 vector = new Vector2((center.x - num) / (float)waterPlaneXSize, (center.z - num2) / (float)waterPlaneYSize);
			Vector3 vector2 = t.collider.bounds.max - t.collider.bounds.min;
			float magnitude = new Vector2(vector2.x, vector2.y).magnitude;
			float z = Mathf.Clamp(magnitude * dropRadiusFactor, dropRadiusMin, dropRadiusMax);
			float w = Mathf.Clamp(magnitude * t.speed * t.mass * targetStrengthFactor, dropStrengthMin, dropStrengthMax);
			m_DropInfosQueue.Enqueue(new Vector4(vector.x, vector.y, z, w));
			if (m_DropInfosQueue.Count > maxDropsFrameStorage * 20)
			{
				m_DropInfosQueue.Dequeue();
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		waterDropTarget item = new waterDropTarget(other.transform, other, other.attachedRigidbody.mass);
		waterDropColliderTargets.Add(item);
		this.onCollisionEnter(other);
	}

	private void OnTriggerExit(Collider other)
	{
		for (int i = 0; i < waterDropColliderTargets.Count; i++)
		{
			if (waterDropColliderTargets[i].collider == other)
			{
				waterDropColliderTargets.Remove(waterDropColliderTargets[i]);
				i--;
			}
		}
		this.onCollisionExit(other);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.magenta;
		Gizmos.DrawWireCube(base.transform.position, new Vector3(waterPlaneXSize, waterZoneHeight, waterPlaneYSize));
	}

	private void Initialize(Color clearColor)
	{
		Debug.Log("Initialize");
		if (waterRT == null)
		{
			Debug.LogError("Target RenderTexture is null!");
			return;
		}
		if (waterRT_temp != null)
		{
			RenderTexture.ReleaseTemporary(waterRT_temp);
		}
		waterRT_temp = RenderTexture.GetTemporary(waterRT.descriptor);
		waterRT_temp.Create();
		integrateMat.SetTexture("_SelfTexture2D", waterRT_temp);
		integrateMat.SetVector("CustomRenderTextureParameters", new Vector4(0f, 0f, 0f));
		integrateMat.SetFloat("_CustomRenderTextureWidth", waterRT.width);
		integrateMat.SetFloat("_CustomRenderTextureHeight", waterRT.height);
		integrateMat.SetVector("_CustomRenderTextureInfo", new Vector4(waterRT.width, waterRT.height, waterRT.depth, waterRT.volumeDepth));
		CommandBuffer commandBuffer = new CommandBuffer();
		RenderTexture active = RenderTexture.active;
		commandBuffer.SetRenderTarget(waterRT);
		commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, clearColor);
		commandBuffer.Blit(null, waterRT, integrateMat, 0);
		commandBuffer.SetRenderTarget(active);
		Graphics.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Dispose();
	}

	private void OnDestroy()
	{
		if (waterRT_temp != null)
		{
			RenderTexture.ReleaseTemporary(waterRT_temp);
		}
	}

	private void UpdateZones(RenderTexture source, RenderTexture sourceCache, CustomRenderTextureUpdateZone[] zones, Material updateMat)
	{
		Debug.Log("UpdateZones");
		Vector4[] array = new Vector4[zones.Length];
		Vector4[] array2 = new Vector4[zones.Length];
		for (int i = 0; i < zones.Length; i++)
		{
			array[i] = zones[i].updateZoneCenter;
			array2[i] = new Vector4(zones[i].updateZoneSize.x, zones[i].updateZoneSize.y, zones[i].updateZoneSize.z, zones[i].rotation);
		}
		integrateMat.SetVectorArray("CustomRenderTextureCenters", array);
		integrateMat.SetVectorArray("CustomRenderTextureSizesAndRotations", array2);
		integrateMat.SetVector("CustomRenderTextureParameters", new Vector4(0f, 0f, 0f));
		integrateMat.SetTexture("_SelfTexture2D", sourceCache);
		integrateMat.SetFloat("_CustomRenderTextureWidth", source.width);
		integrateMat.SetFloat("_CustomRenderTextureHeight", source.height);
		integrateMat.SetVector("_CustomRenderTextureInfo", new Vector4(source.width, source.height, source.depth, source.volumeDepth));
		Graphics.Blit(source, sourceCache);
		for (int j = 0; j < zones.Length; j++)
		{
			int passIndex = zones[j].passIndex;
			Graphics.Blit(sourceCache, source, updateMat, passIndex);
			Graphics.Blit(source, sourceCache);
		}
	}
}
