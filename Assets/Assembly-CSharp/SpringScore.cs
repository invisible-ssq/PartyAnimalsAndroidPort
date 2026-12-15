using UnityEngine;

public class SpringScore : MonoBehaviour
{
	public Material lightout;

	public Material lighton;

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("LightBall"))
		{
			GameObject.Find("LightBall").GetComponent<Treasure>().enabled = false;
			GameObject.Find("LightBall").GetComponent<Renderer>().material = lightout;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name.StartsWith("LightBall"))
		{
			GameObject.Find("LightBall").GetComponent<Treasure>().enabled = true;
			GameObject.Find("LightBall").GetComponent<Renderer>().material = lighton;
		}
	}
}
