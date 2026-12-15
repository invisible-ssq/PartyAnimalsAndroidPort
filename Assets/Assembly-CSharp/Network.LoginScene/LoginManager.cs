using Bolt;
using Network.Account;
using Recreate.Scripts.Network.Account;
using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Network.LoginScene;

public class LoginManager : GlobalEventListener, AccountManager.ILoginCallback
{
	[FormerlySerializedAs("EmailField")]
	public InputField UsernameField;

	public InputField PwdField;

	public Button LoginBtn;

	public Button LogisterBtn;

	[FormerlySerializedAs("EmailErrText")]
	public Text UsernameErrText;

	public Text PwdErrText;

	public Button LanFakeLoginBtn;

	private bool isLoginInProcess;

	private string loginErrMsg;

	private EventSystem system;

	private void Start()
	{
		system = EventSystem.current;
		UsernameField.onValueChanged.AddListener(OnUsernameChanged);
		PwdField.onValueChanged.AddListener(OnPwdChanged);
		LoginBtn.onClick.AddListener(OnLoginBtnClicked);
		LogisterBtn.onClick.AddListener(OnRegisterBtnClicked);
		LanFakeLoginBtn.onClick.AddListener(OnFakeLoginClicked);
		AccountManager.singleton.AddLoginCallback(this);
	}

	private void OnDestroy()
	{
		AccountManager.singleton.RemoveLoginCallback(this);
	}

	private void OnLoginBtnClicked()
	{
		string text = UsernameField.text;
		string text2 = PwdField.text;
		if (!StringValidator.IsUsernameValid(text))
		{
			UsernameErrText.gameObject.SetActive(value: true);
			return;
		}
		if (!StringValidator.IsPwdValid(text2))
		{
			PwdErrText.gameObject.SetActive(value: true);
			return;
		}
		isLoginInProcess = true;
		DisableUiOnCanvas();
		AccountManager.singleton.Login(text, text2, AccountManager.LoginType.AWS_LAMBDA);
	}

	private void OnRegisterBtnClicked()
	{
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("RegisterMenu");
	}

	public void OnFakeLoginClicked()
	{
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("OnlineMenu");
	}

	private void DisableUiOnCanvas()
	{
	}

	private void EnableUiOnCanvas()
	{
	}

	private void OnUsernameChanged(string text)
	{
		if (StringValidator.IsUsernameValid(text))
		{
			UsernameErrText.gameObject.SetActive(value: false);
		}
	}

	private void OnPwdChanged(string text)
	{
		if (StringValidator.IsPwdValid(text))
		{
			PwdErrText.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (!KMInput.GetKeyDown(KeyCode.Tab))
		{
			return;
		}
		Selectable selectable = system.currentSelectedGameObject.GetComponent<Selectable>().FindSelectableOnDown();
		if (selectable != null)
		{
			InputField component = selectable.GetComponent<InputField>();
			if (component != null)
			{
				component.OnPointerClick(new PointerEventData(system));
			}
			system.SetSelectedGameObject(selectable.gameObject, new BaseEventData(system));
		}
		else
		{
			system.SetSelectedGameObject(UsernameField.gameObject, new BaseEventData(system));
		}
	}

	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 250, 500f, 500f));
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.box);
		gUIStyle.fontSize = 20;
		if (isLoginInProcess)
		{
			GUILayout.FlexibleSpace();
			GUILayout.TextArea("登录中, 请稍候", gUIStyle, GUILayout.ExpandWidth(expand: true));
			GUILayout.FlexibleSpace();
		}
		else if (loginErrMsg != null)
		{
			GUILayout.TextField("登录失败，原因: " + loginErrMsg, gUIStyle, GUILayout.ExpandWidth(expand: true));
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("点此返回", gUIStyle))
			{
				loginErrMsg = null;
				EnableUiOnCanvas();
			}
			GUILayout.FlexibleSpace();
		}
		GUILayout.EndArea();
	}

	public void OnLoginResult(AccountLoginResult result)
	{
		if (result.code == AccountLoginResult.AccountLoginResultCode.Success)
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("OnlineMenu");
			return;
		}
		loginErrMsg = result.reason;
		isLoginInProcess = false;
	}
}
