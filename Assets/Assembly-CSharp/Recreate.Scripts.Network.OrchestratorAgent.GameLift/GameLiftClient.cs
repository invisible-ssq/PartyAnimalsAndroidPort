using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using AWSSignatureV4_S3_Sample.Signers;
using Amazon;
using Amazon.GameLift.Model;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using Recreate.Scripts.Network.Utilities;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift;

public class GameLiftClient
{
	private string m_CognitoIdentityId;

	private string m_CognitoToken;

	private string m_CognitoProviderName;

	private string m_AwsAccessKeyId;

	private string m_AwsSecretAccessKey;

	private string m_AwsSessionToken;

	private DateTime m_AwsAccessInfoExpiration = DateTime.MinValue;

	private int m_AwsExpirationThreshold = 30;

	private Uri m_DefaultCognitoUri;

	public RegionEndpoint defaultRegion { get; }

	public GameLiftClient(string cognitoIdentityId, string cognitoToken, string cognitoIdentityPoolId, string cognitoProviderName, RegionEndpoint defaultRegion)
	{
		m_CognitoIdentityId = cognitoIdentityId;
		m_CognitoToken = cognitoToken;
		m_CognitoProviderName = cognitoProviderName;
		this.defaultRegion = defaultRegion;
		if (this.defaultRegion == RegionEndpoint.CNNorth1)
		{
			m_DefaultCognitoUri = new Uri("https://cognito-identity.cn-north-1.amazonaws.com.cn");
		}
		else
		{
			m_DefaultCognitoUri = new Uri($"https://cognito-identity.{this.defaultRegion.SystemName}.amazonaws.com");
		}
		RefreshCredential();
	}

	private bool IsCredentialExpired(DateTime dateTime)
	{
		if (dateTime == DateTime.MinValue)
		{
			return true;
		}
		if ((dateTime - DateTime.UtcNow).TotalSeconds < (double)m_AwsExpirationThreshold)
		{
			return true;
		}
		return false;
	}

	private void RefreshToken(Action<bool> callback = null)
	{
		AwsLambdaClient.singleton.RefreshCognito(defaultRegion, delegate(JObject response)
		{
			HandleRefreshedToken(response, callback);
		});
	}

	private void HandleRefreshedToken(JObject data, Action<bool> callback)
	{
		if (data == null || AwsLambdaResponseErrorChecker.HasError((string)data["code"]))
		{
			Debug.LogWarningFormat("GameLiftClient.HandleRefreshedToken: error = {0}", data);
			callback?.Invoke(obj: false);
			return;
		}
		m_CognitoIdentityId = (string)data["cognitoId"];
		m_CognitoToken = (string)data["cognitoToken"];
		Debug.LogFormat("GameLiftClient.HandleRefreshedToken: id = {0}, token = {1}", m_CognitoIdentityId, m_CognitoToken);
		RefreshCredential(callback);
	}

	private void RefreshCredential(Action<bool> callback = null)
	{
		string action = "AWSCognitoIdentityService.GetCredentialsForIdentity";
		JObject jObject = new JObject();
		jObject.Add("IdentityId", m_CognitoIdentityId);
		JObject jObject2 = new JObject();
		jObject2.Add(m_CognitoProviderName, m_CognitoToken);
		jObject.Add("Logins", jObject2);
		string text = jObject.ToString();
		Debug.Log("RefreshCredential: body = " + text);
		Dictionary<string, string> headers = new Dictionary<string, string>
		{
			{
				"Content-Length",
				Encoding.UTF8.GetByteCount(text).ToString()
			},
			{ "Content-Type", "application/x-amz-json-1.1;charset=utf-8" },
			{ "X-Amz-Target", action }
		};
		new BestHttpRequestForAwsTask(m_DefaultCognitoUri, headers, text, delegate(string s)
		{
			Debug.LogFormat("{0} received response: {1}", action, s ?? "null");
			if (s == null)
			{
				callback?.Invoke(obj: false);
			}
			else
			{
				JObject jObject3 = (JObject)JsonConvert.DeserializeObject(s);
				JObject jObject4 = (JObject)jObject3["Credentials"];
				m_AwsSecretAccessKey = (string)jObject4["SecretKey"];
				m_AwsAccessKeyId = (string)jObject4["AccessKeyId"];
				m_AwsSessionToken = (string)jObject4["SessionToken"];
				long second = (long)jObject4["Expiration"];
				m_AwsAccessInfoExpiration = DataHelpers.ConvertAwsDateToDateTime(second);
				callback?.Invoke(obj: true);
			}
		}).Execute();
	}

	private void SendToAws<T1, T2>(T1 request, string action, RegionEndpoint tempRegion, Action<T2> callback) where T1 : class where T2 : class
	{
		if (IsCredentialExpired(m_AwsAccessInfoExpiration))
		{
			RefreshToken(delegate(bool success)
			{
				if (success)
				{
					ContinueSendToAws(request, action, tempRegion, callback);
				}
				else
				{
					Debug.LogErrorFormat("GameLiftClient: refresh token error!");
					callback?.Invoke(null);
				}
			});
		}
		else
		{
			ContinueSendToAws(request, action, tempRegion, callback);
		}
	}

	private void ContinueSendToAws<T1, T2>(T1 request, string action, RegionEndpoint tempRegion, Action<T2> callback) where T1 : class where T2 : class
	{
		string text = (request as string) ?? JsonConvert.SerializeObject(request, Formatting.None, new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		});
		Debug.Log("SendToAWs: action = " + action + ", body = " + text);
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{
				"Content-Length",
				Encoding.UTF8.GetByteCount(text).ToString()
			},
			{ "Content-Type", "application/x-amz-json-1.1;charset=utf-8" },
			{ "X-Amz-Target", action },
			{ "X-Amz-Security-Token", m_AwsSessionToken }
		};
		byte[] ba = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(text));
		RegionEndpoint region = ((tempRegion == null) ? defaultRegion : tempRegion);
		AWS4SignerForPOST signerForGameLift = GetSignerForGameLift(region);
		string value = signerForGameLift.ComputeSignature(dictionary, "", HexStringHelper.ByteArrayToHexStr(ba), m_AwsAccessKeyId, m_AwsSecretAccessKey);
		dictionary.Add("Authorization", value);
		if (action == "GameLift.SearchGameSessions")
		{
			new BestHttpRequestTask(GetGameliftUriForRegion(region), dictionary, text, delegate(string s)
			{
				Debug.LogFormat("{0} received response: {1}", action, s ?? "null");
				if (s == null)
				{
					callback(null);
				}
				else if (typeof(T2) == typeof(string))
				{
					callback(s as T2);
				}
				else
				{
					T2 obj2 = JsonConvert.DeserializeObject<T2>(s, new JsonConverter[1]
					{
						new UnixDateTimeConverter()
					});
					callback(obj2);
				}
			}).Execute();
			return;
		}
		new BestHttpRequestForAwsTask(GetGameliftUriForRegion(region), dictionary, text, delegate(string s)
		{
			Debug.LogFormat("{0} received response: {1}", action, s ?? "null");
			if (s == null)
			{
				callback(null);
			}
			else if (typeof(T2) == typeof(string))
			{
				callback(s as T2);
			}
			else
			{
				T2 obj = JsonConvert.DeserializeObject<T2>(s, new JsonConverter[1]
				{
					new UnixDateTimeConverter()
				});
				callback(obj);
			}
		}).Execute();
	}

	private AWS4SignerForPOST GetSignerForGameLift(RegionEndpoint region)
	{
		return new AWS4SignerForPOST
		{
			EndpointUri = GetGameliftUriForRegion(region),
			HttpMethod = "POST",
			Service = "gamelift",
			Region = region.SystemName
		};
	}

	private Uri GetGameliftUriForRegion(RegionEndpoint region)
	{
		if (region == RegionEndpoint.CNNorth1)
		{
			return new Uri($"https://gamelift.{region.SystemName}.amazonaws.com.cn");
		}
		return new Uri($"https://gamelift.{region.SystemName}.amazonaws.com");
	}

	public void StartMatchmaking(JObject request, Action<JObject> callback)
	{
		SendToAws(request, "GameLift.StartMatchmaking", null, callback);
	}

	public void DescribeMatchmaking(JObject request, Action<JObject> callback)
	{
		SendToAws(request, "GameLift.DescribeMatchmaking", null, callback);
	}

	public void StopMatchmaking(JObject request, Action<JObject> callback)
	{
		SendToAws(request, "GameLift.StopMatchmaking", null, callback);
	}

	public void SearchGameSessions(JObject request, RegionEndpoint tempRegion, Action<JObject> callback)
	{
		SendToAws(request, "GameLift.SearchGameSessions", tempRegion, callback);
	}

	public void DescribeGameSessionDetails(DescribeGameSessionDetailsRequest request, Action<DescribeGameSessionDetailsResponse> callback)
	{
		SendToAws(request, "GameLift.DescribeGameSessionDetails", null, callback);
	}

	public void DescribeGameSessions(JObject request, Action<JObject> callback)
	{
		SendToAws(request, "GameLift.DescribeGameSessions", GameLiftUtility.GetRegionEndpointFromGameSessionId((string)request["GameSessionId"]), callback);
	}

	public void DescribeGameSessionPlacement(JObject request, Action<JObject> callback)
	{
		SendToAws(request, "GameLift.DescribeGameSessionPlacement", null, callback);
	}

	public void StopGameSessionPlacement(JObject request, Action<JObject> callback)
	{
		SendToAws(request, "GameLift.StopGameSessionPlacement", null, callback);
	}
}
