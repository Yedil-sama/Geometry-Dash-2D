using Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class SettingsUICanvas : UICanvas<SettingsUICanvas>
	{
		[SerializeField] private Slider musicVolumeSlider;

		public override void Open(bool action)
		{
			base.Open(action);

			if (action)
			{
				Time.timeScale = 0;
				UpdateMusicUI();
			}
			else
			{
				Time.timeScale = 1f;
			}
		}

		private void OnEnable()
		{
			if (musicVolumeSlider != null)
			{
				musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
			}
		}

		private void OnDisable()
		{
			if (musicVolumeSlider != null)
			{
				musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
			}
		}

		private void UpdateMusicUI()
		{
			float volume = PlayerPrefs.GetFloat(Constants.PlayerPrefsKeys.MUSIC_PREFS, 1f);
			musicVolumeSlider.SetValueWithoutNotify(volume);

			GameEventBus.NotifyMusicVolumeChanged(volume);
		}

		private void OnMusicVolumeChanged(float value)
		{
			PlayerPrefs.SetFloat(Constants.PlayerPrefsKeys.MUSIC_PREFS, value);
			PlayerPrefs.Save();

			GameEventBus.NotifyMusicVolumeChanged(value);
		}

		public void OnResumeButtonClick() => Open(false);
	}
}
