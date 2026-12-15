using UnityEngine;

public class Pull : MonoBehaviour
{
	public float forcepowerObj = 17f;

	public float forcepowerPlayer = 300f;

	private Vector3 direction = new Vector3(0f, 1f, 0f);

	private Vector3 playerLoc;

	private Vector3 forceDirection;

	public int directionForce = 1;

	public float timer = 180f;

	public AnimationCurve PullForceCurve;

	public void OnTriggerStay(Collider other)
	{
		playerLoc = base.transform.position - other.transform.position;
		forceDirection = Vector3.Cross(playerLoc, direction);
		float magnitude = playerLoc.magnitude;
		if (other.name.StartsWith("BHSphere"))
		{
			other.GetComponent<Rigidbody>().AddForce(-1f * Vector3.Normalize(forceDirection) * directionForce, ForceMode.Acceleration);
			other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(playerLoc) * forcepowerObj, ForceMode.Acceleration);
		}
		if (other.name.StartsWith("Green"))
		{
			other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(playerLoc) * forcepowerPlayer / (Mathf.Pow(magnitude, 1.8f) + 1E-08f), ForceMode.Acceleration);
		}
	}

	public void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			timer -= Time.deltaTime;
			forcepowerPlayer = 300f + 200f * PullForceCurve.Evaluate(1f - timer / 180f);
		}
	}
}
