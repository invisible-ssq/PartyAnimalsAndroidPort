using System.Collections.Generic;
using Character;
using UnityEngine;

public class ThermoTrigger : MonoBehaviour
{
	public Rigidbody rbHip;

	public Rigidbody rbHead;

	public Rigidbody rbWaist;

	public Rigidbody rbLegL2;

	public Rigidbody rbLegR2;

	private Vector3 originalPos;

	public float followSpeed = 0.04f;

	public GameObject target;

	public Vector3 posOffset = new Vector3(0f, 1f, 0f);

	public float timer = 1f;

	public bool isWarm = false;

	public int frequency;

	public float countDown = 180f;

	public MainController thisChara;

	private bool isSmallFire = false;

	private bool isBigFire = false;

	private List<Rigidbody> rbList = new List<Rigidbody>();

	private void Start()
	{
		rbHip = thisChara.hipRigidbody;
		rbHead = thisChara.gameObject.transform.Find("GreenHead").GetComponent<Rigidbody>();
		rbWaist = thisChara.gameObject.transform.Find("GreenWaist").GetComponent<Rigidbody>();
		rbLegL2 = thisChara.gameObject.transform.Find("GreenLegL2").GetComponent<Rigidbody>();
		rbLegR2 = thisChara.gameObject.transform.Find("GreenLegR2").GetComponent<Rigidbody>();
		rbList.Add(rbHead);
		rbList.Add(rbWaist);
	}

	public void FixedUpdate()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			countDown -= Time.fixedDeltaTime;
			base.transform.position = thisChara.rigidbodyHipTransform.position + new Vector3(0f, 4f, 0f);
			frequency = 2;
			if (SingletonMonoBehaviour<BonfireCtrlMod>.singleton.thermoState == BonfireCtrlMod.temp.veryHot)
			{
				timer += Time.fixedDeltaTime / 1f;
			}
			else if (SingletonMonoBehaviour<BonfireCtrlMod>.singleton.thermoState == BonfireCtrlMod.temp.veryCold)
			{
				timer -= Time.fixedDeltaTime / 1f;
			}
			else if (SingletonMonoBehaviour<BonfireCtrlMod>.singleton.thermoState == BonfireCtrlMod.temp.hot)
			{
				timer += Time.fixedDeltaTime / 2f;
			}
			else if (SingletonMonoBehaviour<BonfireCtrlMod>.singleton.thermoState == BonfireCtrlMod.temp.cold)
			{
				timer -= Time.fixedDeltaTime / 2f;
			}
			else if (timer > 0f)
			{
				timer -= Time.fixedDeltaTime / 4f;
			}
			else
			{
				timer += Time.fixedDeltaTime / 4f;
			}
			if (timer >= 10f)
			{
				timer = 0f;
				foreach (Rigidbody rb in rbList)
				{
					ParticleSystem[] componentsInChildren = rb.GetComponentsInChildren<ParticleSystem>();
					foreach (ParticleSystem particleSystem in componentsInChildren)
					{
						if (particleSystem.gameObject.name.StartsWith("BurningEffect"))
						{
							Object.Destroy(particleSystem.gameObject, 3f);
						}
					}
				}
				isSmallFire = false;
				thisChara.InstantKill();
			}
			else if (timer >= 4f)
			{
				if (!isSmallFire)
				{
					foreach (Rigidbody rb2 in rbList)
					{
						Debug.Log("fire");
						Object.Instantiate(SingletonMonoBehaviour<BonfireCtrlMod>.singleton.BurningEffect, rb2.transform.position + new Vector3(0f, 0.5f, 0f), Quaternion.identity, rb2.transform);
					}
					isSmallFire = true;
				}
			}
			else if (timer >= -0.1f)
			{
				thisChara.characterStates.IsFrozen = false;
			}
			else if (timer <= -10f)
			{
				thisChara.ForceUngrabAll();
				thisChara.InstantKill();
				timer = 0f;
			}
			else if (timer <= -4f)
			{
				thisChara.characterStates.IsFrozen = true;
			}
			else if (timer <= 0.1f)
			{
				foreach (Rigidbody rb3 in rbList)
				{
					ParticleSystem[] componentsInChildren2 = rb3.GetComponentsInChildren<ParticleSystem>();
					foreach (ParticleSystem particleSystem2 in componentsInChildren2)
					{
						if (particleSystem2.gameObject.name.StartsWith("BurningEffect"))
						{
							Object.Destroy(particleSystem2.gameObject, 3f);
						}
					}
				}
				isSmallFire = false;
			}
			if (isWarm)
			{
				timer = 0f;
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Ending)
		{
			timer = 1f;
			countDown = 180f;
			frequency = 30;
		}
	}
}
