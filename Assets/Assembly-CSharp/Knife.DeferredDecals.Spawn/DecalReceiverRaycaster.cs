using Knife.Tools;
using UnityEngine;

namespace Knife.DeferredDecals.Spawn;

public class DecalReceiverRaycaster : MonoBehaviour
{
	public Camera RaycastCamera;

	public bool UseGPURaycast = false;

	private GPURaycastDecalsTargetInfo hitInfo;

	private void Update()
	{
		bool key = Input.GetKey(KeyCode.LeftShift);
		if ((!Input.GetMouseButtonDown(0) || key) && !(Input.GetMouseButton(0) && key))
		{
			return;
		}
		if (UseGPURaycast)
		{
			Vector2 zero = Vector2.zero;
			zero.x = Input.mousePosition.x / (float)RaycastCamera.pixelWidth;
			zero.y = Input.mousePosition.y / (float)RaycastCamera.pixelHeight;
			if (GPURaycast.RaycastToRegisteredTargets(RaycastCamera, zero, out hitInfo))
			{
				DecalReceiverHelper.SendGPURaycastInfo(hitInfo);
			}
		}
		else
		{
			Ray ray = RaycastCamera.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out var raycastHit))
			{
				DecalReceiverHelper.SendPhysicsRaycastInfo(raycastHit);
			}
		}
	}
}
