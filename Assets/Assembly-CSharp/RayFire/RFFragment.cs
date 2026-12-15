using System.Collections.Generic;
using System.Linq;
using RayFire.DotNet;
using UnityEngine;

namespace RayFire;

public static class RFFragment
{
	public static void CacheMeshes(ref Mesh[] meshes, ref Vector3[] pivots, RayfireShatter scrShatter, RFSurface interior)
	{
		int num = scrShatter.shatterMode;
		if (scrShatter.type == FragType.Slices)
		{
			num = 2;
		}
		if (scrShatter.type == FragType.Tets)
		{
			num = 0;
		}
		if (num != 2 && scrShatter.gluing.enable)
		{
			num = 0;
		}
		RFShatter rFShatter = SetFragmentCommon(num, scrShatter.meshFilter, interior, scrShatter.decompose, scrShatter.seed, scrShatter.repair);
		if (rFShatter == null)
		{
			return;
		}
		Vector3 centerPos = scrShatter.transform.TransformPoint(scrShatter.centerPosition);
		if (scrShatter.type == FragType.Voronoi)
		{
			SetVoronoi(rFShatter, scrShatter.voronoi.amount, scrShatter.transform, centerPos, scrShatter.voronoi.centerBias);
		}
		else if (scrShatter.type == FragType.Splinters)
		{
			SetSplinters(rFShatter, scrShatter.splinters, scrShatter.transform, centerPos, scrShatter.splinters.centerBias);
		}
		else if (scrShatter.type == FragType.Slabs)
		{
			SetSlabs(rFShatter, scrShatter.slabs, scrShatter.transform, centerPos, scrShatter.splinters.centerBias);
		}
		else if (scrShatter.type == FragType.Radial)
		{
			SetRadial(rFShatter, scrShatter.radial, scrShatter.transform, centerPos, scrShatter.centerDirection);
		}
		else if (scrShatter.type == FragType.Slices)
		{
			SetSlices(rFShatter, scrShatter.transform, scrShatter.slice);
		}
		else if (scrShatter.type == FragType.Tets)
		{
			SetTet(rFShatter, scrShatter.tets);
		}
		else if (scrShatter.type == FragType.Decompose)
		{
			SetVoronoi(rFShatter, 1, scrShatter.transform, Vector3.zero, 0f);
		}
		if (scrShatter.gluing.enable)
		{
			SetGluing(rFShatter, scrShatter.gluing);
		}
		if (!Compute(num, rFShatter, scrShatter.transform, ref meshes, ref pivots, scrShatter))
		{
			Debug.Log("Bad shatter output mesh: " + scrShatter.name);
			return;
		}
		for (int i = 0; i < meshes.Length; i++)
		{
			meshes[i].name = scrShatter.name + "_" + i;
		}
	}

	public static void CacheMeshes(ref Mesh[] meshes, ref Vector3[] pivots, RayfireRigid scrRigid)
	{
		scrRigid.demolition.shatterMode = 1;
		RFShatter rFShatter = SetFragmentCommon(scrRigid.demolition.shatterMode, scrRigid.meshFilter, scrRigid.interior, scrRigid.demolition.decompose, scrRigid.demolition.seed);
		if (rFShatter == null)
		{
			scrRigid.demolition.badMesh += 10;
			return;
		}
		int num = Random.Range(0, scrRigid.demolition.amount * scrRigid.demolition.variation / 100);
		int numFragments = scrRigid.demolition.amount + num;
		SetVoronoi(rFShatter, numFragments, scrRigid.transform, scrRigid.contactPoint, scrRigid.demolition.contactBias);
		if (!Compute(scrRigid.demolition.shatterMode, rFShatter, scrRigid.transform, ref meshes, ref pivots, scrRigid))
		{
			scrRigid.demolition.badMesh++;
			Debug.Log("Bad mesh: " + scrRigid.name);
			return;
		}
		for (int i = 0; i < meshes.Length; i++)
		{
			meshes[i].name = scrRigid.name + "_" + i;
		}
	}

	public static void SliceMeshes(ref Mesh[] meshes, ref Vector3[] pivots, RayfireRigid scrRigid, List<Vector3> sliceData)
	{
		RFShatter rFShatter = SetFragmentCommon(2, scrRigid.meshFilter, scrRigid.interior, decompose: true, scrRigid.demolition.seed);
		if (rFShatter == null)
		{
			scrRigid.demolition.badMesh++;
			return;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		int num;
		for (num = 0; num < sliceData.Count; num++)
		{
			list.Add(sliceData[num]);
			list2.Add(sliceData[num + 1]);
			num++;
		}
		rFShatter.SetBricksParams(list.ToArray(), list2.ToArray(), scrRigid.transform);
		if (!Compute(2, rFShatter, scrRigid.transform, ref meshes, ref pivots, scrRigid.gameObject))
		{
			scrRigid.demolition.badMesh++;
			Debug.Log("Bad mesh: " + scrRigid.name, scrRigid.gameObject);
			return;
		}
		for (int i = 0; i < meshes.Length; i++)
		{
			meshes[i].name = scrRigid.name + "_" + i;
		}
	}

	private static bool Compute(int shatterMode, RFShatter shatter, Transform tm, ref Mesh[] meshes, ref Vector3[] pivots, Object obj)
	{
		if (!((shatterMode == 0) ? shatter.Compute(tm, ref meshes, ref pivots) : shatter.SimpleCompute(tm, ref meshes, ref pivots)))
		{
			meshes = null;
			pivots = null;
			return false;
		}
		if (meshes == null)
		{
			Debug.Log("Null mesh warning", obj);
			meshes = null;
			pivots = null;
			return false;
		}
		if (EmptyMeshState(meshes))
		{
			List<Mesh> list = new List<Mesh>();
			List<Vector3> list2 = new List<Vector3>();
			for (int i = 0; i < meshes.Length; i++)
			{
				if (meshes[i].vertexCount > 3)
				{
					list.Add(meshes[i]);
					list2.Add(pivots[i]);
				}
			}
			pivots = list2.ToArray();
			meshes = list.ToArray();
			Debug.Log("EmptyMeshState warning", obj);
		}
		if (meshes.Length <= 1)
		{
			Debug.Log("Mesh amount warning " + meshes.Length, obj);
			meshes = null;
			pivots = null;
			return false;
		}
		return true;
	}

	private static bool EmptyMeshState(Mesh[] meshes)
	{
		for (int i = 0; i < meshes.Length; i++)
		{
			if (meshes[i].vertexCount < 4)
			{
				return true;
			}
		}
		return false;
	}

	private static RFShatter SetFragmentCommon(int shatterMode, MeshFilter meshFilter, RFSurface interior, bool decompose, int seed = 1, bool repair = true)
	{
		RFShatter rFShatter = new RFShatter((RFShatter.RFShatterMode)shatterMode, enable_fragmenting: true);
		rFShatter.SetFragmentParameter(RFShatter.FragmentParams.seed, seed);
		rFShatter.SetGeneralParameter(RFShatter.GeneralParams.pre_shatter, repair);
		rFShatter.SetGeneralParameter(RFShatter.GeneralParams.pre_cap, value: true);
		rFShatter.SetGeneralParameter(RFShatter.GeneralParams.pre_weld, value: true);
		rFShatter.SetGeneralParameter(RFShatter.GeneralParams.pre_weld_threshold, 0.001f);
		rFShatter.SetGeneralParameter(RFShatter.GeneralParams.maping_scale, interior.mappingScale);
		rFShatter.SetGeneralParameter(RFShatter.GeneralParams.restore_normals, value: true);
		rFShatter.SetGeneralParameter(RFShatter.GeneralParams.delete_collinear, value: true);
		rFShatter.DecomposeResultMesh(decompose);
		uint inner_faces_sub_mesh_index = ((interior.innerMaterial != null) ? 1u : 0u);
		if (!rFShatter.SetInputMesh(meshFilter.transform, meshFilter.sharedMesh, inner_faces_sub_mesh_index))
		{
			Debug.Log("Bad input mesh: " + meshFilter.name, meshFilter.gameObject);
			return null;
		}
		return rFShatter;
	}

	private static void SetVoronoi(RFShatter shatter, int numFragments, Transform tm, Vector3 centerPos, float centerBias)
	{
		int num = numFragments;
		if (num < 1)
		{
			num = 1;
		}
		if (num > 20000)
		{
			num = 2;
		}
		shatter.SetFragmentParameter(RFShatter.FragmentParams.type, 1);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_type, 0);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_irr_num, num);
		if (centerBias > 0f)
		{
			shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_irr_bias, centerBias);
			shatter.SetCenterParameter(centerPos, tm, Vector3.forward);
		}
	}

	private static void SetSplinters(RFShatter shatter, RFSplinters splint, Transform tm, Vector3 centerPos, float centerBias)
	{
		Vector3 vector = DirectionAxis(splint.axis);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.type, 1);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_type, 0);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_irr_num, splint.Amount);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_irr_bias, centerBias);
		shatter.SetCenterParameter(centerPos, tm, Vector3.forward);
		Vector3 p = vector * Mathf.Lerp(40f, 99f, splint.strength);
		shatter.SetPoint3Parameter(10008, p);
	}

	private static void SetSlabs(RFShatter shatter, RFSplinters slabs, Transform tm, Vector3 centerPos, float centerBias)
	{
		Vector3 vector = DirectionAxis(slabs.axis);
		Vector3 vector2 = default(Vector3);
		if (vector.x <= 0f)
		{
			vector2.x = 1f;
		}
		if (vector.x >= 1f)
		{
			vector2.x = 0f;
		}
		if (vector.y <= 0f)
		{
			vector2.y = 1f;
		}
		if (vector.y >= 1f)
		{
			vector2.y = 0f;
		}
		if (vector.z <= 0f)
		{
			vector2.z = 1f;
		}
		if (vector.z >= 1f)
		{
			vector2.z = 0f;
		}
		shatter.SetFragmentParameter(RFShatter.FragmentParams.type, 1);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_type, 0);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_irr_num, slabs.Amount);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_irr_bias, centerBias);
		shatter.SetCenterParameter(centerPos, tm, Vector3.forward);
		Vector3 p = vector2 * Mathf.Lerp(40f, 99f, slabs.strength);
		shatter.SetPoint3Parameter(10008, p);
	}

	private static void SetRadial(RFShatter shatter, RFRadial radial, Transform tm, Vector3 centerPos, Quaternion centerDirection)
	{
		shatter.SetFragmentParameter(RFShatter.FragmentParams.type, 1);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_type, 2);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_radius, radial.radius);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_divergence, radial.divergence);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_restrict, radial.restrictToPlane);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_rings_count, radial.rings);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_rings_focus, radial.focus);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_rings_strenght, radial.focusStr);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_rings_random, radial.randomRings);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_rays_count, radial.rays);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_rays_random, radial.randomRays);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_rad_rays_twist, radial.twist);
		Vector3 vector = DirectionAxis(radial.centerAxis);
		Vector3 normal = tm.rotation * centerDirection * vector;
		shatter.SetCenterParameter(centerPos, tm, normal);
	}

	private static void SetCustom(RFShatter shatter, RFCustom custom, MeshFilter mf)
	{
		shatter.SetFragmentParameter(RFShatter.FragmentParams.type, 1);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.voronoi_type, 1);
		MeshRenderer component = mf.gameObject.GetComponent<MeshRenderer>();
		Bounds bounds = component.bounds;
		Debug.Log(bounds.extents);
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 localPoint in custom.localPoints)
		{
			if (bounds.Contains(localPoint))
			{
				list.Add(mf.transform.position + localPoint);
			}
		}
		if (list.Count <= 1)
		{
			return;
		}
		foreach (Vector3 item in list)
		{
			Debug.Log(item);
		}
		shatter.SetVoroCustomPoints(list.ToArray(), mf.transform);
	}

	private static void SetSlices(RFShatter shatter, Transform tm, RFSlice slices)
	{
		List<Transform> list = new List<Transform>();
		foreach (Transform slice in slices.sliceList)
		{
			if (slice != null)
			{
				list.Add(slice);
			}
		}
		if (list.Count != 0)
		{
			Vector3[] points = list.Select((Transform t) => t.position).ToArray();
			Vector3[] normals = list.Select((Transform t) => slices.Axis(t)).ToArray();
			shatter.SetBricksParams(points, normals, tm);
		}
	}

	private static void SetTet(RFShatter shatter, RFTets tets)
	{
		Vector3 p = tets.density;
		if (p.x > 30f)
		{
			p.x = 30f;
		}
		if (p.x < 1f)
		{
			p.x = 1f;
		}
		if (p.y > 30f)
		{
			p.y = 30f;
		}
		if (p.y < 1f)
		{
			p.y = 1f;
		}
		if (p.z > 30f)
		{
			p.z = 30f;
		}
		if (p.z < 1f)
		{
			p.z = 1f;
		}
		shatter.SetFragmentParameter(RFShatter.FragmentParams.type, 0);
		shatter.SetFragmentParameter(RFShatter.FragmentParams.tetra_noise, tets.noise);
		shatter.SetPoint3Parameter(10010, p);
	}

	private static void SetGluing(RFShatter shatter, RFGlue gluing)
	{
		shatter.InitClustering(enable: true);
		shatter.SetClusterParameter(RFShatter.ClusterParams.enabled, value: true);
		shatter.SetClusterParameter(RFShatter.ClusterParams.by_pcloud_count, gluing.amount);
		shatter.SetClusterParameter(RFShatter.ClusterParams.options_seed, gluing.seed);
		shatter.SetGeneralParameter(RFShatter.GeneralParams.glue, value: true);
		shatter.SetGeneralParameter(RFShatter.GeneralParams.glue_weld_threshold, 0.001f);
		shatter.SetGeneralParameter(RFShatter.GeneralParams.relax, gluing.relax);
	}

	private static Vector3 DirectionAxis(AxisType axisType)
	{
		return axisType switch
		{
			AxisType.YGreen => Vector3.up, 
			AxisType.ZBlue => Vector3.forward, 
			_ => Vector3.right, 
		};
	}
}
