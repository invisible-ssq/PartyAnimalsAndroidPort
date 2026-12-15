using System.Collections.Generic;
using NPinyin;
using Network.Account;

namespace Ui;

public class SortFriendInfoComparer : IComparer<FriendInfo>
{
	int IComparer<FriendInfo>.Compare(FriendInfo x, FriendInfo y)
	{
		bool isOnline = x.isOnline;
		bool isOnline2 = y.isOnline;
		if ((isOnline && !isOnline2) || (!isOnline && isOnline2))
		{
			return isOnline2.CompareTo(isOnline);
		}
		isOnline = x.isPartyAnimalsOnline;
		isOnline2 = y.isPartyAnimalsOnline;
		if ((isOnline && !isOnline2) || (!isOnline && isOnline2))
		{
			return isOnline2.CompareTo(isOnline);
		}
		string pinyin = Pinyin.GetPinyin(x.displayName);
		string pinyin2 = Pinyin.GetPinyin(y.displayName);
		return string.Compare(pinyin, pinyin2);
	}
}
