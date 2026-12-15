using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Recreate.Scripts.Network.Utilities;

namespace AWSSignatureV4_S3_Sample.Signers;

public class AWS4SignerForQueryParameterAuth : AWS4SignerBase
{
	public string ComputeSignature(IDictionary<string, string> headers, string queryParameters, string bodyHash, string awsAccessKey, string awsSecretKey)
	{
		DateTime utcNow = DateTime.UtcNow;
		string text = utcNow.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
		if (!headers.ContainsKey("Host"))
		{
			string text2 = base.EndpointUri.Host;
			if (!base.EndpointUri.IsDefaultPort)
			{
				text2 = text2 + ":" + base.EndpointUri.Port;
			}
			headers.Add("Host", text2);
		}
		string text3 = utcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		string text4 = string.Format("{0}/{1}/{2}/{3}", text3, base.Region, base.Service, "aws4_request");
		string text5 = CanonicalizeHeaderNames(headers);
		string canonicalizedHeaders = CanonicalizeHeaders(headers);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(queryParameters))
		{
			dictionary = (from p in queryParameters.Split('&')
				select p.Split('=')).ToDictionary((string[] nameval) => nameval[0], (string[] nameval) => (nameval.Length > 1) ? nameval[1] : "");
		}
		dictionary.Add("X-Amz-Algorithm", HttpHelpers.UrlEncode(string.Format("{0}-{1}", "AWS4", "HMAC-SHA256")));
		dictionary.Add("X-Amz-Credential", HttpHelpers.UrlEncode($"{awsAccessKey}/{text4}"));
		dictionary.Add("X-Amz-SignedHeaders", HttpHelpers.UrlEncode(text5));
		dictionary.Add("X-Amz-Date", HttpHelpers.UrlEncode(text));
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
		string queryParameters2 = stringBuilder.ToString();
		string text6 = CanonicalizeRequest(base.EndpointUri, base.HttpMethod, queryParameters2, text5, canonicalizedHeaders, bodyHash);
		Console.WriteLine("\nCanonicalRequest:\n{0}", text6);
		byte[] data = AWS4SignerBase.CanonicalRequestHashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(text6));
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendFormat("{0}-{1}\n{2}\n{3}\n", "AWS4", "HMAC-SHA256", text, text4);
		stringBuilder2.Append(AWS4SignerBase.ToHexString(data, lowercase: true));
		Console.WriteLine("\nStringToSign:\n{0}", stringBuilder2);
		KeyedHashAlgorithm keyedHashAlgorithm = KeyedHashAlgorithm.Create("HMACSHA256");
		keyedHashAlgorithm.Key = DeriveSigningKey("HMACSHA256", awsSecretKey, base.Region, text3, base.Service);
		byte[] data2 = keyedHashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(stringBuilder2.ToString()));
		string text7 = AWS4SignerBase.ToHexString(data2, lowercase: true);
		Console.WriteLine("\nSignature:\n{0}", text7);
		StringBuilder stringBuilder3 = new StringBuilder();
		string[] array = new string[4] { "X-Amz-Algorithm", "X-Amz-Credential", "X-Amz-Date", "X-Amz-SignedHeaders" };
		string[] array2 = array;
		foreach (string text8 in array2)
		{
			if (stringBuilder3.Length > 0)
			{
				stringBuilder3.Append("&");
			}
			stringBuilder3.AppendFormat("{0}={1}", text8, dictionary[text8]);
		}
		stringBuilder3.AppendFormat("&{0}={1}", "X-Amz-Signature", text7);
		string text9 = stringBuilder3.ToString();
		Console.WriteLine("\nAuthorization:\n{0}", text9);
		return text9;
	}
}
