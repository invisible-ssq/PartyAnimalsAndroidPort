using UnityEngine.UI;

namespace Ui;

public interface IFindSelectable
{
	Selectable FindSelectableOnLeft();

	Selectable FindSelectableOnRight();

	Selectable FindSelectableOnUp();

	Selectable FindSelectableOnDown();
}
