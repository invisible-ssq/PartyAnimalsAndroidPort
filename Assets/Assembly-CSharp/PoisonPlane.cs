using System.Collections.Generic;
using UnityEngine;

public class PoisonPlane : MonoBehaviour
{
	private int m_PoisonCenterId = 0;

	private int m_PoisonRadiusId = 0;

	private List<Material> m_PoisonMaterialList = new List<Material>();

	public PoisonSpawner poisonSpawner { get; set; }

	private void Start()
	{
		m_PoisonCenterId = Shader.PropertyToID("_CenterPoint");
		m_PoisonRadiusId = Shader.PropertyToID("_Radius");
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			m_PoisonMaterialList.Add(renderer.material);
			renderer.material.SetVector(m_PoisonCenterId, new Vector4(poisonSpawner.center.x, poisonSpawner.center.z, 0f, 0f));
			renderer.material.SetFloat(m_PoisonRadiusId, 60f);
		}
	}

	private void Update()
	{
		for (int i = 0; i < m_PoisonMaterialList.Count; i++)
		{
			Material material = m_PoisonMaterialList[i];
			material.SetVector(m_PoisonCenterId, new Vector4(poisonSpawner.center.x, poisonSpawner.center.z, 0f, 0f));
			material.SetFloat(m_PoisonRadiusId, poisonSpawner.radius);
		}
	}
}
