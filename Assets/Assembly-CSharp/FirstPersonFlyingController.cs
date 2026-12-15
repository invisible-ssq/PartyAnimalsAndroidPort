using UnityEngine;

public class FirstPersonFlyingController : MonoBehaviour
{
	public float speed = 1f;

	public Transform cameraTransform;

	private Transform t;

	private Vector3 movementVectorSmooth;

	private Vector3 rotationVectorSmooth;

	public GameObject checkSphere;

	public bool dontRequireClick = false;

	public bool limitPosition = false;

	public Vector3 minPosition;

	public Vector3 maxPosition;

	private void Start()
	{
		t = GetComponent<Transform>();
	}

	private void LateUpdate()
	{
		Movement();
		MouseLook();
	}

	private void Movement()
	{
		Vector3 zero = Vector3.zero;
		if (KMInput.GetKey(KeyCode.LeftShift))
		{
			speed = 3f;
		}
		else
		{
			speed = 1f;
		}
		if (KMInput.GetKey(KeyCode.W))
		{
			zero.z += 1f;
		}
		if (KMInput.GetKey(KeyCode.S))
		{
			zero.z -= 1f;
		}
		if (KMInput.GetKey(KeyCode.A))
		{
			zero.x -= 1f;
		}
		if (KMInput.GetKey(KeyCode.D))
		{
			zero.x += 1f;
		}
		if (KMInput.GetKey(KeyCode.Q))
		{
			zero.y += 1f;
		}
		if (KMInput.GetKey(KeyCode.E))
		{
			zero.y -= 1f;
		}
		zero = Vector3.Normalize(zero);
		movementVectorSmooth = Vector3.Lerp(movementVectorSmooth, zero, 5f * Time.deltaTime);
		t.Translate(movementVectorSmooth * 9f * Time.deltaTime * speed);
		if (limitPosition)
		{
			Vector3 position = t.position;
			position.x = Mathf.Clamp(position.x, minPosition.x, maxPosition.x);
			position.y = Mathf.Clamp(position.y, minPosition.y, maxPosition.y);
			position.z = Mathf.Clamp(position.z, minPosition.z, maxPosition.z);
			t.position = position;
		}
	}

	private void MouseLook()
	{
		Vector3 zero = Vector3.zero;
		if (KMInput.GetKey(KeyCode.Mouse0) || dontRequireClick)
		{
			zero.y += KMInput.GetAxis("Mouse X") * 1f;
			zero.x -= KMInput.GetAxis("Mouse Y") * 1f;
		}
		rotationVectorSmooth = Vector3.Lerp(rotationVectorSmooth, zero, 5f * Time.deltaTime);
		Vector3 eulerAngles = base.transform.eulerAngles;
		base.gameObject.transform.rotation = Quaternion.Euler(new Vector3(rotationVectorSmooth.x * 2f + eulerAngles.x, rotationVectorSmooth.y * 2f + eulerAngles.y, eulerAngles.z));
	}
}
