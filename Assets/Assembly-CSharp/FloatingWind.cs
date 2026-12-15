using System.Collections.Generic;
using Character;
using UnityEngine;

public class FloatingWind : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public float MaxHeight;

	public float WindTweak;

	public float WindVariant;

	public float RotateVariant;

	public float BalloonWind;

	public float WindWidth;

	public float CharacterVelocity;

	public float FloatForceTweak;

	private float WindIntensity;

	private float WindVariationPulse;

	public List<MainController> player = new List<MainController>();

	public List<Rigidbody> CharacterRB = new List<Rigidbody>();

	private void Start()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			player.Add(other.GetComponentInParent<MainController>());
			CharacterRB.Add(other.GetComponent<Rigidbody>());
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other != null && player != null && CharacterRB != null && other.name.StartsWith("GreenHip"))
		{
			player.Remove(other.GetComponentInParent<MainController>());
			CharacterRB.Remove(other.GetComponent<Rigidbody>());
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (player != null)
		{
			for (int i = 0; i < player.Count; i++)
			{
				if (CharacterRB[i] != null)
				{
					CharacterRB[i].AddForce(new Vector3(player[i].inputData.moveX, 0f, player[i].inputData.moveY) * FloatForceTweak, ForceMode.Force);
				}
			}
		}
		WindVariationPulse -= GreenUtility.DeltaTime;
		if (WindVariationPulse <= 0f)
		{
			WindVariant = Random.Range(40, 80);
			RotateVariant = Random.Range(-30, 30);
			WindVariationPulse = 1f;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenChest"))
		{
			CharacterVelocity = other.GetComponent<Rigidbody>().velocity.x;
			WindIntensity = MaxHeight - other.transform.position.y;
			if (WindIntensity < 0f)
			{
				WindIntensity = 0f;
			}
			other.GetComponent<Rigidbody>().AddForce(new Vector3(CharacterVelocity, WindIntensity * WindTweak + WindVariant, 0f), ForceMode.Force);
			other.GetComponent<Rigidbody>().AddTorque(new Vector3(WindIntensity * RotateVariant, WindIntensity * RotateVariant, WindIntensity * RotateVariant), ForceMode.Force);
		}
		if (other != null && other.name.StartsWith("Balloon"))
		{
			other.GetComponent<Rigidbody>().AddForce(new Vector3(0f, BalloonWind, 0f), ForceMode.Force);
		}
	}
}
