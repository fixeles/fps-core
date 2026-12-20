using System;
using Cysharp.Threading.Tasks;
using FPS.Pool;
using JetBrains.Lifetimes;
using UnityEngine;
using VContainer;

namespace FPS.SFX
{
	public class FluffyAudio : IAudioService
	{
		private readonly IObjectPool _pool;

		// private static readonly Dictionary<string, AudioSource> CancellableSfx = new();
		private readonly SfxDescription _description;
		private AudioSource _currentMusic;
		private LifetimeDefinition _musicLifetime;

		[Inject]
		public FluffyAudio(IObjectPool pool)
		{
			_pool = pool;
			//todo: remove resources. Serialize
			_description = Resources.Load<SfxDescription>(nameof(SfxDescription));
		}

		public void PlaySfx(string key)
		{
			if (!_description.TryGetSfxProtocol(key, out var protocol))
				return;

			var lifetimeDefinition = new LifetimeDefinition();
			var audioSource = _pool.Get<AudioSource>(lifetimeDefinition.Lifetime);
			// if (protocol.Cancellable)
			// {
			//     if (CancellableSfx.TryGetValue(key, out AudioSource sfx))
			//     {
			//         sfx.Stop();
			//         CancellableSfx.Remove(key);
			//     }
			//     CancellableSfx.Add(key, audioSource);
			// }

			audioSource.Init(protocol);
			ReleaseAudio(audioSource, lifetimeDefinition).Forget();
			audioSource.Play();
		}

		private async UniTaskVoid ReleaseAudio(AudioSource audioSource, LifetimeDefinition lifetimeDefinition)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(audioSource.clip.length));
			lifetimeDefinition.Terminate();
		}

		public void PlayMusic(string key)
		{
			if (!_description.TryGetMusicProtocol(key, out var protocol))
				return;

			StopMusic();

			_musicLifetime = new LifetimeDefinition();
			_currentMusic = _pool.Get<AudioSource>(_musicLifetime.Lifetime);
			_currentMusic.Init(protocol);
			_currentMusic.loop = true;
			_currentMusic.Play();
		}

		public void StopMusic()
		{
			if (_currentMusic == null)
				return;

			_currentMusic.Stop();
			_musicLifetime.Terminate();
			_currentMusic = null;
			_musicLifetime = null;
			//todo add fade
		}
	}
}