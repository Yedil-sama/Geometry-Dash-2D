using Game.Players;
using Game.Zones;
using UI;
using UnityEngine;

namespace Core
{
	public class GameManager : MonoBehaviour
	{
		public static GameManager Instance { get; private set; }

		[Header("Current Level")]
		[SerializeField] private LevelData currentLevelData;

		[Header("Dependencies")]
		[SerializeField] private Player player;
		[SerializeField] private WinZone winZone;
		[SerializeField] private SceneLoader sceneLoader;
		[SerializeField] private GameUICanvas gameUICanvas;

		private float startDistance;

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
				return;
			}

			Instance = this;
		}

		private void Start()
		{
			startDistance = Mathf.Abs(winZone.transform.position.x - player.transform.position.x);
		}

		private void Update()
		{
			float currentDistance = Mathf.Abs(winZone.transform.position.x - player.transform.position.x);
			float progress = Mathf.Clamp01(1f - (currentDistance / startDistance));

			GameEventBus.NotifyProgressChanged(progress);
		}

		private void OnEnable()
		{
			GameEventBus.OnPlayerDeath += HandlePlayerDeath;
			GameEventBus.OnLevelCompleted += HandleLevelCompleted;
		}

		private void OnDisable()
		{
			GameEventBus.OnPlayerDeath -= HandlePlayerDeath;
			GameEventBus.OnLevelCompleted -= HandleLevelCompleted;
		}

		public void RestartLevel()
		{
			Time.timeScale = 1f;
			sceneLoader.ReloadCurrentScene();
		}

		private void HandleLevelCompleted()
		{
			SaveProgressRecord(1f);
			Time.timeScale = 0;
			WinUICanvas.Instance?.Open(true);
		}

		private void HandlePlayerDeath()
		{
			SaveProgressRecord(gameUICanvas.GetProgress());
			Time.timeScale = 0;
			LoseUICanvas.Instance?.Open(true);
		}

		private void SaveProgressRecord(float progress)
		{
			if (progress > currentLevelData.record)
			{
				currentLevelData.record = progress;
			}
		}
	}
}
