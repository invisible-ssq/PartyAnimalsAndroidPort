using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[AddComponentMenu("AVPro Video/Apply To Mesh", 300)]
[HelpURL("http://renderheads.com/products/avpro-video/")]
public class ApplyToMesh : MonoBehaviour
{
	[Header("Media Source")]
	[SerializeField]
	private MediaPlayer _media = null;

	[Tooltip("Default texture to display when the video texture is preparing")]
	[SerializeField]
	private Texture2D _defaultTexture = null;

	[Space(8f)]
	[Header("Renderer Target")]
	[SerializeField]
	private Renderer _mesh = null;

	[SerializeField]
	private string _texturePropertyName = "_MainTex";

	[SerializeField]
	private Vector2 _offset = Vector2.zero;

	[SerializeField]
	private Vector2 _scale = Vector2.one;

	private bool _isDirty = false;

	private Texture _lastTextureApplied;

	private int _propTexture;

	private static int _propStereo;

	private static int _propAlphaPack;

	private static int _propApplyGamma;

	private static int _propLayout;

	private const string PropChromaTexName = "_ChromaTex";

	private static int _propChromaTex;

	private const string PropYpCbCrTransformName = "_YpCbCrTransform";

	private static int _propYpCbCrTransform;

	private const string PropUseYpCbCrName = "_UseYpCbCr";

	private static int _propUseYpCbCr;

	private static int _propCroppingScalars;

	public MediaPlayer Player
	{
		get
		{
			return _media;
		}
		set
		{
			ChangeMediaPlayer(value);
		}
	}

	public Texture2D DefaultTexture
	{
		get
		{
			return _defaultTexture;
		}
		set
		{
			if (_defaultTexture != value)
			{
				_defaultTexture = value;
				_isDirty = true;
			}
		}
	}

	public Renderer MeshRenderer
	{
		get
		{
			return _mesh;
		}
		set
		{
			if (_mesh != value)
			{
				_mesh = value;
				_isDirty = true;
			}
		}
	}

	public string TexturePropertyName
	{
		get
		{
			return _texturePropertyName;
		}
		set
		{
			if (_texturePropertyName != value)
			{
				_texturePropertyName = value;
				_propTexture = Shader.PropertyToID(_texturePropertyName);
				_isDirty = true;
			}
		}
	}

	public Vector2 Offset
	{
		get
		{
			return _offset;
		}
		set
		{
			if (_offset != value)
			{
				_offset = value;
				_isDirty = true;
			}
		}
	}

	public Vector2 Scale
	{
		get
		{
			return _scale;
		}
		set
		{
			if (_scale != value)
			{
				_scale = value;
				_isDirty = true;
			}
		}
	}

	private void Awake()
	{
		if (_propStereo == 0)
		{
			_propStereo = Shader.PropertyToID("Stereo");
		}
		if (_propAlphaPack == 0)
		{
			_propAlphaPack = Shader.PropertyToID("AlphaPack");
		}
		if (_propApplyGamma == 0)
		{
			_propApplyGamma = Shader.PropertyToID("_ApplyGamma");
		}
		if (_propLayout == 0)
		{
			_propLayout = Shader.PropertyToID("Layout");
		}
		if (_propChromaTex == 0)
		{
			_propChromaTex = Shader.PropertyToID("_ChromaTex");
		}
		if (_propYpCbCrTransform == 0)
		{
			_propYpCbCrTransform = Shader.PropertyToID("_YpCbCrTransform");
		}
		if (_propUseYpCbCr == 0)
		{
			_propUseYpCbCr = Shader.PropertyToID("_UseYpCbCr");
		}
		if (_propCroppingScalars == 0)
		{
			_propCroppingScalars = Shader.PropertyToID("_CroppingScalars");
		}
		if (_media != null)
		{
			_media.Events.AddListener(OnMediaPlayerEvent);
		}
	}

	public void ForceUpdate()
	{
		_isDirty = true;
		LateUpdate();
	}

	private void OnMediaPlayerEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
	{
		if (et == MediaPlayerEvent.EventType.FirstFrameReady || et == MediaPlayerEvent.EventType.PropertiesChanged)
		{
			ForceUpdate();
		}
	}

	private void ChangeMediaPlayer(MediaPlayer player)
	{
		if (_media != player)
		{
			if (_media != null)
			{
				_media.Events.RemoveListener(OnMediaPlayerEvent);
			}
			_media = player;
			if (_media != null)
			{
				_media.Events.AddListener(OnMediaPlayerEvent);
			}
			_isDirty = true;
		}
	}

	private void LateUpdate()
	{
		bool flag = false;
		if (_media != null && _media.TextureProducer != null)
		{
			Texture texture = ((_media.FrameResampler == null || _media.FrameResampler.OutputTexture == null) ? null : _media.FrameResampler.OutputTexture[0]);
			Texture texture2 = (_media.m_Resample ? texture : _media.TextureProducer.GetTexture());
			if (texture2 != null)
			{
				if (texture2 != _lastTextureApplied)
				{
					_isDirty = true;
				}
				if (_isDirty)
				{
					int num = (_media.m_Resample ? 1 : _media.TextureProducer.GetTextureCount());
					for (int i = 0; i < num; i++)
					{
						Texture texture3 = ((_media.FrameResampler == null || _media.FrameResampler.OutputTexture == null) ? null : _media.FrameResampler.OutputTexture[i]);
						texture2 = (_media.m_Resample ? texture3 : _media.TextureProducer.GetTexture(i));
						if (texture2 != null)
						{
							ApplyMapping(texture2, _media.TextureProducer.RequiresVerticalFlip(), i);
						}
					}
				}
				flag = true;
			}
		}
		if (!flag)
		{
			if (_defaultTexture != _lastTextureApplied)
			{
				_isDirty = true;
			}
			if (_isDirty)
			{
				ApplyMapping(_defaultTexture, requiresYFlip: false);
			}
		}
	}

	private void ApplyMapping(Texture texture, bool requiresYFlip, int plane = 0)
	{
		if (!(_mesh != null))
		{
			return;
		}
		_isDirty = false;
		Material[] materials = _mesh.materials;
		if (materials == null)
		{
			return;
		}
		foreach (Material material in materials)
		{
			if (!(material != null))
			{
				continue;
			}
			switch (plane)
			{
			case 0:
				material.SetTexture(_propTexture, texture);
				_lastTextureApplied = texture;
				if (texture != null)
				{
					if (requiresYFlip)
					{
						material.SetTextureScale(_propTexture, new Vector2(_scale.x, 0f - _scale.y));
						material.SetTextureOffset(_propTexture, Vector2.up + _offset);
					}
					else
					{
						material.SetTextureScale(_propTexture, _scale);
						material.SetTextureOffset(_propTexture, _offset);
					}
				}
				break;
			case 1:
				if (material.HasProperty(_propUseYpCbCr) && material.HasProperty(_propChromaTex))
				{
					material.EnableKeyword("USE_YPCBCR");
					material.SetTexture(_propChromaTex, texture);
					material.SetMatrix(_propYpCbCrTransform, _media.TextureProducer.GetYpCbCrTransform());
					if (requiresYFlip)
					{
						material.SetTextureScale(_propChromaTex, new Vector2(_scale.x, 0f - _scale.y));
						material.SetTextureOffset(_propChromaTex, Vector2.up + _offset);
					}
					else
					{
						material.SetTextureScale(_propChromaTex, _scale);
						material.SetTextureOffset(_propChromaTex, _offset);
					}
				}
				break;
			}
			if (!(_media != null))
			{
				continue;
			}
			if (material.HasProperty(_propLayout))
			{
				Helper.SetupLayoutMaterial(material, _media.VideoLayoutMapping);
			}
			if (material.HasProperty(_propStereo))
			{
				Helper.SetupStereoMaterial(material, _media.m_StereoPacking, _media.m_DisplayDebugStereoColorTint);
			}
			if (material.HasProperty(_propAlphaPack))
			{
				Helper.SetupAlphaPackedMaterial(material, _media.m_AlphaPacking);
			}
			if (material.HasProperty(_propApplyGamma))
			{
				if (texture == _defaultTexture || _media.Info == null)
				{
					Helper.SetupGammaMaterial(material, playerSupportsLinear: true);
				}
				else
				{
					Helper.SetupGammaMaterial(material, _media.Info.PlayerSupportsLinearColorSpace());
				}
			}
			_propCroppingScalars |= 0;
		}
	}

	private void OnEnable()
	{
		if (_mesh == null)
		{
			_mesh = GetComponent<MeshRenderer>();
			if (_mesh == null)
			{
				Debug.LogWarning("[AVProVideo] No mesh renderer set or found in gameobject");
			}
		}
		_propTexture = Shader.PropertyToID(_texturePropertyName);
		_isDirty = true;
		if (_mesh != null)
		{
			LateUpdate();
		}
	}

	private void OnDisable()
	{
		ApplyMapping(_defaultTexture, requiresYFlip: false);
	}

	private void OnDestroy()
	{
		ChangeMediaPlayer(null);
	}
}
