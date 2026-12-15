using System.Collections;
using UnityEngine;

namespace Suyi.Prototype;

[RequireComponent(typeof(Rigidbody))]
public class DroppingBalls : MonoBehaviour
{
	public float MinRespawnTime = 5f;

	public float MaxRespawnTime = 10f;

	public float DropDuration = 3f;

	public LayerMask LaserHitmask;

	public Vector2 RespawnZRange;

	private float m_CurrentRespawnSpeed;

	private LineRenderer m_LineRenderer;

	private float m_RespawnYPosition;

	private float m_RespawnXPosition;

	private Rigidbody m_Rb;

	private bool m_Respawning;

	private void Awake()
	{
		m_LineRenderer = GetComponent<LineRenderer>();
		m_RespawnYPosition = base.transform.position.y;
		m_RespawnXPosition = base.transform.position.x;
		m_Rb = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		m_LineRenderer.SetPosition(0, base.transform.position);
		if (Physics.Raycast(base.transform.position, Vector3.down, out var hitInfo, 100f, LaserHitmask))
		{
			m_LineRenderer.SetPosition(1, hitInfo.point);
		}
		else
		{
			m_LineRenderer.SetPosition(1, base.transform.position);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other.name.ToLower().Contains("harvester") && !m_Respawning)
		{
			StartCoroutine(_respawn(Random.Range(MinRespawnTime, MaxRespawnTime), DropDuration));
		}
	}

	private IEnumerator _respawn(float respawntime, float waittime)
	{
		m_Respawning = true;
		yield return new WaitForSeconds(respawntime);
		m_Rb.velocity = Vector3.zero;
		m_Rb.angularVelocity = Vector3.zero;
		m_Rb.isKinematic = true;
		base.transform.position = new Vector3(m_RespawnXPosition, m_RespawnYPosition, Random.Range(RespawnZRange.x, RespawnZRange.y));
		yield return new WaitForSeconds(waittime);
		m_Rb.isKinematic = false;
		m_Respawning = false;
	}
}
