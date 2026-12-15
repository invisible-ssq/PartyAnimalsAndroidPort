using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

public class AwsCredentialManager : AutoCreateSingleton<AwsCredentialManager>
{
	private static int s_RefreshInterval = 28800;

	private readonly GetAwsCredentialTask m_Task;

	public string credentialId { get; private set; }

	public string credentialKey { get; private set; }

	public string credentialToken { get; private set; }

	public AwsCredentialManager()
	{
		m_Task = new GetAwsCredentialTask(OnNewCredential);
	}

	public void StartRefreshCredential()
	{
		RefreshCredential();
	}

	private void RefreshCredential()
	{
		m_Task.Execute(s_RefreshInterval);
	}

	private void OnNewCredential(string s)
	{
		Debug.LogFormat("[AwsCredentialManager](OnNewCredential) s = {0}", s);
		if (s == null)
		{
			Debug.LogErrorFormat("Failed to refresh AWS Credential, exit now");
			ServerAgent.singleton.EndServer();
			return;
		}
		JObject jObject = (JObject)JsonConvert.DeserializeObject(s);
		JObject jObject2 = (JObject)jObject["Credentials"];
		credentialKey = (string)jObject2["SecretAccessKey"];
		credentialToken = (string)jObject2["SessionToken"];
		credentialId = (string)jObject2["AccessKeyId"];
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(RefreshCredential, (float)s_RefreshInterval * 0.9f);
	}
}
