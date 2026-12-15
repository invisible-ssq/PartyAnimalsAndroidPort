using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class CustomizedDebuff : MonoBehaviour, CharacterListManager.ICharacterCallbacks
{
	[SerializeField]
	public bool expanding = true;

	[SerializeField]
	public float expandRate = 1f;

	[SerializeField]
	public bool affectInside = true;

	[SerializeField]
	private float effectInterval = 3f;

	[SerializeField]
	private float tickingDamage = 0.1f;

	public bool sleep = false;

	private bool dmgDisabled = false;

	public float scaleLimit;

	public float pauseEveryNSeconds;

	private float expandTimeCount;

	public float pauseFor;

	private float pauseTimeCount;

	public List<MainController> underEffect = new List<MainController>();

	private float timer;

	public bool isDisabled { get; set; }

	private void Start()
	{
		timer = 0f;
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		StartCoroutine(ShowFogDelayed());
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
		}
	}

	protected void FixedUpdate()
	{
		if (isDisabled || sleep)
		{
			return;
		}
		if (expanding && base.transform.localScale.x - scaleLimit >= expandRate / 100f)
		{
			if (expandTimeCount < pauseEveryNSeconds)
			{
				expandTimeCount += Time.deltaTime;
				base.transform.localScale += Vector3.one * expandRate / 100f;
			}
			else if (pauseTimeCount < pauseFor)
			{
				pauseTimeCount += Time.deltaTime;
			}
			else
			{
				pauseTimeCount = 0f;
				expandTimeCount = 0f;
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState != GameStateManager.RoundState.Fighting)
		{
			return;
		}
		timer += Time.deltaTime;
		if (!(timer % effectInterval <= Time.deltaTime) || dmgDisabled)
		{
			return;
		}
		foreach (MainController item in underEffect)
		{
			if (item.healthForDisplay > 0)
			{
				item.DoDamage(tickingDamage);
			}
		}
	}

	public void IsSleep(bool pram)
	{
		sleep = pram;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.gameObject.name.StartsWith("GreenHip"))
		{
			if (affectInside)
			{
				underEffect.Add(other.gameObject.transform.parent.gameObject.GetComponent<MainController>());
			}
			else
			{
				underEffect.Remove(other.gameObject.transform.parent.gameObject.GetComponent<MainController>());
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.gameObject.name.StartsWith("GreenHip"))
		{
			if (affectInside)
			{
				underEffect.Remove(other.gameObject.transform.parent.gameObject.GetComponent<MainController>());
			}
			else
			{
				underEffect.Add(other.gameObject.transform.parent.gameObject.GetComponent<MainController>());
			}
		}
	}

	private IEnumerator ShowFogDelayed()
	{
		yield return new WaitForSeconds(3f);
	}

	public void DisableDamage()
	{
		dmgDisabled = true;
	}

	public void OnCharacterAdded(MainController mainController)
	{
		if (!affectInside)
		{
			underEffect.Add(mainController);
		}
	}

	public void OnCharacterRemoved(MainController mainController)
	{
		if (!affectInside && underEffect.Contains(mainController))
		{
			underEffect.Remove(mainController);
		}
	}
}
