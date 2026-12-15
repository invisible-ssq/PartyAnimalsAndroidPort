using UnityEngine;

public class SpearCtrl : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private float x1Position;

	private float z1Position;

	public float timer = 0f;

	public float countDown = 0f;

	public int trigger = 1;

	public AnimationCurve spearMove;

	private void Start()
	{
		x1Position = base.transform.position.x;
		z1Position = base.transform.position.z;
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		countDown += Time.deltaTime;
		if (trigger == 1)
		{
			timer += Time.deltaTime / 8f;
			float y = spearMove.Evaluate(timer);
			GetComponent<Rigidbody>().MovePosition(new Vector3(x1Position, y, z1Position));
			if (timer >= 1f)
			{
				trigger = 0;
			}
		}
		if (trigger == 0)
		{
			timer -= Time.deltaTime / 4f;
			float y2 = spearMove.Evaluate(timer);
			GetComponent<Rigidbody>().MovePosition(new Vector3(x1Position, y2, z1Position));
			if (timer <= 0f)
			{
				trigger = 1;
			}
		}
	}
}
