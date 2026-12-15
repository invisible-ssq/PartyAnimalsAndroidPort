using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Recreate.Scripts.Network.Rsa;

public class RSA_PEM
{
	public byte[] Key_Modulus;

	public byte[] Key_Exponent;

	public byte[] Key_D;

	public byte[] Val_P;

	public byte[] Val_Q;

	public byte[] Val_DP;

	public byte[] Val_DQ;

	public byte[] Val_InverseQ;

	private static readonly Regex _PEMCode = new Regex("--+.+?--+|\\s+");

	private static readonly byte[] _SeqOID = new byte[15]
	{
		48, 13, 6, 9, 42, 134, 72, 134, 247, 13,
		1, 1, 1, 5, 0
	};

	private static readonly byte[] _Ver = new byte[3] { 2, 1, 0 };

	private static readonly Regex xmlExp = new Regex("\\s*<RSAKeyValue>([<>\\/\\+=\\w\\s]+)</RSAKeyValue>\\s*");

	private static readonly Regex xmlTagExp = new Regex("<(.+?)>\\s*([^<]+?)\\s*</");

	public int KeySize => Key_Modulus.Length * 8;

	public bool HasPrivate => Key_D != null;

	private RSA_PEM()
	{
	}

	public RSA_PEM(RSACryptoServiceProvider rsa, bool convertToPublic = false)
	{
		bool flag = convertToPublic || rsa.PublicOnly;
		RSAParameters rSAParameters = rsa.ExportParameters(!flag);
		Key_Modulus = rSAParameters.Modulus;
		Key_Exponent = rSAParameters.Exponent;
		if (!flag)
		{
			Key_D = rSAParameters.D;
			Val_P = rSAParameters.P;
			Val_Q = rSAParameters.Q;
			Val_DP = rSAParameters.DP;
			Val_DQ = rSAParameters.DQ;
			Val_InverseQ = rSAParameters.InverseQ;
		}
	}

	public RSA_PEM(byte[] modulus, byte[] exponent, byte[] d, byte[] p, byte[] q, byte[] dp, byte[] dq, byte[] inverseQ)
	{
		Key_Modulus = modulus;
		Key_Exponent = exponent;
		Key_D = BigL(d, modulus.Length);
		int keyLen = modulus.Length / 2;
		Val_P = BigL(p, keyLen);
		Val_Q = BigL(q, keyLen);
		Val_DP = BigL(dp, keyLen);
		Val_DQ = BigL(dq, keyLen);
		Val_InverseQ = BigL(inverseQ, keyLen);
	}

	public RSA_PEM(byte[] modulus, byte[] exponent, byte[] dOrNull)
	{
		Key_Modulus = modulus;
		Key_Exponent = exponent;
		if (dOrNull != null)
		{
			Key_D = BigL(dOrNull, modulus.Length);
			BigInteger bigInteger = BigX(modulus);
			BigInteger e = BigX(exponent);
			BigInteger bigInteger2 = BigX(dOrNull);
			BigInteger bigInteger3 = FindFactor(e, bigInteger2, bigInteger);
			BigInteger bigInteger4 = bigInteger / bigInteger3;
			if (bigInteger3.CompareTo(bigInteger4) > 0)
			{
				BigInteger bigInteger5 = bigInteger3;
				bigInteger3 = bigInteger4;
				bigInteger4 = bigInteger5;
			}
			BigInteger bigx = bigInteger2 % (bigInteger3 - BigInteger.One);
			BigInteger bigx2 = bigInteger2 % (bigInteger4 - BigInteger.One);
			BigInteger bigx3 = BigInteger.ModPow(bigInteger4, bigInteger3 - 2, bigInteger3);
			int keyLen = modulus.Length / 2;
			Val_P = BigL(BigB(bigInteger3), keyLen);
			Val_Q = BigL(BigB(bigInteger4), keyLen);
			Val_DP = BigL(BigB(bigx), keyLen);
			Val_DQ = BigL(BigB(bigx2), keyLen);
			Val_InverseQ = BigL(BigB(bigx3), keyLen);
		}
	}

	public RSACryptoServiceProvider GetRSA()
	{
		CspParameters cspParameters = new CspParameters();
		cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(cspParameters);
		RSAParameters parameters = default(RSAParameters);
		parameters.Modulus = Key_Modulus;
		parameters.Exponent = Key_Exponent;
		if (Key_D != null)
		{
			parameters.D = Key_D;
			parameters.P = Val_P;
			parameters.Q = Val_Q;
			parameters.DP = Val_DP;
			parameters.DQ = Val_DQ;
			parameters.InverseQ = Val_InverseQ;
		}
		rSACryptoServiceProvider.ImportParameters(parameters);
		return rSACryptoServiceProvider;
	}

	public static BigInteger BigX(byte[] bigb)
	{
		if (bigb[0] > 127)
		{
			byte[] array = new byte[bigb.Length + 1];
			Array.Copy(bigb, 0, array, 1, bigb.Length);
			bigb = array;
		}
		byte[] rev = new byte[bigb.Length];
		System.Array.Copy(bigb, rev, bigb.Length);
		System.Array.Reverse(rev);
		return new BigInteger(rev);
	}

	public static byte[] BigB(BigInteger bigx)
	{
		byte[] array = bigx.ToByteArray();
		System.Array.Reverse(array);
		if (array[0] == 0)
		{
			byte[] array2 = new byte[array.Length - 1];
			Array.Copy(array, 1, array2, 0, array2.Length);
			array = array2;
		}
		return array;
	}

	public static byte[] BigL(byte[] bytes, int keyLen)
	{
		if (keyLen - bytes.Length == 1)
		{
			byte[] array = new byte[bytes.Length + 1];
			Array.Copy(bytes, 0, array, 1, bytes.Length);
			bytes = array;
		}
		return bytes;
	}

	private static BigInteger FindFactor(BigInteger e, BigInteger d, BigInteger n)
	{
		BigInteger bigInteger = e * d - BigInteger.One;
		int num = -1;
		if (bigInteger != BigInteger.Zero)
		{
			num = (int)(BigInteger.Log(bigInteger & -bigInteger) / BigInteger.Log(2));
		}
		BigInteger exponent = bigInteger >> num;
		long ticks = DateTime.Now.Ticks;
		for (int i = 2; i % 10 != 0 || DateTime.Now.Ticks - ticks <= 30000000; i++)
		{
			BigInteger bigInteger2 = BigInteger.ModPow(new BigInteger(i), exponent, n);
			for (int j = 1; j <= num; j++)
			{
				if (bigInteger2 == BigInteger.One)
				{
					break;
				}
				if (bigInteger2 == n - BigInteger.One)
				{
					break;
				}
				BigInteger bigInteger3 = bigInteger2 * bigInteger2 % n;
				if (bigInteger3 == BigInteger.One)
				{
					return BigInteger.GreatestCommonDivisor(bigInteger2 - BigInteger.One, n);
				}
				bigInteger2 = bigInteger3;
			}
		}
		throw new Exception("推算RSA.P超时");
	}

	public static RSA_PEM FromPEM(string pem)
	{
		RSA_PEM rSA_PEM = new RSA_PEM();
		string s = _PEMCode.Replace(pem, "");
		byte[] data = null;
		try
		{
			data = Convert.FromBase64String(s);
		}
		catch
		{
		}
		if (data == null)
		{
			throw new Exception("PEM内容无效");
		}
		int idx = 0;
		Func<byte, int> readLen = delegate(byte first)
		{
			if (data[idx] == first)
			{
				idx++;
				if (data[idx] == 129)
				{
					idx++;
					return data[idx++];
				}
				if (data[idx] == 130)
				{
					idx++;
					return (data[idx++] << 8) + data[idx++];
				}
				if (data[idx] < 128)
				{
					return data[idx++];
				}
			}
			throw new Exception("PEM未能提取到数据");
		};
		Func<byte[]> func = delegate
		{
			int num5 = readLen(2);
			if (data[idx] == 0)
			{
				idx++;
				num5--;
			}
			byte[] array = new byte[num5];
			for (int i = 0; i < num5; i++)
			{
				array[i] = data[idx + i];
			}
			idx += num5;
			return array;
		};
		Func<byte[], bool> func2 = delegate(byte[] byts)
		{
			int num4 = 0;
			while (num4 < byts.Length)
			{
				if (idx >= data.Length)
				{
					return false;
				}
				if (byts[num4] != data[idx])
				{
					return false;
				}
				num4++;
				idx++;
			}
			return true;
		};
		if (pem.Contains("PUBLIC KEY"))
		{
			readLen(48);
			int num = idx;
			if (func2(_SeqOID))
			{
				readLen(3);
				idx++;
				readLen(48);
			}
			else
			{
				idx = num;
			}
			rSA_PEM.Key_Modulus = func();
			rSA_PEM.Key_Exponent = func();
		}
		else
		{
			if (!pem.Contains("PRIVATE KEY"))
			{
				throw new Exception("pem需要BEGIN END标头");
			}
			readLen(48);
			if (!func2(_Ver))
			{
				throw new Exception("PEM未知版本");
			}
			int num2 = idx;
			if (func2(_SeqOID))
			{
				readLen(4);
				readLen(48);
				if (!func2(_Ver))
				{
					throw new Exception("PEM版本无效");
				}
			}
			else
			{
				idx = num2;
			}
			rSA_PEM.Key_Modulus = func();
			rSA_PEM.Key_Exponent = func();
			int num3 = rSA_PEM.Key_Modulus.Length;
			rSA_PEM.Key_D = BigL(func(), num3);
			num3 /= 2;
			rSA_PEM.Val_P = BigL(func(), num3);
			rSA_PEM.Val_Q = BigL(func(), num3);
			rSA_PEM.Val_DP = BigL(func(), num3);
			rSA_PEM.Val_DQ = BigL(func(), num3);
			rSA_PEM.Val_InverseQ = BigL(func(), num3);
		}
		return rSA_PEM;
	}

	public string ToPEM_PKCS1(bool convertToPublic = false)
	{
		return ToPEM(convertToPublic, privateUsePKCS8: false, publicUsePKCS8: false);
	}

	public string ToPEM_PKCS8(bool convertToPublic = false)
	{
		return ToPEM(convertToPublic, privateUsePKCS8: true, publicUsePKCS8: true);
	}

	public string ToPEM(bool convertToPublic, bool privateUsePKCS8, bool publicUsePKCS8)
	{
		MemoryStream ms = new MemoryStream();
		Action<int> writeLenByte = delegate(int len)
		{
			if (len < 128)
			{
				ms.WriteByte((byte)len);
			}
			else if (len <= 255)
			{
				ms.WriteByte(129);
				ms.WriteByte((byte)len);
			}
			else
			{
				ms.WriteByte(130);
				ms.WriteByte((byte)((uint)(len >> 8) & 0xFFu));
				ms.WriteByte((byte)((uint)len & 0xFFu));
			}
		};
		Action<byte[]> action = delegate(byte[] byts)
		{
			bool flag = byts[0] >> 4 >= 8;
			ms.WriteByte(2);
			int obj = byts.Length + (flag ? 1 : 0);
			writeLenByte(obj);
			if (flag)
			{
				ms.WriteByte(0);
			}
			ms.Write(byts, 0, byts.Length);
		};
		Func<int, byte[], byte[]> func = delegate(int index, byte[] byts)
		{
			int num3 = byts.Length - index;
			ms.SetLength(0L);
			ms.Write(byts, 0, index);
			writeLenByte(num3);
			ms.Write(byts, index, num3);
			return ms.ToArray();
		};
		Action<MemoryStream, byte[]> action2 = delegate(MemoryStream stream, byte[] byts)
		{
			stream.Write(byts, 0, byts.Length);
		};
		Func<string, int, string> func2 = delegate(string text, int line)
		{
			int i = 0;
			int length = text.Length;
			StringBuilder stringBuilder = new StringBuilder();
			for (; i < length; i += line)
			{
				if (i > 0)
				{
					stringBuilder.Append('\n');
				}
				if (i + line >= length)
				{
					stringBuilder.Append(text.Substring(i));
				}
				else
				{
					stringBuilder.Append(text.Substring(i, line));
				}
			}
			return stringBuilder.ToString();
		};
		if (Key_D == null || convertToPublic)
		{
			ms.WriteByte(48);
			int arg = (int)ms.Length;
			int num = -1;
			int arg2 = -1;
			if (publicUsePKCS8)
			{
				action2(ms, _SeqOID);
				ms.WriteByte(3);
				num = (int)ms.Length;
				ms.WriteByte(0);
				ms.WriteByte(48);
				arg2 = (int)ms.Length;
			}
			action(Key_Modulus);
			action(Key_Exponent);
			byte[] arg3 = ms.ToArray();
			if (num != -1)
			{
				arg3 = func(arg2, arg3);
				arg3 = func(num, arg3);
			}
			arg3 = func(arg, arg3);
			string text2 = " PUBLIC KEY";
			if (!publicUsePKCS8)
			{
				text2 = " RSA" + text2;
			}
			return "-----BEGIN" + text2 + "-----\n" + func2(Convert.ToBase64String(arg3), 64) + "\n-----END" + text2 + "-----";
		}
		ms.WriteByte(48);
		int arg4 = (int)ms.Length;
		action2(ms, _Ver);
		int num2 = -1;
		int arg5 = -1;
		if (privateUsePKCS8)
		{
			action2(ms, _SeqOID);
			ms.WriteByte(4);
			num2 = (int)ms.Length;
			ms.WriteByte(48);
			arg5 = (int)ms.Length;
			action2(ms, _Ver);
		}
		action(Key_Modulus);
		action(Key_Exponent);
		action(Key_D);
		action(Val_P);
		action(Val_Q);
		action(Val_DP);
		action(Val_DQ);
		action(Val_InverseQ);
		byte[] arg6 = ms.ToArray();
		if (num2 != -1)
		{
			arg6 = func(arg5, arg6);
			arg6 = func(num2, arg6);
		}
		arg6 = func(arg4, arg6);
		string text3 = " PRIVATE KEY";
		if (!privateUsePKCS8)
		{
			text3 = " RSA" + text3;
		}
		return "-----BEGIN" + text3 + "-----\n" + func2(Convert.ToBase64String(arg6), 64) + "\n-----END" + text3 + "-----";
	}

	public static RSA_PEM FromXML(string xml)
	{
		RSA_PEM rSA_PEM = new RSA_PEM();
		Match match = xmlExp.Match(xml);
		if (!match.Success)
		{
			throw new Exception("XML内容不符合要求");
		}
		Match match2 = xmlTagExp.Match(match.Groups[1].Value);
		while (match2.Success)
		{
			string value = match2.Groups[1].Value;
			string value2 = match2.Groups[2].Value;
			byte[] array = Convert.FromBase64String(value2);
			switch (value)
			{
			case "Modulus":
				rSA_PEM.Key_Modulus = array;
				break;
			case "Exponent":
				rSA_PEM.Key_Exponent = array;
				break;
			case "D":
				rSA_PEM.Key_D = array;
				break;
			case "P":
				rSA_PEM.Val_P = array;
				break;
			case "Q":
				rSA_PEM.Val_Q = array;
				break;
			case "DP":
				rSA_PEM.Val_DP = array;
				break;
			case "DQ":
				rSA_PEM.Val_DQ = array;
				break;
			case "InverseQ":
				rSA_PEM.Val_InverseQ = array;
				break;
			}
			match2 = match2.NextMatch();
		}
		if (rSA_PEM.Key_Modulus == null || rSA_PEM.Key_Exponent == null)
		{
			throw new Exception("XML公钥丢失");
		}
		if (rSA_PEM.Key_D != null && (rSA_PEM.Val_P == null || rSA_PEM.Val_Q == null || rSA_PEM.Val_DP == null || rSA_PEM.Val_DQ == null || rSA_PEM.Val_InverseQ == null))
		{
			return new RSA_PEM(rSA_PEM.Key_Modulus, rSA_PEM.Key_Exponent, rSA_PEM.Key_D);
		}
		return rSA_PEM;
	}

	public string ToXML(bool convertToPublic)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<RSAKeyValue>");
		stringBuilder.Append("<Modulus>" + Convert.ToBase64String(Key_Modulus) + "</Modulus>");
		stringBuilder.Append("<Exponent>" + Convert.ToBase64String(Key_Exponent) + "</Exponent>");
		if (!(Key_D == null || convertToPublic))
		{
			stringBuilder.Append("<P>" + Convert.ToBase64String(Val_P) + "</P>");
			stringBuilder.Append("<Q>" + Convert.ToBase64String(Val_Q) + "</Q>");
			stringBuilder.Append("<DP>" + Convert.ToBase64String(Val_DP) + "</DP>");
			stringBuilder.Append("<DQ>" + Convert.ToBase64String(Val_DQ) + "</DQ>");
			stringBuilder.Append("<InverseQ>" + Convert.ToBase64String(Val_InverseQ) + "</InverseQ>");
			stringBuilder.Append("<D>" + Convert.ToBase64String(Key_D) + "</D>");
		}
		stringBuilder.Append("</RSAKeyValue>");
		return stringBuilder.ToString();
	}
}
