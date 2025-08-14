using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Core.Constants;

namespace Core
{
	[RequireComponent(typeof(AudioSource))]
	public class AudioManager : MonoBehaviour
	{
		public static AudioManager Instance { get; private set; }

		[Serializable]
		public class NamedAudioClip
		{
			public string name;
			public AudioClip clip;
		}

		[Header("Audio Clips")]
		[SerializeField] private List<NamedAudioClip> audioClips = new List<NamedAudioClip>();

		[Header("Play On Start Settings")]
		[SerializeField] private bool playOnStart = false;
		[SerializeField] private string playOnStartClipName;

		[Header("Fade Settings")]
		[SerializeField] private float fadeDuration = 1f;

		[Header("Dependencies")]
		[SerializeField] private AudioSource sfxSource;

		private Dictionary<string, AudioClip> clipLookup;
		private AudioSource audioSource;
		private Coroutine fadeCoroutine;

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
				return;
			}
			Instance = this;

			audioSource = GetComponent<AudioSource>();

			clipLookup = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);
			foreach (var namedClip in audioClips)
			{
				if (!string.IsNullOrEmpty(namedClip.name) && namedClip.clip != null)
				{
					clipLookup[namedClip.name] = namedClip.clip;
				}
			}
		}

		private void Start()
		{
			float savedVolume = PlayerPrefs.GetFloat(PlayerPrefsKeys.MUSIC_PREFS, 1f);
			SetVolume(savedVolume);

			if (playOnStart && !string.IsNullOrWhiteSpace(playOnStartClipName))
			{
				Play(playOnStartClipName);
			}
		}


		private void OnEnable()
		{
			GameEventBus.OnPlayerDeath += HandlePauseOrDeath;
			GameEventBus.OnPause += HandlePauseOrDeath;
			GameEventBus.OnMusicVolumeChanged += SetVolume;
		}

		private void OnDisable()
		{
			GameEventBus.OnPlayerDeath -= HandlePauseOrDeath;
			GameEventBus.OnPause -= HandlePauseOrDeath;
			GameEventBus.OnMusicVolumeChanged -= SetVolume;
		}

		public void Play(string clipName)
		{
			if (clipLookup.TryGetValue(clipName, out var clip))
			{
				audioSource.clip = clip;
				audioSource.Play();
			}
			else
			{
				Debug.LogWarning($"Audio clip '{clipName}' not found in AudioManager.");
			}
		}

		public void Play(AudioClip clip)
		{
			if (clip != null)
			{
				audioSource.clip = clip;
				audioSource.Play();
			}
		}

		public void PlaySFX(string clipName)
		{
			if (clipLookup.TryGetValue(clipName, out var clip))
			{
				if (sfxSource != null)
				{
					sfxSource.clip = clip;
					sfxSource.loop = false;
					sfxSource.Play();
				}
			}
			else
			{
				Debug.LogWarning($"SFX clip '{clipName}' not found in AudioManager.");
			}
		}

		public void SetVolume(float volume)
		{
			audioSource.volume = Mathf.Clamp01(volume);
		}

		public void FadeOut(float duration)
		{
			if (fadeCoroutine != null)
				StopCoroutine(fadeCoroutine);
			fadeCoroutine = StartCoroutine(FadeOutCoroutine(duration));
		}

		private IEnumerator FadeOutCoroutine(float duration)
		{
			float startVolume = audioSource.volume;
			float t = 0f;

			while (t < duration)
			{
				t += Time.unscaledDeltaTime;
				audioSource.volume = Mathf.Lerp(startVolume, 0f, t / duration);
				yield return null;
			}

			audioSource.volume = 0f;
			audioSource.Stop();
		}

		private void HandlePauseOrDeath()
		{
			FadeOut(fadeDuration);

			PlaySFX("Pause");
		}
	}
}
