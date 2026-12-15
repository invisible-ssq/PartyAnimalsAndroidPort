using System;
using System.Collections;
using BestHTTP.Futures;
using BestHTTP.SignalRCore;
using BestHTTP.SignalRCore.Encoders;
using BestHTTP.SignalRCore.Messages;
using UnityEngine;

namespace BestHTTP.Examples;

public sealed class UploadHubSample : MonoBehaviour
{
	private readonly Uri URI = new Uri(GUIHelper.BaseURL + "/uploading");

	public HubConnection hub;

	private Vector2 scrollPos;

	public string uiText;

	private const float YieldWaitTime = 0.1f;

	private void Start()
	{
		HubOptions hubOptions = new HubOptions();
		hubOptions.SkipNegotiation = true;
		hub = new HubConnection(URI, new JsonProtocol(new LitJsonEncoder()), hubOptions);
		hub.OnConnected += Hub_OnConnected;
		hub.OnError += Hub_OnError;
		hub.OnClosed += Hub_OnClosed;
		hub.OnMessage += Hub_OnMessage;
		hub.OnRedirected += Hub_Redirected;
		hub.StartConnect();
		uiText = "StartConnect called\n";
	}

	private void OnDestroy()
	{
		if (hub != null)
		{
			hub.StartClose();
		}
	}

	private void OnGUI()
	{
		GUIHelper.DrawArea(GUIHelper.ClientArea, drawHeader: true, delegate
		{
			scrollPos = GUILayout.BeginScrollView(scrollPos, false, false);
			GUILayout.BeginVertical();
			GUILayout.Label(uiText);
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
		});
	}

	private void Hub_Redirected(HubConnection hub, Uri oldUri, Uri newUri)
	{
		uiText += $"Hub connection redirected to '<color=green>{hub.Uri}</color>'!\n";
	}

	private void Hub_OnConnected(HubConnection hub)
	{
		uiText += "Hub Connected\n";
		StartCoroutine(UploadWord());
	}

	private IEnumerator UploadWord()
	{
		uiText += "\n<color=green>UploadWord</color>:\n";
		UploadItemController<string> controller = hub.Upload<string, string>("UploadWord");
		controller.OnComplete(delegate(IFuture<string> result)
		{
			uiText += $"-UploadWord completed, result: '<color=yellow>{result.value}</color>'\n";
			StartCoroutine(ScoreTracker());
		});
		yield return new WaitForSeconds(0.1f);
		controller.Upload("Hello ");
		uiText += "-'<color=green>Hello </color>' uploaded!\n";
		yield return new WaitForSeconds(0.1f);
		controller.Upload("World");
		uiText += "-'<color=green>World</color>' uploaded!\n";
		yield return new WaitForSeconds(0.1f);
		controller.Upload("!!");
		uiText += "-'<color=green>!!</color>' uploaded!\n";
		yield return new WaitForSeconds(0.1f);
		controller.Finish();
		uiText += "-Sent upload finished message.\n";
		yield return new WaitForSeconds(0.1f);
	}

	private IEnumerator ScoreTracker()
	{
		uiText += "\n<color=green>ScoreTracker</color>:\n";
		UploadItemController<string> controller = hub.UploadStream<string, int, int>("ScoreTracker");
		controller.OnComplete(delegate(IFuture<string> result)
		{
			uiText += $"-ScoreTracker completed, result: '<color=yellow>{result.value}</color>'\n";
			StartCoroutine(ScoreTrackerWithParameterChannels());
		});
		for (int i = 0; i < 5; i++)
		{
			yield return new WaitForSeconds(0.1f);
			int p1 = UnityEngine.Random.Range(0, 10);
			int p2 = UnityEngine.Random.Range(0, 10);
			controller.Upload(p1, p2);
			uiText += $"-Score({i + 1}/{5}) uploaded! p1's score: <color=green>{p1}</color> p2's score: <color=green>{p2}</color>\n";
		}
		yield return new WaitForSeconds(0.1f);
		controller.Finish();
		uiText += "-Sent upload finished message.\n";
		yield return new WaitForSeconds(0.1f);
	}

	private IEnumerator ScoreTrackerWithParameterChannels()
	{
		uiText += "\n<color=green>ScoreTracker using upload channels</color>:\n";
		using (UploadItemController<string> controller = hub.UploadStream<string, int, int>("ScoreTracker"))
		{
			controller.OnComplete(delegate(IFuture<string> result)
			{
				uiText += $"-ScoreTracker completed, result: '<color=yellow>{result.value}</color>'\n";
				StartCoroutine(StreamEcho());
			});
			using (UploadChannel<string, int> player1param = controller.GetUploadChannel<int>(0))
			{
				for (int j = 0; j < 5; j++)
				{
					yield return new WaitForSeconds(0.1f);
					int score2 = UnityEngine.Random.Range(0, 10);
					player1param.Upload(score2);
					uiText += $"-Player 1's score({j + 1}/{5}) uploaded! Score: <color=green>{score2}</color>\n";
				}
			}
			uiText += "\n";
			using (UploadChannel<string, int> player2param = controller.GetUploadChannel<int>(1))
			{
				for (int i = 0; i < 5; i++)
				{
					yield return new WaitForSeconds(0.1f);
					int score = UnityEngine.Random.Range(0, 10);
					player2param.Upload(score);
					uiText += $"-Player 2's score({i + 1}/{5}) uploaded! Score: <color=green>{score}</color>\n";
				}
			}
			uiText += "\n-All scores uploaded!\n";
		}
		yield return new WaitForSeconds(0.1f);
	}

	private IEnumerator StreamEcho()
	{
		uiText += "\n<color=green>StreamEcho</color>:\n";
		using (UploadItemController<StreamItemContainer<string>> controller = hub.UploadStreamWithDownStream<string, string>("StreamEcho"))
		{
			controller.OnComplete(delegate
			{
				uiText += "-StreamEcho completed!\n";
				StartCoroutine(PersonEcho());
			});
			controller.OnItem(delegate(StreamItemContainer<string> item)
			{
				uiText += $"-Received from server: '<color=yellow>{item.LastAdded}</color>'\n";
			});
			for (int i = 0; i < 5; i++)
			{
				yield return new WaitForSeconds(0.1f);
				string message = $"Message from client {i + 1}/{5}";
				controller.Upload(message);
				uiText += $"-Sent message to the server: <color=green>{message}</color>\n";
			}
			yield return new WaitForSeconds(0.1f);
		}
		uiText += "-Upload finished!\n";
		yield return new WaitForSeconds(0.1f);
	}

	private IEnumerator PersonEcho()
	{
		uiText += "\n<color=green>PersonEcho</color>:\n";
		using (UploadItemController<StreamItemContainer<Person>> controller = hub.UploadStreamWithDownStream<Person, Person>("PersonEcho"))
		{
			controller.OnComplete(delegate
			{
				uiText += "-PersonEcho completed!\n";
			});
			controller.OnItem(delegate(StreamItemContainer<Person> item)
			{
				uiText += $"-Received from server: '<color=yellow>{item.LastAdded}</color>'\n";
			});
			for (int i = 0; i < 5; i++)
			{
				yield return new WaitForSeconds(0.1f);
				Person person = new Person
				{
					Name = "Mr. Smith",
					Age = 20 + i * 2
				};
				controller.Upload(person);
				uiText += $"-Sent person to the server: <color=green>{person}</color>\n";
			}
			yield return new WaitForSeconds(0.1f);
		}
		uiText += "-Upload finished!\n";
		yield return new WaitForSeconds(0.1f);
	}

	private bool Hub_OnMessage(HubConnection hub, Message message)
	{
		return true;
	}

	private void Hub_OnClosed(HubConnection hub)
	{
		uiText += "Hub Closed\n";
	}

	private void Hub_OnError(HubConnection hub, string error)
	{
		uiText = uiText + "Hub Error: " + error + "\n";
	}
}
