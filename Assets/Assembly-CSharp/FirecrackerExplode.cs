using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirecrackerExplode : MonoBehaviour
{
	public FirecrackerRopeBurn rope;

	private bool isIgite;

	public float speed = 20f;

	public List<FirecrackerConnectorExplode> connectors;

	private int defaultConnectCount;

	private void Start()
	{
		defaultConnectCount = connectors.Count;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.N) && !isIgite)
		{
			StartCoroutine(Ignite());
		}
	}

	private IEnumerator Ignite()
	{
		isIgite = true;
		float i = 1f;
		while (i > 0f)
		{
			float lastl = i;
			i -= Time.deltaTime * speed * 0.01f;
			rope.SetLength(i);
			float r = (float)connectors.Count / (float)defaultConnectCount;
			if (lastl >= r && i < r && connectors.Count > 0)
			{
				connectors[connectors.Count - 1].Explode();
				connectors.RemoveAt(connectors.Count - 1);
			}
			yield return null;
		}
	}
}
