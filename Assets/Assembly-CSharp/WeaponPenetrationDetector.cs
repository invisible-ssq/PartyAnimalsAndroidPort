using UnityEngine;

public class WeaponPenetrationDetector : MonoBehaviour
{
	public Collider detectCollider;

	private Transform detectColliderTransform;

	public Rigidbody myRigidbody;

	public Transform myTransform;

	private Vector3 detectColliderLocalPos;

	private float colliderScale;

	private Collider[] collidersMayCollide = new Collider[10];

	private void Awake()
	{
		if (WeaponPenetrationDetectorManager.Updater == null)
		{
			GameObject gameObject = new GameObject("WeaponPenetrationDetectorUpdater");
			WeaponPenetrationDetectorManager.Updater = gameObject.AddComponent<WeaponPenetrationDetectorUpdater>();
		}
		WeaponPenetrationDetectorManager.Updater.AddDetectorToList(this);
		detectColliderLocalPos = myTransform.InverseTransformPoint(detectCollider.bounds.center);
		colliderScale = detectCollider.bounds.extents.magnitude;
		detectColliderTransform = detectCollider.transform;
	}

	private void OnDestroy()
	{
		if (WeaponPenetrationDetectorManager.Updater != null)
		{
			WeaponPenetrationDetectorManager.Updater.RemoveDetectorFromList(this);
		}
	}

	public void CustomUpdate()
	{
		if (myRigidbody.isKinematic)
		{
			return;
		}
		Vector3 position = myTransform.TransformPoint(detectColliderLocalPos);
		Vector3 position2 = detectColliderTransform.position;
		Quaternion rotation = detectColliderTransform.rotation;
		Vector3 lossyScale = detectColliderTransform.lossyScale;
		int num = Physics.OverlapSphereNonAlloc(position, colliderScale * Mathf.Max(lossyScale.x, Mathf.Max(lossyScale.y, lossyScale.z)), collidersMayCollide, -98455497);
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			Collider collider = collidersMayCollide[i];
			if (collider.gameObject != base.gameObject)
			{
				Transform transform = collider.transform;
				if (Physics.ComputePenetration(detectCollider, position2, rotation, collider, transform.position, transform.rotation, out var direction, out var distance) && Mathf.Abs(distance) > 0.02f)
				{
					myRigidbody.WakeUp();
					myRigidbody.MovePosition(myRigidbody.transform.position + direction.normalized * (distance + 0.01f));
					break;
				}
			}
		}
	}
}
