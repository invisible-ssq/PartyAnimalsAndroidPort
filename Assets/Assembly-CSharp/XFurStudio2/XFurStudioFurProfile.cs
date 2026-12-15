using UnityEngine;

namespace XFurStudio2;

[CreateAssetMenu(fileName = "New Fur Profile Asset", menuName = "XFur Studio 2/New Fur Profile Asset")]
public class XFurStudioFurProfile : ScriptableObject
{
	public XFurTemplate FurTemplate = new XFurTemplate(withDefaults: true);
}
