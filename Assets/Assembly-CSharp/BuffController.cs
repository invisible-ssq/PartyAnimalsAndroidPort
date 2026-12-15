using Character;
using UnityEngine;

public class BuffController : MonoBehaviour, CharacterStates.IElectricUnitCountCallbacks, CharacterStates.IIsFrozenChangedCallback
{
	private MainController mc;

	private CharacterStates cs;

	private int m_characterEuCount = 0;

	private bool isFrozen;

	private int characterEuCountChangeCd = 0;

	private int characterEuCount
	{
		get
		{
			return m_characterEuCount;
		}
		set
		{
			if (m_characterEuCount != value)
			{
				if (m_characterEuCount > 0 && value > m_characterEuCount && characterEuCountChangeCd == 0)
				{
					characterEuCountChangeCd = 2;
				}
				m_characterEuCount = value;
			}
		}
	}

	private void Awake()
	{
		mc = GetComponent<MainController>();
		cs = GetComponent<CharacterStates>();
		cs.AddElectricUnitCountCallback(this);
		cs.AddIsFrozenChangedCallback(this);
	}

	private void Update()
	{
		if (!PhysicsDummyModeManager.IsPaused)
		{
			byte b = 0;
			b = ((characterEuCount <= 0 || characterEuCountChangeCd != 0) ? ((byte)(b & 0xFFFFFFFEu)) : ((byte)(b | 1u)));
			b = ((!isFrozen) ? ((byte)(b & 0xFFFFFFFDu)) : ((byte)(b | 2u)));
			b = ((!(cs.MaxPower > 1f)) ? ((byte)(b & 0xFFFFFFFBu)) : ((byte)(b | 4u)));
			mc.buffMask = b;
			if (characterEuCountChangeCd > 0)
			{
				characterEuCountChangeCd--;
			}
		}
	}

	public void OnElectricUnitCountChanged(int c)
	{
		characterEuCount = c;
	}

	public void OnIsFrozenChanged(PhysicCharacterController pcc, bool _isFrozen)
	{
		isFrozen = _isFrozen;
	}

	private void OnDestroy()
	{
		if (cs != null)
		{
			cs.RemoveElectricUnitCountCallback(this);
			cs.RemoveIsFrozenChangedCallback(this);
		}
	}
}
