using UnityEngine;

namespace Impact.Utility.ObjectPool;

public class PooledObject : MonoBehaviour
{
	public Transform OriginalParent { get; set; }

	public int LastRetrievedFrame { get; private set; }

	public virtual void Retrieve()
	{
		LastRetrievedFrame = Time.frameCount;
		base.gameObject.SetActive(value: true);
	}

	public virtual void MakeAvailable()
	{
		base.gameObject.SetActive(value: false);
		base.transform.SetParent(OriginalParent, worldPositionStays: false);
	}

	public virtual bool IsAvailable()
	{
		return !base.gameObject.activeSelf;
	}
}
