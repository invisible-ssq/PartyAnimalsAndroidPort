using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public static class DataHelpers
{
	public static DateTime ConvertJsDateToDateTime(long milliTime)
	{
		long ticks = new DateTime(1970, 1, 1).Ticks + milliTime * 10000 + (long)(TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now).Hours * 3600) * 10000000L;
		return new DateTime(ticks);
	}

	public static DateTime ConvertAwsDateToDateTime(long second)
	{
		long ticks = new DateTime(1970, 1, 1).Ticks + second * 1000 * 10000;
		return new DateTime(ticks);
	}

	public static long ConvertDateTimeToJsTime(DateTime dateTime)
	{
		long num = dateTime.Ticks - new DateTime(1970, 1, 1).Ticks;
		return num / 10000;
	}

	public static string EncryptByAes(string target, string password)
	{
		byte[] array = new byte[8];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetNonZeroBytes(array);
		DeriveKeyAndIV(password, array, out var key, out var iv);
		byte[] array2 = EncryptStringToBytesAes(target, key, iv);
		byte[] array3 = new byte[array.Length + array2.Length + 8];
		Buffer.BlockCopy(Encoding.ASCII.GetBytes("Salted__"), 0, array3, 0, 8);
		Buffer.BlockCopy(array, 0, array3, 8, array.Length);
		Buffer.BlockCopy(array2, 0, array3, array.Length + 8, array2.Length);
		return Convert.ToBase64String(array3);
	}

	private static void DeriveKeyAndIV(string passphrase, byte[] salt, out byte[] key, out byte[] iv)
	{
		List<byte> list = new List<byte>(48);
		byte[] bytes = Encoding.UTF8.GetBytes(passphrase);
		byte[] array = new byte[0];
		MD5 mD = MD5.Create();
		bool flag = false;
		while (!flag)
		{
			int num = array.Length + bytes.Length + salt.Length;
			byte[] array2 = new byte[num];
			Buffer.BlockCopy(array, 0, array2, 0, array.Length);
			Buffer.BlockCopy(bytes, 0, array2, array.Length, bytes.Length);
			Buffer.BlockCopy(salt, 0, array2, array.Length + bytes.Length, salt.Length);
			array = mD.ComputeHash(array2);
			list.AddRange(array);
			if (list.Count >= 48)
			{
				flag = true;
			}
		}
		key = new byte[32];
		iv = new byte[16];
		list.CopyTo(0, key, 0, 32);
		list.CopyTo(32, iv, 0, 16);
		mD.Clear();
		mD = null;
	}

	private static byte[] EncryptStringToBytesAes(string plainText, byte[] key, byte[] iv)
	{
		if (plainText == null || plainText.Length <= 0)
		{
			throw new ArgumentNullException("plainText");
		}
		if (key == null || key.Length == 0)
		{
			throw new ArgumentNullException("key");
		}
		if (iv == null || iv.Length == 0)
		{
			throw new ArgumentNullException("iv");
		}
		RijndaelManaged rijndaelManaged = null;
		MemoryStream memoryStream;
		try
		{
			rijndaelManaged = new RijndaelManaged
			{
				Mode = CipherMode.CBC,
				KeySize = 256,
				BlockSize = 128,
				Key = key,
				IV = iv
			};
			ICryptoTransform transform = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
			memoryStream = new MemoryStream();
			using CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(plainText);
			streamWriter.Flush();
			streamWriter.Close();
		}
		finally
		{
			rijndaelManaged?.Clear();
		}
		return memoryStream.ToArray();
	}

	public static int GetVersionNumber(string version)
	{
		string pattern = "\\(Build-([0-9]+)\\)";
		IEnumerator enumerator = Regex.Matches(version, pattern).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				Match match = (Match)enumerator.Current;
				GroupCollection groups = match.Groups;
				return int.Parse(groups[1].Value);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.stage != 0)
		{
			Debug.LogErrorFormat("DataHelper.GetVersionNumber: bad version = {0}", version);
		}
		return 0;
	}

	public static List<string> ConvertJArray(JArray array)
	{
		List<string> list = new List<string>();
		foreach (JToken item2 in array)
		{
			string item = (string)item2;
			list.Add(item);
		}
		return list;
	}

	public static StaticGameInfo.Region GetRegionFromCognitoId(string cognitoId)
	{
		string[] array = cognitoId.Split(':');
		string text = array[0];
		if (text.Contains("cn-north"))
		{
			return StaticGameInfo.Region.Cn;
		}
		if (text.Contains("us-east") || text.Contains("us-west") || text.Contains("ca-central"))
		{
			return StaticGameInfo.Region.Na;
		}
		if (text.Contains("ap-south") || text.Contains("ap-north"))
		{
			return StaticGameInfo.Region.As;
		}
		if (text.Contains("eu-central") || text.Contains("eu-west"))
		{
			return StaticGameInfo.Region.Eu;
		}
		if (text.Contains("sa-east"))
		{
			return StaticGameInfo.Region.Sa;
		}
		Debug.LogErrorFormat("GetRegionFromCognitoId: bad region endpoint = {0}", text);
		return StaticGameInfo.Region.Na;
	}

	public static StaticGameInfo.Region GetRegionFromRegionEndpoint(string s)
	{
		if (s.Contains("cn-north"))
		{
			return StaticGameInfo.Region.Cn;
		}
		if (s.Contains("us-east") || s.Contains("us-west") || s.Contains("ca-central"))
		{
			return StaticGameInfo.Region.Na;
		}
		if (s.Contains("ap-south") || s.Contains("ap-north"))
		{
			return StaticGameInfo.Region.As;
		}
		if (s.Contains("eu-central") || s.Contains("eu-west"))
		{
			return StaticGameInfo.Region.Eu;
		}
		if (s.Contains("sa-east"))
		{
			return StaticGameInfo.Region.Sa;
		}
		Debug.LogErrorFormat("GetRegionFromRegionEndpoint: bad region endpoint = {0}", s);
		return StaticGameInfo.Region.Na;
	}
}
