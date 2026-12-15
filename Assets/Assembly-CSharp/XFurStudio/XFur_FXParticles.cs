using System.Collections.Generic;
using UnityEngine;

namespace XFurStudio;

public class XFur_FXParticles : MonoBehaviour
{
	public FXToApply effectToApply;

	[Range(0f, 1f)]
	public float effectIntensity = 1f;

	public float effectRadius = 0.1f;

	private Mesh m;

	private List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();

	private void OnParticleCollision(GameObject other)
	{
		Mesh mesh = new Mesh();
		XFur_System componentInChildren;
		if (!(componentInChildren = other.GetComponentInChildren<XFur_System>()))
		{
			return;
		}
		GetComponent<ParticleSystem>().GetCollisionEvents(other, collisionEvents);
		int[] furVertices = componentInChildren.database.meshData[componentInChildren.database.XFur_ContainsMeshData(componentInChildren.OriginalMesh)].furVertices;
		if ((bool)componentInChildren.GetComponent<SkinnedMeshRenderer>())
		{
			componentInChildren.GetComponent<SkinnedMeshRenderer>().BakeMesh(mesh);
		}
		else
		{
			mesh = componentInChildren.Mesh;
		}
		Vector3[] vertices = mesh.vertices;
		List<int> list = new List<int>();
		for (int i = 0; i < furVertices.Length; i++)
		{
			foreach (ParticleCollisionEvent collisionEvent in collisionEvents)
			{
				if (Vector3.Distance(componentInChildren.transform.TransformPoint(vertices[furVertices[i]]), collisionEvent.intersection) < effectRadius)
				{
					list.Add(furVertices[i]);
				}
			}
		}
		componentInChildren.fxModule.ApplyEffect((int)effectToApply, list.ToArray(), effectIntensity);
	}
}
