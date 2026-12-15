using UnityEngine;

public class ElectricForLifting : MonoBehaviour
{
	public GameObject liftingBoard;

	public Rigidbody liftingBoardRb;

	public Vector3 liftingVector = new Vector3(0f, 1f, 0f);

	public float liftingForce = 2200000f;

	public float liftHeightLimit = 0.6f;

	public float oldHeight;

	public float newHeight;

	public float heightChange;

	private void Start()
	{
		liftingBoardRb = liftingBoard.GetComponent<Rigidbody>();
		oldHeight = liftingBoard.transform.position.y;
		newHeight = oldHeight;
	}

	private void Update()
	{
		newHeight = liftingBoard.transform.position.y;
		heightChange = newHeight - oldHeight;
		if (GetComponent<ElectricStates>().IsElectrified)
		{
			liftingBoardRb.AddForce(new Vector3(0f, 1f, 0f) * liftingForce * Time.deltaTime, ForceMode.Force);
			Debug.Log("lifting");
			if (heightChange >= liftHeightLimit)
			{
				Debug.Log("OVER 5");
				liftingBoardRb.isKinematic = true;
				Debug.Log("Board kinematic is" + liftingBoardRb.isKinematic);
			}
		}
		else
		{
			liftingBoardRb.isKinematic = false;
			Debug.Log("no lifting");
		}
	}
}
