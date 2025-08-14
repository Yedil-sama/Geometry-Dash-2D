using Core;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class LevelUICanvas : UICanvas<LevelUICanvas>
	{
		[Header("UI References")]
		[SerializeField] private TMP_Text levelNameText;
		[SerializeField] private TMP_Text recordText;
		[SerializeField] private Image recordImage;
		[SerializeField] private Image difficultyImage;

		[Header("Levels")]
		[SerializeField] private List<LevelData> levels = new List<LevelData>();

		[Header("Difficulty Sprites")]
		[Tooltip("Order must match LevelDifficulty enum order.")]
		[SerializeField] private List<Sprite> difficultySprites = new List<Sprite>();

		[Header("Dependencies")]
		[SerializeField] private SceneLoader sceneLoader;

		private int currentIndex = 0;

		protected override void Start()
		{
			base.Start();
			ShowLevel();
		}

		public void BackButtonClick()
		{
			Open(false);
		}

		public void PrevButtonClick()
		{
			currentIndex = (currentIndex - 1 + levels.Count) % levels.Count;
			ShowLevel();
		}

		public void NextButtonClick()
		{
			currentIndex = (currentIndex + 1) % levels.Count;
			ShowLevel();
		}

		public void StartLevel()
		{
			if (levels.Count == 0) return;

			sceneLoader.LoadScene(levels[currentIndex].sceneName);
		}

		private void ShowLevel()
		{
			if (levels.Count == 0) return;

			LevelData level = levels[currentIndex];

			levelNameText.text = level.levelName;
			recordText.text = $"{(level.record * 100f):F0}%";
			recordImage.fillAmount = Mathf.Clamp01(level.record);

			int difficultyIndex = (int)level.difficulty;
			if (difficultyIndex >= 0 && difficultyIndex < difficultySprites.Count)
			{
				difficultyImage.sprite = difficultySprites[difficultyIndex];
				difficultyImage.enabled = difficultySprites[difficultyIndex] != null;
			}
			else
			{
				difficultyImage.enabled = false;
			}
		}
	}
}
