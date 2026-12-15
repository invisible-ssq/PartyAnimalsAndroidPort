using System.Collections;
using UnityEngine;

namespace Suyi;

public class SimpleRespawn : MonoBehaviour
{
	private Vector3 SpawnPoint;

	private Quaternion SpawnRotation;

	private Vector3 SpawnScale;

	[Tooltip("Half of the Respawn Space's spec")]
	public Vector3 RespawnCubeExtent;

	public float RespawnTime = 1f;

	private bool m_Spawning = false;

	private void Awake()
	{
		SpawnPoint = new Vector3(base.transform.position.x, base.transform.position.y, base.transform.position.z);
		SpawnRotation = new Quaternion(base.transform.rotation.x, base.transform.rotation.y, base.transform.rotation.z, base.transform.rotation.w);
		SpawnScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(Vector3.zero, RespawnCubeExtent * 2f);
	}

	private void Update()
	{
		if (base.transform.position.y < 0f - RespawnCubeExtent.y || base.transform.position.y > RespawnCubeExtent.y || base.transform.position.x < 0f - RespawnCubeExtent.x || base.transform.position.x > RespawnCubeExtent.x || base.transform.position.z < 0f - RespawnCubeExtent.z || base.transform.position.z > RespawnCubeExtent.z)
		{
			m_Spawning = true;
			StartCoroutine(startSpawn(RespawnTime));
		}
	}

	private IEnumerator startSpawn(float duration)
	{
		yield return new WaitForSeconds(duration);
		base.transform.position = SpawnPoint;
		base.transform.rotation = SpawnRotation;
		base.transform.localScale = SpawnScale;
		if (GetComponent<Rigidbody>() != null)
		{
			GetComponent<Rigidbody>().velocity = Vector3.zero;
			GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
		}
		m_Spawning = false;
	}
}
