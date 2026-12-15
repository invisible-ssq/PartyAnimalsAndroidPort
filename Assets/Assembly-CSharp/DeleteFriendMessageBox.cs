using Ui;

public class DeleteFriendMessageBox : MessageBox
{
	public AutoStrText autoStrText;

	public override void SetText(string textStr)
	{
		autoStrText.text = textStr;
	}
}
