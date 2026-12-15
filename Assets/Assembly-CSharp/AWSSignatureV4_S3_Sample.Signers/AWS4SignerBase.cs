using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Recreate.Scripts.Network.Utilities;

namespace AWSSignatureV4_S3_Sample.Signers;

public abstract class AWS4SignerBase
{
	public const string EMPTY_BODY_SHA256 = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

	public const string SCHEME = "AWS4";

	public const string ALGORITHM = "HMAC-SHA256";

	public const string TERMINATOR = "aws4_request";

	public const string ISO8601BasicFormat = "yyyyMMddTHHmmssZ";

	public const string DateStringFormat = "yyyyMMdd";

	public const string X_Amz_Algorithm = "X-Amz-Algorithm";

	public const string X_Amz_Credential = "X-Amz-Credential";

	public const string X_Amz_SignedHeaders = "X-Amz-SignedHeaders";

	public const string X_Amz_Date = "X-Amz-Date";

	public const string X_Amz_Signature = "X-Amz-Signature";

	public const string X_Amz_Expires = "X-Amz-Expires";

	public const string X_Amz_Content_SHA256 = "X-Amz-Content-SHA256";

	public const string X_Amz_Decoded_Content_Length = "X-Amz-Decoded-Content-Length";

	public const string X_Amz_Meta_UUID = "X-Amz-Meta-UUID";

	public const string HMACSHA256 = "HMACSHA256";

	protected static readonly Regex CompressWhitespaceRegex = new Regex("\\s+");

	public static HashAlgorithm CanonicalRequestHashAlgorithm = HashAlgorithm.Create("SHA-256");

	public Uri EndpointUri { get; set; }

	public string HttpMethod { get; set; }

	public string Service { get; set; }

	public string Region { get; set; }

	protected string CanonicalizeHeaderNames(IDictionary<string, string> headers)
	{
		List<string> list = new List<string>(headers.Keys);
		list.Sort(StringComparer.OrdinalIgnoreCase);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item in list)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(item.ToLower());
		}
		return stringBuilder.ToString();
	}

	protected virtual string CanonicalizeHeaders(IDictionary<string, string> headers)
	{
		if (headers == null || headers.Count == 0)
		{
			return string.Empty;
		}
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		foreach (string key in headers.Keys)
		{
			sortedDictionary.Add(key.ToLower(), headers[key]);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key2 in sortedDictionary.Keys)
		{
			string text = CompressWhitespaceRegex.Replace(sortedDictionary[key2], " ");
			stringBuilder.AppendFormat("{0}:{1}\n", key2, text.Trim());
		}
		return stringBuilder.ToString();
	}

	protected string CanonicalizeRequest(Uri endpointUri, string httpMethod, string queryParameters, string canonicalizedHeaderNames, string canonicalizedHeaders, string bodyHash)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}\n", httpMethod);
		stringBuilder.AppendFormat("{0}\n", CanonicalResourcePath(endpointUri));
		stringBuilder.AppendFormat("{0}\n", queryParameters);
		stringBuilder.AppendFormat("{0}\n", canonicalizedHeaders);
		stringBuilder.AppendFormat("{0}\n", canonicalizedHeaderNames);
		stringBuilder.Append(bodyHash);
		return stringBuilder.ToString();
	}

	protected string CanonicalResourcePath(Uri endpointUri)
	{
		if (string.IsNullOrEmpty(endpointUri.AbsolutePath))
		{
			return "/";
		}
		return HttpHelpers.UrlEncode(endpointUri.AbsolutePath, isPath: true);
	}

	protected byte[] DeriveSigningKey(string algorithm, string awsSecretAccessKey, string region, string date, string service)
	{
		char[] array = null;
		array = ("AWS4" + awsSecretAccessKey).ToCharArray();
		byte[] key = ComputeKeyedHash(algorithm, Encoding.UTF8.GetBytes(array), Encoding.UTF8.GetBytes(date));
		byte[] key2 = ComputeKeyedHash(algorithm, key, Encoding.UTF8.GetBytes(region));
		byte[] key3 = ComputeKeyedHash(algorithm, key2, Encoding.UTF8.GetBytes(service));
		return ComputeKeyedHash(algorithm, key3, Encoding.UTF8.GetBytes("aws4_request"));
	}

	protected byte[] ComputeKeyedHash(string algorithm, byte[] key, byte[] data)
	{
		KeyedHashAlgorithm keyedHashAlgorithm = KeyedHashAlgorithm.Create(algorithm);
		keyedHashAlgorithm.Key = key;
		return keyedHashAlgorithm.ComputeHash(data);
	}

	public static string ToHexString(byte[] data, bool lowercase)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			stringBuilder.Append(data[i].ToString(lowercase ? "x2" : "X2"));
		}
		return stringBuilder.ToString();
	}
}
