using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Recreate.Scripts.Network.Rsa;

public class RSA
{
	private RSACryptoServiceProvider rsa;

	public RSACryptoServiceProvider RSAObject => rsa;

	public int KeySize => rsa.KeySize;

	public bool HasPrivate => !rsa.PublicOnly;

	public string ToXML(bool convertToPublic = false)
	{
		return rsa.ToXmlString(!rsa.PublicOnly && !convertToPublic);
	}

	public RSA_PEM ToPEM(bool convertToPublic = false)
	{
		return new RSA_PEM(rsa, convertToPublic);
	}

	public string Encode(string str)
	{
		return Convert.ToBase64String(Encode(Encoding.UTF8.GetBytes(str)));
	}

	public byte[] Encode(byte[] data)
	{
		int num = rsa.KeySize / 8 - 11;
		if (data.Length <= num)
		{
			return rsa.Encrypt(data, fOAEP: false);
		}
		using MemoryStream memoryStream = new MemoryStream(data);
		using MemoryStream memoryStream2 = new MemoryStream();
		byte[] array = new byte[num];
		for (int num2 = memoryStream.Read(array, 0, num); num2 > 0; num2 = memoryStream.Read(array, 0, num))
		{
			byte[] array2 = new byte[num2];
			Array.Copy(array, 0, array2, 0, num2);
			byte[] array3 = rsa.Encrypt(array2, fOAEP: false);
			memoryStream2.Write(array3, 0, array3.Length);
		}
		return memoryStream2.ToArray();
	}

	public string DecodeOrNull(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		byte[] array = null;
		try
		{
			array = Convert.FromBase64String(str);
		}
		catch
		{
		}
		if (array == null)
		{
			return null;
		}
		byte[] array2 = DecodeOrNull(array);
		if (array2 == null)
		{
			return null;
		}
		return Encoding.UTF8.GetString(array2);
	}

	public byte[] DecodeOrNull(byte[] data)
	{
		try
		{
			int num = rsa.KeySize / 8;
			if (data.Length <= num)
			{
				return rsa.Decrypt(data, fOAEP: false);
			}
			using MemoryStream memoryStream = new MemoryStream(data);
			using MemoryStream memoryStream2 = new MemoryStream();
			byte[] array = new byte[num];
			for (int num2 = memoryStream.Read(array, 0, num); num2 > 0; num2 = memoryStream.Read(array, 0, num))
			{
				byte[] array2 = new byte[num2];
				Array.Copy(array, 0, array2, 0, num2);
				byte[] array3 = rsa.Decrypt(array2, fOAEP: false);
				memoryStream2.Write(array3, 0, array3.Length);
			}
			return memoryStream2.ToArray();
		}
		catch
		{
			return null;
		}
	}

	public string Sign(string hash, string str)
	{
		return Convert.ToBase64String(Sign(hash, Encoding.UTF8.GetBytes(str)));
	}

	public byte[] Sign(string hash, byte[] data)
	{
		return rsa.SignData(data, hash);
	}

	public bool Verify(string hash, string sgin, string str)
	{
		byte[] array = null;
		try
		{
			array = Convert.FromBase64String(sgin);
		}
		catch
		{
		}
		if (array == null)
		{
			return false;
		}
		return Verify(hash, array, Encoding.UTF8.GetBytes(str));
	}

	public bool Verify(string hash, byte[] sgin, byte[] data)
	{
		try
		{
			return rsa.VerifyData(data, hash, sgin);
		}
		catch
		{
			return false;
		}
	}

	public RSA(int keySize)
	{
		rsa = new RSACryptoServiceProvider(keySize, new CspParameters
		{
			Flags = CspProviderFlags.UseMachineKeyStore
		});
	}

	public RSA(string xml)
	{
		rsa = new RSACryptoServiceProvider(new CspParameters
		{
			Flags = CspProviderFlags.UseMachineKeyStore
		});
		rsa.FromXmlString(xml);
	}

	public RSA(string pem, bool noop)
	{
		rsa = RSA_PEM.FromPEM(pem).GetRSA();
	}

	public RSA(RSA_PEM pem)
	{
		rsa = pem.GetRSA();
	}

	public RSA(byte[] modulus, byte[] exponent, byte[] dOrNull)
	{
		rsa = new RSA_PEM(modulus, exponent, dOrNull).GetRSA();
	}

	public RSA(byte[] modulus, byte[] exponent, byte[] d, byte[] p, byte[] q, byte[] dp, byte[] dq, byte[] inverseQ)
	{
		rsa = new RSA_PEM(modulus, exponent, d, p, q, dp, dq, inverseQ).GetRSA();
	}
}
