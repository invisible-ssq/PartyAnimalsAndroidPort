using Character;
using UnityEngine;

public class FreezeTrigger : MonoBehaviour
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

	private void Start()
	{
		rbHip = thisChara.hipRigidbody;
		rbWaist = thisChara.gameObject.transform.Find("GreenWaist").GetComponent<Rigidbody>();
		rbLegL2 = thisChara.gameObject.transform.Find("GreenLegL2").GetComponent<Rigidbody>();
		rbLegR2 = thisChara.gameObject.transform.Find("GreenLegR2").GetComponent<Rigidbody>();
	}

	public void FixedUpdate()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			countDown -= Time.fixedDeltaTime;
			base.transform.position = thisChara.rigidbodyHipTransform.position + new Vector3(0f, 4f, 0f);
			frequency = (SingletonMonoBehaviour<BonfireCtrl>.singleton.isBlizzardStrong ? 2 : 3000);
			if (!isWarm && rbHip != null)
			{
				timer -= Time.fixedDeltaTime / (float)frequency;
				if (timer <= 0f)
				{
					thisChara.InstantKill();
					thisChara.characterStates.IsFrozen = true;
					timer = 0f;
				}
			}
			if (isWarm)
			{
				timer += Time.fixedDeltaTime / 5f;
				if (timer >= 1f)
				{
					timer = 1f;
				}
			}
			if (rbHip != null)
			{
				rbHip.velocity *= timer;
				rbWaist.velocity *= timer;
				rbLegL2.velocity *= timer;
				rbLegR2.velocity *= timer;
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
