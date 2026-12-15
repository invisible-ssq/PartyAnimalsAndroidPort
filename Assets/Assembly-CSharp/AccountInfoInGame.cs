using System.Text;
using UnityEngine;

public class AccountInfoInGame : MonoBehaviour
{
	public enum SkinSourceType
	{
		Unknown,
		NewSkin,
		OldSkin
	}

	private string m_AccountId;

	private SkinSourceType m_SkinSource = SkinSourceType.Unknown;

	public string accountId
	{
		get
		{
			return m_AccountId;
		}
		set
		{
			if (m_AccountId != value)
			{
				if (!string.IsNullOrEmpty(m_AccountId) && SingletonMonoBehaviour<AccountInfoInGameManager>.singleton != null)
				{
					SingletonMonoBehaviour<AccountInfoInGameManager>.singleton.RemoveAccountInfoInGame(this);
				}
				m_AccountId = value;
				if (!string.IsNullOrEmpty(m_AccountId) && SingletonMonoBehaviour<AccountInfoInGameManager>.singleton != null)
				{
					SingletonMonoBehaviour<AccountInfoInGameManager>.singleton.AddAccountInfoInGame(this);
				}
				Debug.Log($"[AccountInfoInGame] accountId:{m_AccountId}, this:{this}");
			}
		}
	}

	public SkinSourceType skinSource
	{
		get
		{
			return m_SkinSource;
		}
		set
		{
			if (m_SkinSource != value)
			{
				m_SkinSource = value;
				Debug.Log($"[AccountInfoInGame] skinSource:{m_SkinSource}, this:{this}");
			}
		}
	}

	private void OnDestroy()
	{
		accountId = string.Empty;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[accountId:{0}", accountId);
		stringBuilder.AppendFormat(", InstanceID:{0}", GetInstanceID());
		stringBuilder.AppendFormat(", skinSource:{0}", skinSource);
		return stringBuilder.ToString();
	}
}
