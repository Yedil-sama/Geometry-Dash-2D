using System;

namespace Core
{
	public static class GameEventBus
	{
		public static event Action OnJump;
		public static event Action OnPause;
		public static event Action OnPlayerDeath;
		public static event Action OnLevelCompleted;
		public static event Action<float> OnProgressChanged;
		public static event Action<float> OnMusicVolumeChanged;


		public static void NotifyJump() => OnJump?.Invoke();
		public static void NotifyPause() => OnPause?.Invoke();
		public static void NotifyPlayerDeath() => OnPlayerDeath?.Invoke();
		public static void NotifyLevelCompleted() => OnLevelCompleted?.Invoke();
		public static void NotifyProgressChanged(float value) => OnProgressChanged?.Invoke(value);
		public static void NotifyMusicVolumeChanged(float volume) => OnMusicVolumeChanged?.Invoke(volume);
	}
}
