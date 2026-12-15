using UnityEngine.UI;

namespace Ui;

public class CustomGraphicUI : Graphic
{
	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
	}
}
