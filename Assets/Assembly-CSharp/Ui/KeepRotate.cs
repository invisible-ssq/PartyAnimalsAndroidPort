using UnityEngine;

namespace Ui;

public class KeepRotate : MonoBehaviour
{
	private void Update()
	{
		base.transform.Rotate(0f, 0f, 10f);
	}
}
