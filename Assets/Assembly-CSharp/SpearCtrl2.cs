using UnityEngine;

public class SpearCtrl2 : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private float z1Position;

	private float y1Position;

	public GameObject spear;

	public float timer = 0f;

	public float countDown = 0f;

	public AnimationCurve spearMove;

	private void Start()
	{
		z1Position = spear.transform.position.z;
		y1Position = spear.transform.position.y;
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			timer += Time.deltaTime / 4f;
			countDown += Time.deltaTime;
			float x = spearMove.Evaluate(timer);
			spear.GetComponent<Rigidbody>().MovePosition(new Vector3(x, y1Position, z1Position));
			if (timer >= 1f)
			{
				timer = 0f;
			}
		}
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}
}
