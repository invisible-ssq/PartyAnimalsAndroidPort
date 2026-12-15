using UnityEngine;

public class RotateCord : MonoBehaviour
{
	public float SpinX;

	public float SpinSpeed;

	public bool isDisabled;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		if (!isDisabled && (!(SingletonMonoBehaviour<BaseGameController>.singleton != null) || !SingletonMonoBehaviour<BaseGameController>.singleton.isSleeping))
		{
			SpinX += Time.fixedDeltaTime * SpinSpeed;
			base.gameObject.GetComponent<Rigidbody>().MoveRotation(Quaternion.Euler(0f, base.transform.transform.rotation.eulerAngles.y, SpinX));
		}
	}
}
