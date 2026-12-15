using System;
using BestHTTP.ServerSentEvents;
using LitJson;
using UnityEngine;

namespace BestHTTP.Examples;

public class SimpleTest : MonoBehaviour
{
	private string address = GUIHelper.BaseURL + "/sse";

	private EventSource eventSource;

	private string Text = string.Empty;

	private Vector2 scrollPos;

	private void OnGUI()
	{
		GUIHelper.DrawArea(GUIHelper.ClientArea, drawHeader: true, delegate
		{
			scrollPos = GUILayout.BeginScrollView(scrollPos);
			GUILayout.Label(Text);
			GUILayout.EndScrollView();
			GUILayout.Space(5f);
			GUILayout.FlexibleSpace();
			address = GUILayout.TextField(address);
			if (eventSource == null && GUILayout.Button("Open Server-Sent Events"))
			{
				eventSource = new EventSource(new Uri(address));
				eventSource.OnOpen += OnOpen;
				eventSource.OnClosed += OnClosed;
				eventSource.OnError += OnError;
				eventSource.OnStateChanged += OnStateChanged;
				eventSource.OnMessage += OnMessage;
				eventSource.On("datetime", OnDateTime);
				eventSource.Open();
				Text += "Opening Server-Sent Events...\n";
			}
			if (eventSource != null && eventSource.State == States.Open)
			{
				GUILayout.Space(10f);
				if (GUILayout.Button("Close"))
				{
					eventSource.Close();
				}
			}
		});
	}

	private void OnOpen(EventSource eventSource)
	{
		Text += "Open\n";
	}

	private void OnClosed(EventSource eventSource)
	{
		Text += "Closed\n";
		this.eventSource = null;
	}

	private void OnError(EventSource eventSource, string error)
	{
		Text = Text + "Error: " + error + "\n";
	}

	private void OnStateChanged(EventSource eventSource, States oldState, States newState)
	{
		Text += $"State Changed {oldState} => {newState}\n";
	}

	private void OnMessage(EventSource eventSource, Message message)
	{
		Text += $"Message: {message}\n";
	}

	private void OnDateTime(EventSource eventSource, Message message)
	{
		DateTimeData dateTimeData = JsonMapper.ToObject<DateTimeData>(message.Data);
		Text += $"OnDateTime: {dateTimeData.ToString()}\n";
	}

	private void OnDestroy()
	{
		if (eventSource != null)
		{
			eventSource.Close();
			eventSource = null;
		}
	}
}
