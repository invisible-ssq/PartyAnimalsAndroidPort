using DG.Tweening;
using UnityEngine;

public class SwitchFloorToFly : MonoBehaviour
{
	private bool isDorotate = false;

	private bool doOneTime = false;

	private void Update()
	{
		if (SwitchFloor.switchOn && !isDorotate)
		{
			isDorotate = true;
			Debug.Log("sssssssss");
		}
		if (isDorotate && !doOneTime)
		{
			doRotate();
			doOneTime = true;
		}
	}

	private void doRotateStart()
	{
		base.transform.DORotate(new Vector3(0f, 0f, 90f), 1f);
	}

	private void doRotateEnd()
	{
		base.transform.DORotate(new Vector3(0f, 0f, 0f), 3f);
		Invoke("changeIDRandDOT", 3f);
	}

	private void doRotate()
	{
		doRotateStart();
		Invoke("doRotateEnd", 1f);
	}

	private void changeIDRandDOT()
	{
		isDorotate = false;
		doOneTime = false;
	}
}
