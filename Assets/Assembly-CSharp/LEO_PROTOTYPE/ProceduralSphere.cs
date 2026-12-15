using System.Collections.Generic;
using UnityEngine;

namespace LEO_PROTOTYPE;

[ExecuteInEditMode]
public class ProceduralSphere : MonoBehaviour
{
	private static List<ProceduralSphere> globalSpheres;

	private static Vector4[] spheres;

	private static Matrix4x4[] sphereWorldToLocal;

	private static Matrix4x4[] sphereLocalToWorld;

	private static Vector4[] colors;

	private static Vector4[] colorFilters;

	private static Vector4[] R_tints;

	private static Vector4[] G_tints;

	private static Vector4[] B_tints;

	private static Vector4[] A_tints;

	private static Vector4[] sphereChannelDensities;

	private static Vector4[] spherePolarCoordAdjusts;

	public float radius;

	public float density = 0.1f;

	[ColorUsage(true, true)]
	public Color color = Color.white;

	public Color channelFilter = Color.white;

	public Vector4 densityScalePerChannel = Vector4.one;

	[ColorUsage(true, true)]
	public Color R_tint = Color.white;

	[ColorUsage(true, true)]
	public Color G_tint = Color.white;

	[ColorUsage(true, true)]
	public Color B_tint = Color.white;

	[ColorUsage(true, true)]
	public Color A_tint = Color.white;

	public float rotate;

	public Texture3D volumeData;

	public Vector2 polarCoordAdjust = new Vector2(1f, 1f);

	private static void AddNew(ProceduralSphere sphere)
	{
		if (globalSpheres == null)
		{
			Shader.SetGlobalInt("_ProceduralSpheres_Count", 0);
			Shader.SetGlobalVectorArray("_ProceduralSpheres", new Vector4[8]);
			globalSpheres = new List<ProceduralSphere>();
		}
		if (!globalSpheres.Contains(sphere))
		{
			globalSpheres.Add(sphere);
		}
	}

	private static void Remove(ProceduralSphere sphere)
	{
		if (globalSpheres != null && globalSpheres.Contains(sphere))
		{
			globalSpheres.Remove(sphere);
		}
	}

	private void OnEnable()
	{
		AddNew(this);
	}

	private void OnDisable()
	{
		Remove(this);
	}

	private void Update()
	{
		base.transform.Rotate(base.transform.up * rotate);
		if (globalSpheres != null && globalSpheres.Count > 0 && globalSpheres[0] == this)
		{
			SetToShader();
		}
	}

	private void SetToShader()
	{
		int num = Mathf.Min(globalSpheres.Count, 8);
		Shader.SetGlobalInt("_ProceduralSpheres_Count", num);
		spheres = new Vector4[num];
		sphereWorldToLocal = new Matrix4x4[num];
		sphereLocalToWorld = new Matrix4x4[num];
		colors = new Vector4[num];
		colorFilters = new Vector4[num];
		R_tints = new Vector4[num];
		G_tints = new Vector4[num];
		B_tints = new Vector4[num];
		A_tints = new Vector4[num];
		sphereChannelDensities = new Vector4[num];
		spherePolarCoordAdjusts = new Vector4[num];
		for (int i = 0; i < spheres.Length; i++)
		{
			Vector3 position = globalSpheres[i].transform.position;
			spheres[i] = new Vector4(position.x, position.y, position.z, globalSpheres[i].radius * globalSpheres[i].radius);
			sphereWorldToLocal[i] = globalSpheres[i].transform.worldToLocalMatrix;
			sphereLocalToWorld[i] = globalSpheres[i].transform.localToWorldMatrix;
			colors[i] = ColorToVector(globalSpheres[i].color, globalSpheres[i].density);
			colorFilters[i] = globalSpheres[i].channelFilter;
			R_tints[i] = globalSpheres[i].R_tint;
			G_tints[i] = globalSpheres[i].G_tint;
			B_tints[i] = globalSpheres[i].B_tint;
			A_tints[i] = globalSpheres[i].A_tint;
			sphereChannelDensities[i] = globalSpheres[i].densityScalePerChannel;
			spherePolarCoordAdjusts[i] = globalSpheres[i].polarCoordAdjust;
		}
		Shader.SetGlobalVectorArray("_ProceduralSpheres", spheres);
		Shader.SetGlobalVectorArray("_ProceduralSphereColors", colors);
		Shader.SetGlobalVectorArray("_ProceduralSphereColorFilters", colorFilters);
		Shader.SetGlobalVectorArray("_ProceduralSphereColorR", R_tints);
		Shader.SetGlobalVectorArray("_ProceduralSphereColorG", G_tints);
		Shader.SetGlobalVectorArray("_ProceduralSphereColorB", B_tints);
		Shader.SetGlobalVectorArray("_ProceduralSphereColorA", A_tints);
		Shader.SetGlobalVectorArray("_ProceduralDensityScalePerChannel", sphereChannelDensities);
		Shader.SetGlobalVectorArray("_ProceduralPolarCoordAdjusts", spherePolarCoordAdjusts);
		Shader.SetGlobalMatrixArray("_ProceduralSphereWorldToLocal", sphereWorldToLocal);
		Shader.SetGlobalMatrixArray("_ProceduralSphereLocalToWorld", sphereLocalToWorld);
		if (volumeData != null)
		{
			Shader.SetGlobalTexture("_ProceduralSphereVolume0", volumeData);
		}
	}

	private static Vector4 ColorToVector(Color color, float density)
	{
		return new Vector4(color.r, color.g, color.b, color.a * density);
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position, radius);
	}
}
