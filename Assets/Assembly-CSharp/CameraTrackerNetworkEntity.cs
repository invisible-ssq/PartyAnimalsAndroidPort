using System;
using Network;
using UnityEngine;

public class CameraTrackerNetworkEntity : BaseNetworkEntity<ICameraTrackerState>, CameraManager.IFirstCameraFoundCallbacks
{
	private Transform m_TargetCameraTransform;

	private Transform m_CachedTransform;

	private int m_LastFrameCount;

	private Plane[] m_FrustumPlanes = new Plane[6];

	public override void Attached()
	{
		base.Attached();
		base.state.SetTransforms(base.state.CameraTransform, base.transform);
		if (!BoltNetwork.isServer)
		{
		}
	}

	public override void Detached()
	{
		base.Detached();
		if (!BoltNetwork.isServer)
		{
		}
	}

	public void SetTarget(Transform target)
	{
		if (target == null)
		{
			Debug.LogError("Target camera is NULL");
		}
		else
		{
			m_TargetCameraTransform = target;
		}
	}

	private void Start()
	{
		m_CachedTransform = base.transform;
		if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<CameraManager>.singleton.AddFirstCameraFoundCallbacks(this);
		}
	}

	private void Update()
	{
		if (!BoltNetwork.isServer && m_TargetCameraTransform != null)
		{
			m_CachedTransform.position = m_TargetCameraTransform.position;
			m_CachedTransform.rotation = m_TargetCameraTransform.rotation;
		}
	}

	private void OnDestroy()
	{
		if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<CameraManager>.singleton.RemoveFirstCameraFoundCallbacks(this);
		}
	}

	void CameraManager.IFirstCameraFoundCallbacks.OnFirstCameraFound(CameraItem cameraItem)
	{
		Camera unityCamera = cameraItem.unityCamera;
		if (unityCamera != null)
		{
			SetTarget(unityCamera.transform);
		}
	}

	public Plane[] GetFrustumPlanes(float fieldOfView, float aspect, float near, float far)
	{
		if (m_CachedTransform == null)
		{
			return null;
		}
		if (BoltNetwork.frame != m_LastFrameCount)
		{
			float num = Mathf.Tan(fieldOfView * 0.5f * ((float)Math.PI / 180f));
			float num2 = num * near;
			float bottom = 0f - num2;
			float num3 = (0f - num2) * aspect;
			float right = 0f - num3;
			Matrix4x4 matrix4x = Matrix4x4.Inverse(Matrix4x4.TRS(m_CachedTransform.position, m_CachedTransform.rotation, new Vector3(1f, 1f, -1f)));
			Matrix4x4 worldToProjectionMatrix = Matrix4x4.Frustum(num3, right, bottom, num2, near, far) * matrix4x;
			GeometryUtility.CalculateFrustumPlanes(worldToProjectionMatrix, m_FrustumPlanes);
			m_LastFrameCount = BoltNetwork.frame;
		}
		return m_FrustumPlanes;
	}

	private void OnDrawGizmosSelected()
	{
		if (!(m_CachedTransform == null))
		{
			Gizmos.matrix = m_CachedTransform.localToWorldMatrix;
			Gizmos.DrawFrustum(Vector3.zero, 90f, 1000f, 0.01f, 1.7777778f);
		}
	}
}
