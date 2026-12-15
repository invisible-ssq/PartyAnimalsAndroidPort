using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AWSSignatureV4_S3_Sample.Signers;

public class AWS4SignerForAuthorizationHeader : AWS4SignerBase
{
	public string ComputeSignature(IDictionary<string, string> headers, string queryParameters, string bodyHash, string awsAccessKey, string awsSecretKey)
	{
		DateTime utcNow = DateTime.UtcNow;
		string text = utcNow.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
		headers.Add("X-Amz-Date", text);
		string text2 = base.EndpointUri.Host;
		if (!base.EndpointUri.IsDefaultPort)
		{
			text2 = text2 + ":" + base.EndpointUri.Port;
		}
		headers.Add("Host", text2);
		string text3 = CanonicalizeHeaderNames(headers);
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
		string text4 = CanonicalizeRequest(base.EndpointUri, base.HttpMethod, queryParameters2, text3, canonicalizedHeaders, bodyHash);
		Console.WriteLine("\nCanonicalRequest:\n{0}", text4);
		byte[] data = AWS4SignerBase.CanonicalRequestHashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(text4));
		StringBuilder stringBuilder2 = new StringBuilder();
		string text5 = utcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		string text6 = string.Format("{0}/{1}/{2}/{3}", text5, base.Region, base.Service, "aws4_request");
		stringBuilder2.AppendFormat("{0}-{1}\n{2}\n{3}\n", "AWS4", "HMAC-SHA256", text, text6);
		stringBuilder2.Append(AWS4SignerBase.ToHexString(data, lowercase: true));
		Console.WriteLine("\nStringToSign:\n{0}", stringBuilder2);
		KeyedHashAlgorithm keyedHashAlgorithm = KeyedHashAlgorithm.Create("HMACSHA256");
		keyedHashAlgorithm.Key = DeriveSigningKey("HMACSHA256", awsSecretKey, base.Region, text5, base.Service);
		byte[] data2 = keyedHashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(stringBuilder2.ToString()));
		string arg = AWS4SignerBase.ToHexString(data2, lowercase: true);
		Console.WriteLine("\nSignature:\n{0}", arg);
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendFormat("{0}-{1} ", "AWS4", "HMAC-SHA256");
		stringBuilder3.AppendFormat("Credential={0}/{1}, ", awsAccessKey, text6);
		stringBuilder3.AppendFormat("SignedHeaders={0}, ", text3);
		stringBuilder3.AppendFormat("Signature={0}", arg);
		string text7 = stringBuilder3.ToString();
		Console.WriteLine("\nAuthorization:\n{0}", text7);
		return text7;
	}
}
