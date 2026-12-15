using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class FriendItemRequest : SbBehaviour
{
	public AutoStrText accountNameText;

	public TextMeshProUGUI accountIdText;

	public Localize stateLocalize;

	public Image accountPortraitImage;

	public GameObject addButtonGo;

	public GameObject addedStateGo;

	public RequestMessage requestMessage;

	protected override void Awake()
	{
		base.Awake();
		AcceptAddFriendRequest component = addButtonGo.GetComponent<AcceptAddFriendRequest>();
		component.FriendItemRequest = this;
		AddButtonSubmittedAction(component.OnButtonSubmit);
	}

	public void SetRequestMessage(RequestMessage requestMessage)
	{
		Debug.LogFormat("SetRequestMessage requestMessage:{0}", requestMessage);
		this.requestMessage = requestMessage;
		accountNameText.text = requestMessage.displayName;
		accountNameText.ForceRebuild();
		accountIdText.text = requestMessage.specialId;
		SetState(requestMessage.state);
		PortraitData portraitDataByShortCode = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(requestMessage.avatar);
		if (portraitDataByShortCode == null)
		{
			Debug.LogErrorFormat("[FriendItemRequest] SetRequestMessage portrait code does not exist, code:{0}", requestMessage.avatar);
		}
		else
		{
			accountPortraitImage.sprite = portraitDataByShortCode.sprite;
		}
	}

	public void SetState(RequestMessage.State state)
	{
		addButtonGo.SetActive(state == RequestMessage.State.Default);
		addedStateGo.SetActive(state != RequestMessage.State.Default);
		switch (state)
		{
		case RequestMessage.State.Accepted:
			stateLocalize.SetTerm("Friends/ADDED");
			break;
		case RequestMessage.State.Outdated:
			stateLocalize.SetTerm("Friends/EXPIRED");
			break;
		}
	}
}
