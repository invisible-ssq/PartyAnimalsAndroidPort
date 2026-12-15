using System.Collections;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Asn1;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Asn1.Iana;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Asn1.Nist;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Asn1.Pkcs;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Asn1.Rosstandart;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Crypto;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Crypto.Engines;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Crypto.Macs;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Crypto.Paddings;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Utilities;

namespace BestHTTP.SecureProtocol.Org.BouncyCastle.Security;

public sealed class MacUtilities
{
	private static readonly IDictionary algorithms;

	private MacUtilities()
	{
	}

	static MacUtilities()
	{
		algorithms = Platform.CreateHashtable();
		algorithms[IanaObjectIdentifiers.HmacMD5.Id] = "HMAC-MD5";
		algorithms[IanaObjectIdentifiers.HmacRipeMD160.Id] = "HMAC-RIPEMD160";
		algorithms[IanaObjectIdentifiers.HmacSha1.Id] = "HMAC-SHA1";
		algorithms[IanaObjectIdentifiers.HmacTiger.Id] = "HMAC-TIGER";
		algorithms[PkcsObjectIdentifiers.IdHmacWithSha1.Id] = "HMAC-SHA1";
		algorithms[PkcsObjectIdentifiers.IdHmacWithSha224.Id] = "HMAC-SHA224";
		algorithms[PkcsObjectIdentifiers.IdHmacWithSha256.Id] = "HMAC-SHA256";
		algorithms[PkcsObjectIdentifiers.IdHmacWithSha384.Id] = "HMAC-SHA384";
		algorithms[PkcsObjectIdentifiers.IdHmacWithSha512.Id] = "HMAC-SHA512";
		algorithms[NistObjectIdentifiers.IdHMacWithSha3_224.Id] = "HMAC-SHA3-224";
		algorithms[NistObjectIdentifiers.IdHMacWithSha3_256.Id] = "HMAC-SHA3-256";
		algorithms[NistObjectIdentifiers.IdHMacWithSha3_384.Id] = "HMAC-SHA3-384";
		algorithms[NistObjectIdentifiers.IdHMacWithSha3_512.Id] = "HMAC-SHA3-512";
		algorithms[RosstandartObjectIdentifiers.id_tc26_hmac_gost_3411_12_256.Id] = "HMAC-GOST3411-2012-256";
		algorithms[RosstandartObjectIdentifiers.id_tc26_hmac_gost_3411_12_512.Id] = "HMAC-GOST3411-2012-512";
		algorithms["DES"] = "DESMAC";
		algorithms["DES/CFB8"] = "DESMAC/CFB8";
		algorithms["DES64"] = "DESMAC64";
		algorithms["DESEDE"] = "DESEDEMAC";
		algorithms[PkcsObjectIdentifiers.DesEde3Cbc.Id] = "DESEDEMAC";
		algorithms["DESEDE/CFB8"] = "DESEDEMAC/CFB8";
		algorithms["DESISO9797MAC"] = "DESWITHISO9797";
		algorithms["DESEDE64"] = "DESEDEMAC64";
		algorithms["DESEDE64WITHISO7816-4PADDING"] = "DESEDEMAC64WITHISO7816-4PADDING";
		algorithms["DESEDEISO9797ALG1MACWITHISO7816-4PADDING"] = "DESEDEMAC64WITHISO7816-4PADDING";
		algorithms["DESEDEISO9797ALG1WITHISO7816-4PADDING"] = "DESEDEMAC64WITHISO7816-4PADDING";
		algorithms["ISO9797ALG3"] = "ISO9797ALG3MAC";
		algorithms["ISO9797ALG3MACWITHISO7816-4PADDING"] = "ISO9797ALG3WITHISO7816-4PADDING";
		algorithms["SKIPJACK"] = "SKIPJACKMAC";
		algorithms["SKIPJACK/CFB8"] = "SKIPJACKMAC/CFB8";
		algorithms["IDEA"] = "IDEAMAC";
		algorithms["IDEA/CFB8"] = "IDEAMAC/CFB8";
		algorithms["RC2"] = "RC2MAC";
		algorithms["RC2/CFB8"] = "RC2MAC/CFB8";
		algorithms["RC5"] = "RC5MAC";
		algorithms["RC5/CFB8"] = "RC5MAC/CFB8";
		algorithms["GOST28147"] = "GOST28147MAC";
		algorithms["VMPC"] = "VMPCMAC";
		algorithms["VMPC-MAC"] = "VMPCMAC";
		algorithms["SIPHASH"] = "SIPHASH-2-4";
		algorithms["PBEWITHHMACSHA"] = "PBEWITHHMACSHA1";
		algorithms["1.3.14.3.2.26"] = "PBEWITHHMACSHA1";
	}

	public static IMac GetMac(DerObjectIdentifier id)
	{
		return GetMac(id.Id);
	}

	public static IMac GetMac(string algorithm)
	{
		string text = Platform.ToUpperInvariant(algorithm);
		string text2 = (string)algorithms[text];
		if (text2 == null)
		{
			text2 = text;
		}
		if (Platform.StartsWith(text2, "PBEWITH"))
		{
			text2 = text2.Substring("PBEWITH".Length);
		}
		if (!Platform.StartsWith(text2, "HMAC"))
		{
			switch (text2)
			{
			case "AESCMAC":
				return new CMac(new AesEngine());
			case "DESMAC":
				return new CbcBlockCipherMac(new DesEngine());
			case "DESMAC/CFB8":
				return new CfbBlockCipherMac(new DesEngine());
			case "DESMAC64":
				return new CbcBlockCipherMac(new DesEngine(), 64);
			case "DESEDECMAC":
				return new CMac(new DesEdeEngine());
			case "DESEDEMAC":
				return new CbcBlockCipherMac(new DesEdeEngine());
			case "DESEDEMAC/CFB8":
				return new CfbBlockCipherMac(new DesEdeEngine());
			case "DESEDEMAC64":
				return new CbcBlockCipherMac(new DesEdeEngine(), 64);
			case "DESEDEMAC64WITHISO7816-4PADDING":
				return new CbcBlockCipherMac(new DesEdeEngine(), 64, new ISO7816d4Padding());
			default:
				if (!(text2 == "ISO9797ALG3MAC"))
				{
					return text2 switch
					{
						"ISO9797ALG3WITHISO7816-4PADDING" => new ISO9797Alg3Mac(new DesEngine(), new ISO7816d4Padding()), 
						"SKIPJACKMAC" => new CbcBlockCipherMac(new SkipjackEngine()), 
						"SKIPJACKMAC/CFB8" => new CfbBlockCipherMac(new SkipjackEngine()), 
						"IDEAMAC" => new CbcBlockCipherMac(new IdeaEngine()), 
						"IDEAMAC/CFB8" => new CfbBlockCipherMac(new IdeaEngine()), 
						"RC2MAC" => new CbcBlockCipherMac(new RC2Engine()), 
						"RC2MAC/CFB8" => new CfbBlockCipherMac(new RC2Engine()), 
						"RC5MAC" => new CbcBlockCipherMac(new RC532Engine()), 
						"RC5MAC/CFB8" => new CfbBlockCipherMac(new RC532Engine()), 
						"GOST28147MAC" => new Gost28147Mac(), 
						"VMPCMAC" => new VmpcMac(), 
						"SIPHASH-2-4" => new SipHash(), 
						_ => throw new SecurityUtilityException("Mac " + text2 + " not recognised."), 
					};
				}
				goto case "DESWITHISO9797";
			case "DESWITHISO9797":
				return new ISO9797Alg3Mac(new DesEngine());
			}
		}
		string algorithm2 = ((!Platform.StartsWith(text2, "HMAC-") && !Platform.StartsWith(text2, "HMAC/")) ? text2.Substring(4) : text2.Substring(5));
		return new HMac(DigestUtilities.GetDigest(algorithm2));
	}

	public static string GetAlgorithmName(DerObjectIdentifier oid)
	{
		return (string)algorithms[oid.Id];
	}

	public static byte[] CalculateMac(string algorithm, ICipherParameters cp, byte[] input)
	{
		IMac mac = GetMac(algorithm);
		mac.Init(cp);
		mac.BlockUpdate(input, 0, input.Length);
		return DoFinal(mac);
	}

	public static byte[] DoFinal(IMac mac)
	{
		byte[] array = new byte[mac.GetMacSize()];
		mac.DoFinal(array, 0);
		return array;
	}

	public static byte[] DoFinal(IMac mac, byte[] input)
	{
		mac.BlockUpdate(input, 0, input.Length);
		return DoFinal(mac);
	}
}
