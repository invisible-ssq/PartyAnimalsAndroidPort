using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AWSSignatureV4_S3_Sample.Signers;

public class AWS4SignerForChunkedUpload : AWS4SignerBase
{
	public const string STREAMING_BODY_SHA256 = "STREAMING-AWS4-HMAC-SHA256-PAYLOAD";

	private static readonly string CLRF = "\r\n";

	private static readonly string CHUNK_STRING_TO_SIGN_PREFIX = "AWS4-HMAC-SHA256-PAYLOAD";

	private static readonly string CHUNK_SIGNATURE_HEADER = ";chunk-signature=";

	private static readonly int SIGNATURE_LENGTH = 64;

	private static byte[] FINAL_CHUNK = new byte[0];

	public string LastComputedSignature { get; private set; }

	public string DateTimeStamp { get; private set; }

	public string Scope { get; private set; }

	private byte[] SigningKey { get; set; }

	public string ComputeSignature(IDictionary<string, string> headers, string queryParameters, string bodyHash, string awsAccessKey, string awsSecretKey)
	{
		DateTime utcNow = DateTime.UtcNow;
		DateTimeStamp = utcNow.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
		headers.Add("X-Amz-Date", DateTimeStamp);
		string text = base.EndpointUri.Host;
		if (!base.EndpointUri.IsDefaultPort)
		{
			text = text + ":" + base.EndpointUri.Port;
		}
		headers.Add("Host", text);
		string text2 = CanonicalizeHeaderNames(headers);
		string canonicalizedHeaders = CanonicalizeHeaders(headers);
		string queryParameters2 = string.Empty;
		if (!string.IsNullOrEmpty(queryParameters))
		{
			Dictionary<string, string> dictionary = (from p in queryParameters.Split('&')
				select p.Split('=')).ToDictionary((string[] nameval) => nameval[0], (string[] nameval) => (nameval.Length > 1) ? nameval[1] : "");
			StringBuilder stringBuilder = new StringBuilder();
			List<string> list = new List<string>(dictionary.Keys);
			list.Sort(StringComparer.Ordinal);
			foreach (string item in list)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.AppendFormat("{0}={1}", item, dictionary[item]);
			}
			queryParameters2 = stringBuilder.ToString();
		}
		string text3 = CanonicalizeRequest(base.EndpointUri, base.HttpMethod, queryParameters2, text2, canonicalizedHeaders, bodyHash);
		Console.WriteLine("\nCanonicalRequest:\n{0}", text3);
		byte[] data = AWS4SignerBase.CanonicalRequestHashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(text3));
		StringBuilder stringBuilder2 = new StringBuilder();
		string text4 = utcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		Scope = string.Format("{0}/{1}/{2}/{3}", text4, base.Region, base.Service, "aws4_request");
		stringBuilder2.AppendFormat("{0}-{1}\n{2}\n{3}\n", "AWS4", "HMAC-SHA256", DateTimeStamp, Scope);
		stringBuilder2.Append(AWS4SignerBase.ToHexString(data, lowercase: true));
		Console.WriteLine("\nStringToSign:\n{0}", stringBuilder2);
		SigningKey = DeriveSigningKey("HMACSHA256", awsSecretKey, base.Region, text4, base.Service);
		KeyedHashAlgorithm keyedHashAlgorithm = KeyedHashAlgorithm.Create("HMACSHA256");
		keyedHashAlgorithm.Key = SigningKey;
		byte[] data2 = keyedHashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(stringBuilder2.ToString()));
		string text5 = AWS4SignerBase.ToHexString(data2, lowercase: true);
		Console.WriteLine("\nSignature:\n{0}", text5);
		LastComputedSignature = text5;
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendFormat("{0}-{1} ", "AWS4", "HMAC-SHA256");
		stringBuilder3.AppendFormat("Credential={0}/{1}, ", awsAccessKey, Scope);
		stringBuilder3.AppendFormat("SignedHeaders={0}, ", text2);
		stringBuilder3.AppendFormat("Signature={0}", text5);
		string text6 = stringBuilder3.ToString();
		Console.WriteLine("\nAuthorization:\n{0}", text6);
		return text6;
	}

	public long CalculateChunkedContentLength(long originalLength, long chunkSize)
	{
		if (originalLength <= 0)
		{
			throw new ArgumentOutOfRangeException("originalLength");
		}
		if (chunkSize <= 0)
		{
			throw new ArgumentOutOfRangeException("chunkSize");
		}
		long num = originalLength / chunkSize;
		long num2 = originalLength % chunkSize;
		long num3 = num * CalculateChunkHeaderLength(chunkSize) + ((num2 > 0) ? CalculateChunkHeaderLength(num2) : 0) + CalculateChunkHeaderLength(0L);
		Console.WriteLine("\nComputed chunked content length for original length {0} bytes, chunk size {1}KB is {2} bytes", originalLength, chunkSize / 1024, num3);
		return num3;
	}

	private static long CalculateChunkHeaderLength(long chunkSize)
	{
		return chunkSize.ToString("X").Length + CHUNK_SIGNATURE_HEADER.Length + SIGNATURE_LENGTH + CLRF.Length + chunkSize + CLRF.Length;
	}

	public byte[] ConstructSignedChunk(long userDataLen, byte[] userData)
	{
		byte[] array;
		if (userDataLen == 0)
		{
			array = FINAL_CHUNK;
		}
		else if (userDataLen < userData.Length)
		{
			array = new byte[userDataLen];
			Array.Copy(userData, 0L, array, 0L, userDataLen);
		}
		else
		{
			array = userData;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(array.Length.ToString("X"));
		string text = CHUNK_STRING_TO_SIGN_PREFIX + "\n" + DateTimeStamp + "\n" + Scope + "\n" + LastComputedSignature + "\n" + AWS4SignerBase.ToHexString(AWS4SignerBase.CanonicalRequestHashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes("")), lowercase: true) + "\n" + AWS4SignerBase.ToHexString(AWS4SignerBase.CanonicalRequestHashAlgorithm.ComputeHash(array), lowercase: true);
		Console.WriteLine("\nChunkStringToSign:\n{0}", text);
		string text2 = AWS4SignerBase.ToHexString(ComputeKeyedHash("HMACSHA256", SigningKey, Encoding.UTF8.GetBytes(text)), lowercase: true);
		Console.WriteLine("\nChunkSignature:\n{0}", text2);
		LastComputedSignature = text2;
		stringBuilder.Append(CHUNK_SIGNATURE_HEADER + text2);
		stringBuilder.Append(CLRF);
		Console.WriteLine("\nChunkHeader:\n{0}", stringBuilder);
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			byte[] bytes2 = Encoding.UTF8.GetBytes(CLRF);
			byte[] array2 = new byte[bytes.Length + array.Length + bytes2.Length];
			Array.Copy(bytes, 0, array2, 0, bytes.Length);
			Array.Copy(array, 0, array2, bytes.Length, array.Length);
			Array.Copy(bytes2, 0, array2, bytes.Length + array.Length, bytes2.Length);
			return array2;
		}
		catch (Exception ex)
		{
			throw new Exception("Unable to sign the chunked data. " + ex.Message, ex);
		}
	}
}
