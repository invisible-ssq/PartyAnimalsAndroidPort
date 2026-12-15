using System.IO;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[AddComponentMenu("AVPro Video/Debug Overlay", -99)]
public class DebugOverlay : MonoBehaviour
{
	[SerializeField]
	private MediaPlayer _mediaPlayer = null;

	[SerializeField]
	private int _guiDepth = -1000;

	[SerializeField]
	private float _displaySize = 1f;

	private int _debugOverlayCount;

	[SerializeField]
	private bool _displayControls = true;

	private const int s_GuiStartWidth = 10;

	private const int s_GuiWidth = 180;

	private int m_GuiPositionX = 10;

	public bool DisplayControls
	{
		get
		{
			return _displayControls;
		}
		set
		{
			_displayControls = value;
		}
	}

	public MediaPlayer CurrentMediaPlayer
	{
		get
		{
			return _mediaPlayer;
		}
		set
		{
			if (_mediaPlayer != value)
			{
				_mediaPlayer = value;
			}
		}
	}

	private void SetGuiPositionFromVideoIndex(int index)
	{
		m_GuiPositionX = Mathf.FloorToInt(10f * _displaySize + (float)(180 * index) * _displaySize);
	}

	private void Update()
	{
		_debugOverlayCount = 0;
	}

	private void OnGUI()
	{
		if (Event.current.type == EventType.Layout)
		{
			SetGuiPositionFromVideoIndex(_debugOverlayCount++);
		}
		if (!(_mediaPlayer != null) || _mediaPlayer.Info == null)
		{
			return;
		}
		IMediaInfo info = _mediaPlayer.Info;
		IMediaControl control = _mediaPlayer.Control;
		IMediaProducer textureProducer = _mediaPlayer.TextureProducer;
		GUI.depth = _guiDepth;
		GUI.matrix = Matrix4x4.TRS(new Vector3(m_GuiPositionX, 10f, 0f), Quaternion.identity, new Vector3(_displaySize, _displaySize, 1f));
		GUILayout.BeginVertical("box", GUILayout.MaxWidth(180f));
		GUILayout.Label(Path.GetFileName(_mediaPlayer.m_VideoPath));
		GUILayout.Label("Dimensions: " + info.GetVideoWidth() + "x" + info.GetVideoHeight() + "@" + info.GetVideoFrameRate().ToString("F2"));
		GUILayout.Label("Time: " + (control.GetCurrentTimeMs() * 0.001f).ToString("F1") + "s / " + (info.GetDurationMs() * 0.001f).ToString("F1") + "s");
		GUILayout.Label("Rate: " + info.GetVideoDisplayRate().ToString("F2") + "Hz");
		if (_mediaPlayer.m_Resample && _mediaPlayer.FrameResampler != null)
		{
			Resampler frameResampler = _mediaPlayer.FrameResampler;
			GUILayout.BeginVertical();
			GUILayout.Label("Resampler Info:");
			GUILayout.Label("Resampler timestamp: " + frameResampler.TextureTimeStamp);
			GUILayout.Label("Resampler frames dropped: " + frameResampler.DroppedFrames);
			GUILayout.Label("Resampler frame displayed timer: " + frameResampler.FrameDisplayedTimer);
			GUILayout.EndVertical();
		}
		if (textureProducer != null && textureProducer.GetTexture() != null)
		{
			GUILayout.BeginHorizontal();
			Rect rect = GUILayoutUtility.GetRect(32f, 32f);
			GUILayout.Space(8f);
			Rect rect2 = GUILayoutUtility.GetRect(32f, 32f);
			Matrix4x4 matrix = GUI.matrix;
			if (textureProducer.RequiresVerticalFlip())
			{
				GUIUtility.ScaleAroundPivot(new Vector2(1f, -1f), new Vector2(0f, rect.y + rect.height / 2f));
			}
			GUI.DrawTexture(rect, textureProducer.GetTexture(), ScaleMode.ScaleToFit, alphaBlend: false);
			GUI.DrawTexture(rect2, textureProducer.GetTexture(), ScaleMode.ScaleToFit, alphaBlend: true);
			GUI.matrix = matrix;
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
		}
		if (_displayControls)
		{
			GUILayout.BeginHorizontal();
			if (control.IsPaused())
			{
				if (GUILayout.Button("Play", GUILayout.Width(50f)))
				{
					control.Play();
				}
			}
			else if (GUILayout.Button("Pause", GUILayout.Width(50f)))
			{
				control.Pause();
			}
			float durationMs = info.GetDurationMs();
			float currentTimeMs = control.GetCurrentTimeMs();
			float num = GUILayout.HorizontalSlider(currentTimeMs, 0f, durationMs);
			if (num != currentTimeMs)
			{
				control.Seek(num);
			}
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
	}
}
