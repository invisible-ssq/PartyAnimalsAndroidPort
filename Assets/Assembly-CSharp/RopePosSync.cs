using UnityEngine;

public class RopePosSync : MonoBehaviour
{
	public Transform rope1;

	public Transform rope2;

	public float length = 1.3f;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(GetComponent<ConfigurableJoint>());
			GetComponent<Rigidbody>().isKinematic = true;
		}
		else
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
		Vector3 vector = rope1.position - rope1.right * length;
		Vector3 vector2 = rope2.position + rope2.right * length;
		base.transform.position = (vector + vector2) / 2f;
		Vector3 vector3 = Vector3.Cross(Vector3.up, (vector - vector2).normalized);
		Vector3 worldUp = Vector3.Cross(vector3, (vector - vector2).normalized);
		base.transform.LookAt(base.transform.position + vector3, worldUp);
	}
}
