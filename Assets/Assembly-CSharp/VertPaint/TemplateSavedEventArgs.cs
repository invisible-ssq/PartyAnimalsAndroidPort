using System;

namespace VertPaint;

public class TemplateSavedEventArgs : EventArgs
{
	public DateTime SaveTime { get; private set; }

	public string FilePath { get; private set; }

	public bool Autosave { get; private set; }

	public TemplateSavedEventArgs(DateTime saveTime, string filePath, bool autosave)
	{
		SaveTime = saveTime;
		FilePath = filePath;
		Autosave = autosave;
	}
}
