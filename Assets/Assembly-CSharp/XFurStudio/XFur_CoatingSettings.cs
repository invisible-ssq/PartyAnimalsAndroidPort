using System;

namespace XFurStudio;

[Serializable]
public class XFur_CoatingSettings
{
	public XFur_CoatingProfile[] coatingProfiles = new XFur_CoatingProfile[0];

	public XFur_MaterialProperties originalP = new XFur_MaterialProperties();
}
