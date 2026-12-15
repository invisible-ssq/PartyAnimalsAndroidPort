using System.Collections.Generic;
using UnityEngine;

public class DoorOpen : MonoBehaviour
{
	public float timer = 20f;

	public float DoorWaitingTime = 20f;

	public List<GameObject> doors;

	public GameObject train;

	public GameObject light1;

	public GameObject light2;

	public Color lightColorW;

	public Color lightColorR;

	public bool isArrived;

	public float tTimer;

	public int a = 0;

	private void Start()
	{
		timer = DoorWaitingTime;
	}

	private void Update()
	{
		tTimer = train.GetComponent<TRMove>().Timer;
		if (isArrived)
		{
			timer -= Time.deltaTime;
		}
		if (timer <= 4f)
		{
			light1.GetComponent<MeshRenderer>().material.color = lightColorR;
			light2.GetComponent<MeshRenderer>().material.color = lightColorR;
		}
		if (!(timer <= 0.5f))
		{
			return;
		}
		foreach (GameObject door in doors)
		{
			door.GetComponent<ConstantForce>().force = Vector3.zero;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.name == "openkey")
		{
			a = Random.Range(0, 2);
			isArrived = true;
			if (a == 0)
			{
				doors[0].GetComponent<ConstantForce>().force = new Vector3(-10000f, 0f, 0f);
				doors[1].GetComponent<ConstantForce>().force = new Vector3(10000f, 0f, 0f);
				doors[2].GetComponent<ConstantForce>().force = new Vector3(10000f, 0f, 0f);
				doors[3].GetComponent<ConstantForce>().force = new Vector3(-10000f, 0f, 0f);
			}
			else if (a == 1)
			{
				doors[2].GetComponent<ConstantForce>().force = new Vector3(-10000f, 0f, 0f);
				doors[3].GetComponent<ConstantForce>().force = new Vector3(10000f, 0f, 0f);
				doors[0].GetComponent<ConstantForce>().force = new Vector3(10000f, 0f, 0f);
				doors[1].GetComponent<ConstantForce>().force = new Vector3(-10000f, 0f, 0f);
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name == "openkey")
		{
			isArrived = false;
			timer = DoorWaitingTime;
			light1.GetComponent<MeshRenderer>().material.color = lightColorW;
			light2.GetComponent<MeshRenderer>().material.color = lightColorW;
		}
	}
}
