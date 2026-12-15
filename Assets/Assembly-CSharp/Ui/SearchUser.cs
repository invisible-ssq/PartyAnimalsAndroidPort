using System.Collections.Generic;
using Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SearchUser : SbBehaviour
{
	public InputField inputField;

	public SearchUserScrollView searchUserScrollView;

	protected override void Start()
	{
		base.Start();
		inputField.characterLimit = 20;
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		string text = inputField.text;
		Debug.LogFormat("SearchUser specialId:\"{0}\"", text);
		PlayerFriendsManager.singleton.SearchPlayers(string.Empty, text, string.Empty, string.Empty, SearchResultCallback);
	}

	private void SearchResultCallback(List<FriendInfo> searchResult)
	{
		if (searchResult == null)
		{
			Debug.LogErrorFormat("[SearchUser] SearchResultCallback searchResult is null");
			return;
		}
		Debug.LogFormat("[SearchUser] SearchResultCallback searchResult's count is {0}", searchResult.Count);
		if (searchResult.Count == 0)
		{
			searchUserScrollView.ClearItem();
			return;
		}
		searchUserScrollView.ClearItem();
		for (int i = 0; i < searchResult.Count; i++)
		{
			FriendInfo friendInfo = searchResult[i];
			Debug.LogFormat("index:{0}, friendInfo:{1}", i, friendInfo);
			searchUserScrollView.AddItem(friendInfo);
		}
	}
}
