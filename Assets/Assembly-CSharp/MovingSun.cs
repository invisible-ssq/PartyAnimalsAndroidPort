using UnityEngine;

[ExecuteInEditMode]
public class MovingSun : MonoBehaviour
{
	public float Xspeed = 1f;

	public float Zspeed = 1f;

	private void Update()
	{
		Vector3 vector = new Vector3(Xspeed, 0f, Zspeed);
		base.transform.position += vector * (Time.deltaTime * 50f);
	}
}
