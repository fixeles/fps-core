using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Lifetimes;
using Lifetime = JetBrains.Lifetimes.Lifetime;
using UnityEngine;
using VContainer;

namespace FPS
{
	public class CommandQueue
	{
		public delegate void ProgressDelegate(float progress);

		public event ProgressDelegate ProgressUpdateEvent;

		private readonly Queue<Command> _queue = new();

		private readonly CancellationTokenSource _cts;
		private readonly LifetimeDefinition _lifetimeDefinition = new();

		public Lifetime Lifetime => _lifetimeDefinition.Lifetime;

		[Inject]
		public CommandQueue(RuntimeDispatcher runtimeDispatcher)
		{
			_cts = CancellationTokenSource.CreateLinkedTokenSource(runtimeDispatcher.CancellationToken);
		}

		public void Enqueue(Command command)
		{
			_queue.Enqueue(command);
		}

		public async UniTaskVoid Execute()
		{
			var token = _cts.Token;
			float commandsCount = _queue.Count;
			while (_queue.Count > 0)
			{
				var command = _queue.Dequeue();
				Debug.Log(command.Name);
				switch (command)
				{
					case SyncCommand syncCommand:
						syncCommand.Do();
						await UniTask.Yield();
						break;

					case AsyncCommand asyncCommand:
						await asyncCommand.Do(token);
						break;
				}

				if (token.IsCancellationRequested)
				{
					Complete();
					return;
				}

				Debug.Log(command.Status);
				ProgressUpdateEvent?.Invoke((commandsCount - _queue.Count) / commandsCount);
			}

			Complete();
		}

		private void Complete()
		{
			_lifetimeDefinition.Terminate();
			Dispose();
		}

		private void Dispose()
		{
			_cts.Dispose();
		}
	}
}