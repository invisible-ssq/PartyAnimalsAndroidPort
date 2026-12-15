using Replay;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ReplaySpeedDisplay : MonoBehaviour
{
	private Text speedText;

	private GameObject playIcon;

	private ReplayManager manager;

	private bool isReplayingLastFrame;

	private void Start()
	{
		if (BoltNetwork.isServer)
		{
			Object.Destroy(this);
		}
		speedText = base.transform.Find("ReplayText").GetComponent<Text>();
		playIcon = base.transform.Find("ReplayIcon").gameObject;
		manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		isReplayingLastFrame = false;
		base.transform.localScale = Vector3.zero;
	}

	private void Update()
	{
		if (manager.isReplaying)
		{
			if (!isReplayingLastFrame)
			{
				base.transform.localScale = Vector3.one;
			}
			if (manager.isReplaying)
			{
				if (manager.replaySpeed < 0f)
				{
					playIcon.transform.localRotation = new Quaternion(0f, 0f, 180f, 1f);
				}
				else
				{
					playIcon.transform.localRotation = new Quaternion(0f, 0f, 0f, 1f);
				}
				float num = Mathf.Abs(manager.replaySpeed);
				if (num > 1f)
				{
					speedText.text = "快";
				}
				else if (num > 0.5f)
				{
					speedText.text = "正常";
				}
				else if (num > 0.2f)
				{
					speedText.text = "慢";
				}
				else if (num > 0.1f)
				{
					speedText.text = "更加慢";
				}
				else if (num > 0.05f)
				{
					speedText.text = "特别慢";
				}
				else if (num > 0f)
				{
					speedText.text = "嗷嗷慢";
				}
				else
				{
					speedText.text = "暂停";
				}
			}
		}
		else if (isReplayingLastFrame)
		{
			base.transform.localScale = Vector3.zero;
		}
		isReplayingLastFrame = manager.isReplaying;
	}
}
