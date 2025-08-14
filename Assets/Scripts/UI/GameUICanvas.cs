using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class GameUICanvas : UICanvas<GameUICanvas>
	{
		[Header("Progress UI")]
		[SerializeField] private Image progressBarImage;
		[SerializeField] private TMP_Text progressBarText;

		private void OnEnable()
		{
			GameEventBus.OnProgressChanged += SetProgress;
		}

		private void OnDisable()
		{
			GameEventBus.OnProgressChanged -= SetProgress;
		}

		private void SetProgress(float normalizedValue)
		{
			progressBarImage.fillAmount = normalizedValue;
			progressBarText.text = $"{Mathf.RoundToInt(normalizedValue * 100f)}%";
		}

		public float GetProgress() => progressBarImage.fillAmount;

		public void OnSettingsButtonClick() => SettingsUICanvas.Instance?.Open(true);
	}
}
