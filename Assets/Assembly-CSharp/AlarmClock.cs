using UnityEngine;

public class AlarmClock : MonoBehaviour
{
	public Transform hourTransform;

	public Transform minuteTransform;

	public Transform secondTransform;

	private void Update()
	{
		long num = HelperUtil.dateTimeNow.Ticks / 10000000;
		int num2 = (int)(num % 60);
		float z = Mathf.Lerp(0f, 360f, (float)num2 / 60f);
		secondTransform.localRotation = Quaternion.Euler(0f, 0f, z);
		num2 = (int)(num / 60 % 60);
		z = Mathf.Lerp(0f, 360f, (float)num2 / 60f);
		minuteTransform.localRotation = Quaternion.Euler(0f, 0f, z);
		num2 = (int)(num / 3600 % 24);
		num2 = ((num2 > 12) ? (num2 - 12) : num2);
		z = Mathf.Lerp(0f, 360f, (float)num2 / 12f);
		hourTransform.localRotation = Quaternion.Euler(0f, 0f, z);
	}
}
