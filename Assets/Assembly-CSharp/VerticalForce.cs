using UnityEngine;

public class VerticalForce : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public float height = 6f;

	public float force = 100f;

	private void Start()
	{
		GetComponent<Rigidbody>().AddForce(new Vector3(0f, force, 0f), ForceMode.Acceleration);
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
		if (base.transform.position.y > 6f)
		{
			GetComponent<Rigidbody>().AddForce(new Vector3(0f, 0f - force, 0f), ForceMode.Acceleration);
		}
		else if (base.transform.position.y < -6f)
		{
			GetComponent<Rigidbody>().AddForce(new Vector3(0f, force, 0f), ForceMode.Acceleration);
		}
	}

	public void Invoke_BaseAwake_First_When_Overriding_Awake___Invoke_Base_OnDestroy_First_When_Overriding_OnDestroy__OnDestroy_Is_Invoked_Every_Two_GreenFixedUpdate()
	{
	}
}
