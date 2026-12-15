using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using Character;
using UnityEngine;

public class EnterWaterSplash : MonoBehaviour, CharacterListManager.ICharacterCallbacks, OceanHeightController.IOceanHeightChangedCallbacks, GameControllerUtility.IOceanHeightControllerGeneratedCallbacks, MainController.ICharacterHealthCallbacks
{
	private class CharInWater
	{
		public Rigidbody rigidbody;

		private bool m_InWater;

		public ParticleSystem smallSplash;

		public ParticleSystem smallSplashDrops;

		public ParticleSystem bigSplash;

		public float depth;

		public bool isSelf;

		public bool isDead;

		public bool inWater
		{
			get
			{
				return m_InWater;
			}
			set
			{
				if (m_InWater == value)
				{
					return;
				}
				m_InWater = value;
				if (isSelf && SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					if (!isDead)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.ShowInWaterSnapshot(m_InWater);
					}
					else
					{
						SingletonMonoBehaviour<SoundManager>.singleton.ShowInWaterSnapshot(show: false);
					}
					if (m_InWater && !isDead)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.PlayUnderWaterSound(depth);
					}
					else
					{
						SingletonMonoBehaviour<SoundManager>.singleton.StopUnderWaterSound();
					}
				}
			}
		}
	}

	public GameObject bigSplashParticle;

	public GameObject smallSplashParticle;

	private List<CharInWater> m_AllCharInWater = new List<CharInWater>();

	public Texture2D oceanMask;

	private float _inputHeight;

	public Transform oceanCenter;

	private CharacterListManager clm;

	private Vector3 waterVelocity;

	private const float kMaxDistance = 50f;

	private static readonly Vector2 tileCount = new Vector2(3f, 3f);

	private OceanHeightController _cachedOhc;

	private void Start()
	{
		clm = SingletonMonoBehaviour<CharacterListManager>.singleton;
		clm.AddCharacterCallback(this);
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			_cachedOhc = SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController;
		}
		if (_cachedOhc == null)
		{
			if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
			{
				SingletonMonoBehaviour<GameControllerUtility>.singleton.AddOceanHeightControllerGeneratedCallback(this);
			}
		}
		else
		{
			_cachedOhc.AddOceanHeightChangeCallback(this);
		}
		waterVelocity = AssetBundleManager.LoadAssetFromFile<RedOctoberMechanicsConfig>("mechanicsconfig", "RedOctoberMechanicsConfig").waterVelocity;
	}

	private void Update()
	{
		if (m_AllCharInWater.Count == 0)
		{
			return;
		}
		foreach (CharInWater item in m_AllCharInWater)
		{
			if (item.rigidbody == null)
			{
				continue;
			}
			Vector3 position = item.rigidbody.transform.position;
			float num = CalculatePointWaterHeight(_inputHeight, position);
			Vector3 waterPos = new Vector3(position.x, num, position.z);
			bool inWater = item.inWater;
			item.depth = num - item.rigidbody.position.y;
			item.inWater = item.depth > 0f;
			if (item.isSelf && item.inWater && SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				float num2 = CalculateCharacterControlledInWaterDepth(item);
				SingletonMonoBehaviour<SoundManager>.singleton.UpdateWaterDepth(num2);
				SingletonMonoBehaviour<SoundManager>.singleton.UpdateUnderWaterSound(num2);
			}
			if (IsTouchingSurface(waterPos, item.rigidbody.transform))
			{
				if (item.smallSplash == null)
				{
					item.smallSplash = Object.Instantiate(smallSplashParticle).GetComponent<ParticleSystem>();
					item.smallSplashDrops = item.smallSplash.gameObject.transform.GetChild(0).GetComponent<ParticleSystem>();
					if (SingletonMonoBehaviour<SoundManager>.singleton != null)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.PlayCharacterSpray(item.rigidbody.transform);
					}
					if (item.rigidbody.transform.parent != null)
					{
						Debug.LogFormat("Small splash instantiated for character: {0}", item.rigidbody.transform.parent.name);
					}
				}
				if (!item.smallSplash.isPlaying)
				{
					item.smallSplash.loop = true;
					item.smallSplash.Play();
					item.smallSplashDrops.loop = true;
					item.smallSplashDrops.Play();
					if (SingletonMonoBehaviour<SoundManager>.singleton != null)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.PlayCharacterSpray(item.rigidbody.transform);
					}
				}
				else if (SingletonMonoBehaviour<SoundManager>.singleton != null && !SingletonMonoBehaviour<SoundManager>.singleton.IsPlayingCharacterSpray())
				{
					SingletonMonoBehaviour<SoundManager>.singleton.PlayCharacterSpray(item.rigidbody.transform);
				}
				item.smallSplash.transform.position = new Vector3(position.x, waterPos.y, position.z);
			}
			else if (item.smallSplash != null)
			{
				item.smallSplash.loop = false;
				item.smallSplashDrops.loop = false;
			}
			if (inWater || !item.inWater)
			{
				continue;
			}
			float num3 = Vector3.Distance(item.rigidbody.velocity, waterVelocity);
			if (num3 > 7f && num3 < 50f && item.bigSplash == null)
			{
				item.bigSplash = Object.Instantiate(bigSplashParticle).GetComponent<ParticleSystem>();
				item.bigSplash.transform.position = new Vector3(position.x, waterPos.y, position.z);
				if (item.rigidbody.transform.parent != null)
				{
					Debug.LogFormat("Big splash instantiated for character: {0}", item.rigidbody.transform.parent.name);
				}
				if (SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.PlayCharacterDropInOcean(item.bigSplash.transform);
				}
			}
		}
	}

	private float CalculateCharacterControlledInWaterDepth(CharInWater characterInWater)
	{
		float num = characterInWater.depth;
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; i++)
		{
			MainController selfControlledCharacter = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[i];
			int num2 = m_AllCharInWater.FindIndex((CharInWater x) => x.rigidbody == selfControlledCharacter.chestRigidbody);
			num = ((num2 < 0) ? 0f : Mathf.Min(num, m_AllCharInWater[num2].depth));
		}
		return num;
	}

	private bool IsTouchingSurface(Vector3 waterPos, Transform charChestTrans)
	{
		return Mathf.Abs(charChestTrans.position.y - waterPos.y) < Mathf.Lerp(0.4f, 1f, Vector3.ProjectOnPlane(charChestTrans.forward, Vector3.up).magnitude);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name.StartsWith("GreenChest"))
		{
			int num = m_AllCharInWater.FindIndex((CharInWater x) => x.rigidbody == other.attachedRigidbody);
			if (num >= 0)
			{
				return;
			}
			CharInWater character = new CharInWater();
			character.rigidbody = other.attachedRigidbody;
			num = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.FindIndex((MainController x) => x.chestRigidbody == character.rigidbody);
			character.isSelf = num >= 0;
			if (character.isSelf)
			{
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[num];
				if (mainController != null)
				{
					mainController.AddPlayerCallbacks(this);
				}
				character.isDead = false;
			}
			m_AllCharInWater.Add(character);
		}
		else if (other.gameObject.layer == LayerMask.NameToLayer("Weapon"))
		{
			int num2 = m_AllCharInWater.FindIndex((CharInWater x) => x.rigidbody == other.attachedRigidbody);
			if (num2 < 0)
			{
				CharInWater charInWater = new CharInWater();
				charInWater.rigidbody = other.attachedRigidbody;
				charInWater.isSelf = false;
				charInWater.isDead = false;
				m_AllCharInWater.Add(charInWater);
			}
		}
	}

	private IEnumerator RemoveCharacter(CharInWater toRemove)
	{
		if (toRemove.smallSplash != null)
		{
			toRemove.smallSplash.loop = false;
			toRemove.smallSplashDrops.loop = false;
			while (toRemove.smallSplash.isPlaying)
			{
				yield return null;
			}
			Object.Destroy(toRemove.smallSplash.gameObject);
		}
		int existIndex = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.FindIndex((MainController x) => x.chestRigidbody == toRemove.rigidbody);
		if (existIndex >= 0)
		{
			MainController self = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[existIndex];
			if (self != null)
			{
				self.RemovePlayerCallback(this);
				if (toRemove.isSelf && SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.ShowInWaterSnapshot(show: false);
					SingletonMonoBehaviour<SoundManager>.singleton.StopUnderWaterSound();
				}
			}
		}
		m_AllCharInWater.Remove(toRemove);
	}

	private Vector2 WorldSpaceToUVSpace(Vector3 worldPos)
	{
		Vector3 vector = oceanCenter.InverseTransformPoint(worldPos);
		return new Vector2(vector.x / 225f + 0.5f, vector.z / 225f + 0.5f);
	}

	private float CalculatePointWaterHeight(float inputH, Vector3 inputPos)
	{
		float num = Mathf.Clamp01(inputH * 0.2f);
		Vector2 uv = WorldSpaceToUVSpace(inputPos);
		FlipbookBlend(uv, tileCount, Mathf.Clamp(inputH, 0f, 13.33f) * 0.6f, out var uv2, out var uv3, out var phase);
		float g = oceanMask.GetPixelBilinear(uv2.x, uv2.y).g;
		float g2 = oceanMask.GetPixelBilinear(uv3.x, uv3.y).g;
		float num2 = 1f - Mathf.Pow(Mathf.Lerp(g, g2, phase), 0.454f);
		float b = oceanMask.GetPixelBilinear(uv.x, uv.y).b;
		float num3 = 0.5f * (1f - num);
		float num4 = 4f * (1f - num);
		b = (b - num3) * num4 * num2;
		return (-2.0865f + b + inputH) * 0.75f - 0.3f;
	}

	private void FlipbookBlend(Vector2 uv, Vector2 tile, float value, out Vector2 uv1, out Vector2 uv2, out float phase)
	{
		float num = tile.x * tile.y;
		Vector2 vector = new Vector2(1f / tile.x, 1f / tile.y);
		phase = value - Mathf.Floor(value);
		int num2 = (int)(Mathf.Floor(value) % num);
		int num3 = (int)(Mathf.Floor(value) + 1f % num);
		int num4 = (int)((float)num2 % tile.x);
		int num5 = (int)((float)(num2 - num4) / tile.x);
		int num6 = (int)((float)num3 % tile.x);
		int num7 = (int)((float)(num3 - num6) / tile.x);
		Vector2 vector2 = new Vector2(0f, tile.y - 1f);
		Vector2 vector3 = new Vector2(num4, -num5);
		Vector2 vector4 = new Vector2(num6, -num7);
		uv1 = uv / tile + (vector2 + vector3) * vector;
		uv2 = uv / tile + (vector2 + vector4) * vector;
	}

	public void OnCharacterAdded(MainController mainController)
	{
	}

	public void OnCharacterRemoved(MainController mainController)
	{
		GameObject greenChest = mainController.physicCharacterController.GreenChest;
		CharInWater toRemove = new CharInWater();
		foreach (CharInWater item in m_AllCharInWater)
		{
			if (item.rigidbody != null && greenChest == item.rigidbody.gameObject)
			{
				toRemove = item;
				break;
			}
		}
		StartCoroutine(RemoveCharacter(toRemove));
	}

	public void OnOceanHeightChanged(float height)
	{
		_inputHeight = height;
	}

	public void OnOceanHeightControllerGenerated(OceanHeightController oceanHeightController)
	{
		_cachedOhc = oceanHeightController;
		oceanHeightController.AddOceanHeightChangeCallback(this);
	}

	private void OnDestroy()
	{
		if (clm != null)
		{
			clm.RemoveCharacterCallback(this);
		}
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveOceanHeightControllerGeneratedCallback(this);
		}
		if (_cachedOhc != null)
		{
			_cachedOhc.RemoveOceanHeightChangeCallback(this);
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			foreach (MainController allControlledCharacter in SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters)
			{
				if (allControlledCharacter != null)
				{
					allControlledCharacter.RemovePlayerCallback(this);
				}
			}
		}
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.ShowInWaterSnapshot(show: false);
			SingletonMonoBehaviour<SoundManager>.singleton.StopUnderWaterSound();
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		Debug.LogFormat("[EnterWaterSplash] OnPlayerDead mainController.index: {0}", mainController.index);
		int num = m_AllCharInWater.FindIndex((CharInWater x) => x.rigidbody == mainController.chestRigidbody);
		if (num >= 0)
		{
			CharInWater charInWater = m_AllCharInWater[num];
			charInWater.isDead = true;
		}
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.ShowInWaterSnapshot(show: false);
			SingletonMonoBehaviour<SoundManager>.singleton.StopUnderWaterSound();
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
		int num = m_AllCharInWater.FindIndex((CharInWater x) => x.rigidbody == mainController.chestRigidbody);
		if (num >= 0)
		{
			CharInWater charInWater = m_AllCharInWater[num];
			charInWater.isDead = false;
		}
	}
}
