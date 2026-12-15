using System;
using System.Text;
using Amazon;
using Amazon.Lambda;
using Amazon.Lambda.Model;
using Amazon.Runtime;
using Network.OrchestratorAgent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.OrchestratorAgent;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;
using UnityEngine;

namespace Assets.Recreate.Scripts.Network.OrchestratorAgent.Lambda;

internal class AwsLambdaClientForServer
{
	protected static AwsLambdaClientForServer s_Singleton;

	private AmazonLambdaClient m_Client;

	private string m_AccessKeyId;

	private string m_SecretAccessKey;

	private string m_SessionToken;

	private string m_FunctionName;

	public static AwsLambdaClientForServer singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				s_Singleton = new AwsLambdaClientForServer();
			}
			return s_Singleton;
		}
	}

	public AwsLambdaClientForServer()
	{
		AWSConfigs.HttpClient = AWSConfigs.HttpClientOption.UnityWebRequest;
	}

	private void CheckCredentials()
	{
		if (m_AccessKeyId != AutoCreateSingleton<AwsCredentialManager>.singleton.credentialId || m_SecretAccessKey != AutoCreateSingleton<AwsCredentialManager>.singleton.credentialKey || m_SessionToken != AutoCreateSingleton<AwsCredentialManager>.singleton.credentialToken)
		{
			m_AccessKeyId = AutoCreateSingleton<AwsCredentialManager>.singleton.credentialId;
			m_SecretAccessKey = AutoCreateSingleton<AwsCredentialManager>.singleton.credentialKey;
			m_SessionToken = AutoCreateSingleton<AwsCredentialManager>.singleton.credentialToken;
			Debug.LogFormat("CheckCredentials: updated, {0}, {1}, {2}", m_AccessKeyId, m_SecretAccessKey, m_SessionToken);
			RegionEndpoint lambdaFunctionRegionEndpoint = GetLambdaFunctionRegionEndpoint(ServerAgent.region);
			StaticGameInfo.Stage stage = ServerAgent.stage;
			m_FunctionName = GetLambdaFunctionNameByRegionAndStage(lambdaFunctionRegionEndpoint, stage);
			m_Client = new AmazonLambdaClient(m_AccessKeyId, m_SecretAccessKey, m_SessionToken, lambdaFunctionRegionEndpoint);
		}
	}

	public void StartGameSessionPlacement(JObject requestBody, Action<JObject> callback)
	{
		requestBody["Operation"] = "Server_StartGameSessionPlacement";
		Request(requestBody, callback);
	}

	public void DescribeGameSessionPlacement(string placementId, Action<JObject> callback)
	{
		JObject requestData = new JObject
		{
			["Operation"] = "Server_DescribeGameSessionPlacement",
			["PlacementId"] = placementId
		};
		Request(requestData, callback);
	}

	public void UpdateGameSessionPlacement(string placementId, string gameSessionId, string ip, int port, Action<bool> callback)
	{
		JObject requestData = new JObject
		{
			["Operation"] = "Server_UpdateGameSessionPlacement",
			["PlacementId"] = placementId,
			["GameSessionId"] = gameSessionId,
			["Ip"] = ip,
			["Port"] = port
		};
		Request(requestData, callback);
	}

	public void UpdateGameSession(HeoGameProperty property, Action<bool> callback)
	{
		JObject jObject = property.ToJObject();
		jObject["Operation"] = "Server_UpdateGameSession";
		Request(jObject, callback);
	}

	public void ClearGameSession(string gameSessionId, Action<bool> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "Server_ClearGameSession";
		jObject["GameSessionId"] = gameSessionId;
		Request(jObject, callback);
	}

	public void UpdatePlayerSession(string playerId, string playerSessionId, string gameSessionId, string ip, int port, Action<bool> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "Server_UpdatePlayerSession";
		jObject["PlayerId"] = playerId;
		jObject["PlayerSessionId"] = playerSessionId;
		jObject["GameSessionId"] = gameSessionId;
		jObject["Ip"] = ip;
		jObject["Port"] = port;
		Request(jObject, callback);
	}

	public void ClearPlayerSession(string playerId, Action<bool> callback)
	{
		JObject requestData = new JObject
		{
			["Operation"] = "Server_ClearPlayerSession",
			["PlayerId"] = playerId
		};
		Request(requestData, callback);
	}

	private void Request(JObject requestData, Action<bool> callback)
	{
		CheckCredentials();
		JObject jObject = new JObject();
		JObject value = new JObject { ["principalId"] = "server" };
		jObject["authorizer"] = value;
		JObject jObject2 = new JObject
		{
			["body"] = requestData.ToString(),
			["requestContext"] = jObject
		};
		Debug.LogFormat("AwsLambdaClientForServer.Request: payload = {0}", jObject2);
		InvokeRequest request = new InvokeRequest
		{
			FunctionName = m_FunctionName,
			Payload = jObject2.ToString(),
			InvocationType = InvocationType.RequestResponse
		};
		m_Client.InvokeAsync(request, delegate(AmazonServiceResult<InvokeRequest, InvokeResponse> result)
		{
			if (result.Exception == null)
			{
				string @string = Encoding.UTF8.GetString(result.Response.Payload.ToArray());
				JObject jObject3 = (JObject)JsonConvert.DeserializeObject(@string);
				Debug.LogFormat("Request: {0}", jObject3);
				if (jObject3["statusCode"] != null && (int)jObject3["statusCode"] == 200)
				{
					JObject jObject4 = (JObject)JsonConvert.DeserializeObject((string)jObject3["body"]);
					if (jObject4["code"] != null && (string)jObject4["code"] == "0")
					{
						callback?.Invoke(obj: true);
					}
					else
					{
						callback?.Invoke(obj: false);
					}
				}
				else
				{
					callback?.Invoke(obj: false);
				}
			}
			else
			{
				Debug.LogErrorFormat("Request: exception = {0}", result.Exception);
				callback?.Invoke(obj: false);
			}
		});
	}

	private void Request(JObject requestData, Action<JObject> callback)
	{
		CheckCredentials();
		JObject jObject = new JObject();
		JObject value = new JObject { ["principalId"] = "server" };
		jObject["authorizer"] = value;
		JObject jObject2 = new JObject
		{
			["body"] = requestData.ToString(),
			["requestContext"] = jObject
		};
		Debug.LogFormat("AwsLambdaClientForServer.Request: payload = {0}", jObject2);
		InvokeRequest request = new InvokeRequest
		{
			FunctionName = m_FunctionName,
			Payload = jObject2.ToString(),
			InvocationType = InvocationType.RequestResponse
		};
		m_Client.InvokeAsync(request, delegate(AmazonServiceResult<InvokeRequest, InvokeResponse> result)
		{
			if (result.Exception == null)
			{
				string @string = Encoding.UTF8.GetString(result.Response.Payload.ToArray());
				JObject jObject3 = (JObject)JsonConvert.DeserializeObject(@string);
				Debug.LogFormat("Request: response = {0}", jObject3);
				if (jObject3["statusCode"] != null && (int)jObject3["statusCode"] == 200)
				{
					JObject obj = (JObject)JsonConvert.DeserializeObject((string)jObject3["body"]);
					callback?.Invoke(obj);
				}
				else
				{
					callback?.Invoke(null);
				}
			}
			else
			{
				Debug.LogErrorFormat("Request: exception = {0}", result.Exception);
				callback?.Invoke(null);
			}
		});
	}

	private RegionEndpoint GetLambdaFunctionRegionEndpoint(RegionEndpoint endpoint)
	{
		if (endpoint == RegionEndpoint.CNNorth1)
		{
			return RegionEndpoint.CNNorth1;
		}
		if (endpoint == RegionEndpoint.CNNorthWest1)
		{
			return RegionEndpoint.CNNorth1;
		}
		if (endpoint == RegionEndpoint.USEast2 || endpoint == RegionEndpoint.USEast1 || endpoint == RegionEndpoint.USWest1 || endpoint == RegionEndpoint.USWest2 || endpoint == RegionEndpoint.CACentral1)
		{
			return RegionEndpoint.USEast1;
		}
		if (endpoint == RegionEndpoint.APSouth1 || endpoint == RegionEndpoint.APNortheast2 || endpoint == RegionEndpoint.APSoutheast1 || endpoint == RegionEndpoint.APSoutheast2 || endpoint == RegionEndpoint.APNortheast1)
		{
			return RegionEndpoint.USEast1;
		}
		if (endpoint == RegionEndpoint.EUCentral1 || endpoint == RegionEndpoint.EUWest1 || endpoint == RegionEndpoint.EUWest2)
		{
			return RegionEndpoint.USEast1;
		}
		if (endpoint == RegionEndpoint.SAEast1)
		{
			return RegionEndpoint.USEast1;
		}
		Debug.LogErrorFormat("GetLambdaFunctionRegionEndpoint: bad RegionEndpoint = {0}", endpoint);
		return RegionEndpoint.USEast1;
	}

	private string GetLambdaFunctionNameByRegionAndStage(RegionEndpoint endpoint, StaticGameInfo.Stage stage)
	{
		switch (stage)
		{
		case StaticGameInfo.Stage.Dev:
			if (ServerAgent.region == RegionEndpoint.CNNorth1)
			{
				return "heo-dev-cn-ServerLogicFunction-L79X2ZRO2YOR";
			}
			return "heo-test-us-ServerLogicFunction-6ZWVFKI8M0FE";
		case StaticGameInfo.Stage.Test:
			if (ServerAgent.region == RegionEndpoint.CNNorth1)
			{
				return "heo-test-cn-ServerLogicFunction-IGKVI72UVMBZ";
			}
			return "heo-test-us-ServerLogicFunction-6ZWVFKI8M0FE";
		default:
			if (ServerAgent.region == RegionEndpoint.CNNorth1)
			{
				return "heo-prod-cn-ServerLogicFunction-5TJ1OLHJIBEX";
			}
			return "heo-prod-us-ServerLogicFunction-UBF04BEKPG8R";
		}
	}
}
