using System.IO;
using UnityEngine;

namespace Recreate.Scripts.Network.Rsa;

public class RSAUtils
{
	private const string PubKeyPath = "C:\\Red.pill.pub";

	public static string SignData(string data, string redPill)
	{
		RSA rSA = new RSA(RSA_PEM.FromPEM(redPill));
		string text = rSA.Sign("SHA256", data);
		Debug.LogFormat("Signature content is: {0}", text);
		return text;
	}

	public static string GetSigner()
	{
		if (!PubKeyExist())
		{
			Debug.LogError("PubKey is not exist when get signer");
			return "";
		}
		using StreamReader streamReader = new StreamReader("C:\\Red.pill.pub");
		string text = streamReader.ReadToEnd();
		return text.Split(' ')[2].Replace("\r\n", string.Empty);
	}

	public static bool PubKeyExist()
	{
		return File.Exists("C:\\Red.pill.pub");
	}
}
