using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ui.GamepadIcon;

[CreateAssetMenu(fileName = "TemplateIconSettings", menuName = "Rewired/Template Icon Settings")]
public class TemplateIconSettings : ScriptableObject
{
	public List<TemplateIcon> icons = new List<TemplateIcon>();

	public int mouseLeft;

	public int mouseRight;

	public int mouseMiddle;

	public int mouseSide;

	public string Get(int templateId, GamepadManager.ControllerDeviceType deviceType)
	{
		TemplateIcon templateIcon = icons.FirstOrDefault((TemplateIcon icon) => icon.templateId == templateId);
		return (deviceType == GamepadManager.ControllerDeviceType.Ps) ? templateIcon.psIcon : templateIcon.xboxIcon;
	}
}
