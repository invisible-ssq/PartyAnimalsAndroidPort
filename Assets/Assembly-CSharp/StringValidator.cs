using System.Net.Mail;
using System.Text.RegularExpressions;

public class StringValidator
{
	public static bool IsNickNameValid(string nickName)
	{
		return !string.IsNullOrEmpty(nickName) && nickName.Length <= 16 && nickName.Length >= 3;
	}

	public static bool IsEmailValid(string email)
	{
		if (string.IsNullOrEmpty(email))
		{
			return false;
		}
		try
		{
			MailAddress mailAddress = new MailAddress(email);
			return !string.IsNullOrEmpty(mailAddress.Host) && !string.IsNullOrEmpty(mailAddress.User) && mailAddress.Address == email;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsUsernameValid(string username)
	{
		return !string.IsNullOrEmpty(username) && Regex.IsMatch(username, "^[a-zA-Z0-9_]+$");
	}

	public static bool IsPwdValid(string pwd)
	{
		return pwd.Length >= 6;
	}

	public static bool IsPwdConfirmValid(string pwdConfirm, string pwd)
	{
		return pwdConfirm.Equals(pwd);
	}
}
