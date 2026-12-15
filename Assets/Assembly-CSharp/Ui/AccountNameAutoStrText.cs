namespace Ui;

public class AccountNameAutoStrText : AutoStrText
{
	protected override string GetExtraStr()
	{
		int num = base.text.LastIndexOf(' ');
		if (num >= 0)
		{
			string arg = base.text.Substring(num);
			return string.Format("{0}{1}", "...", arg);
		}
		return base.GetExtraStr();
	}
}
