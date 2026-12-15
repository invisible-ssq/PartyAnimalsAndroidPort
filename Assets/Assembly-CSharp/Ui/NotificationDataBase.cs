namespace Ui;

public abstract class NotificationDataBase
{
	public float createTime;

	public NotificationType type;

	public abstract override string ToString();

	public abstract bool IsSame(NotificationDataBase data);
}
