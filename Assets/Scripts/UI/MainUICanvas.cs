namespace UI
{
	public class MainUICanvas : UICanvas<MainUICanvas>
	{
		public void OnPlayButtonClick() => LevelUICanvas.Instance?.Open(true);

		public void OnSettingsButtonClick() => SettingsUICanvas.Instance?.Open(true);

		public void OnSkinsButtonClick() => SkinsUICanvas.Instance?.Open(true);
	}
}
