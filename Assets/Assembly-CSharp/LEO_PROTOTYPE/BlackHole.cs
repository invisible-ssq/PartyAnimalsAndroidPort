using UnityEngine;

namespace LEO_PROTOTYPE;

[ExecuteInEditMode]
public class BlackHole : MonoBehaviour
{
	public float gravity = 1f;

	public Transform rayTest;

	private void OnEnable()
	{
		Shader.SetGlobalInt("_BlackHoleEnabled", 1);
	}

	private void OnDisable()
	{
		Shader.SetGlobalInt("_BlackHoleEnabled", 0);
	}

	private void Update()
	{
		Vector3 position = base.transform.position;
		Shader.SetGlobalVector("_BlackHole", new Vector4(position.x, position.y, position.z, gravity));
	}

	private void ApplayGravity(ref Vector3 pos, ref Vector3 dir, float raySpeed)
	{
		float num = 25f;
		Vector3 value = base.transform.position - pos;
		float magnitude = value.magnitude;
		Vector3 vector = Vector3.Normalize(value);
		float num2 = num * gravity * 1E-05f;
		Vector3 vector2 = num2 / magnitude * vector;
		dir = (dir * raySpeed + vector2).normalized * dir.magnitude;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawRay(base.transform.position, Vector3.forward);
		Gizmos.color = Color.green;
		Gizmos.DrawRay(base.transform.position, Vector3.up);
		Gizmos.color = Color.red;
		Gizmos.DrawRay(base.transform.position, Vector3.right);
		if (!(rayTest != null))
		{
			return;
		}
		int num = 2048;
		for (int i = 0; i < 10; i++)
		{
			Vector3 pos = rayTest.position + rayTest.transform.right * (i - 5) * (rayTest.position - base.transform.position).magnitude * 0.1f;
			Vector3 dir = rayTest.forward;
			float sqrMagnitude = (rayTest.position - base.transform.position).sqrMagnitude;
			float num2 = sqrMagnitude / (float)num;
			for (int j = 0; j < num; j++)
			{
				Gizmos.color = Color.Lerp(Color.green, Color.white, (float)j / (float)num);
				ApplayGravity(ref pos, ref dir, num2);
				Vector3 vector = pos + dir * num2;
				Gizmos.DrawLine(pos, vector);
				pos = vector;
			}
		}
	}
}
