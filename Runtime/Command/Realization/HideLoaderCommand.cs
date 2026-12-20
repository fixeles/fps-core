using System.Threading;
using Cysharp.Threading.Tasks;
using FPS.UI;
using VContainer;

namespace FPS
{
    public class HideLoaderCommand : AsyncCommand
    {
        private readonly IUIService _uiService;
        private CommandQueue _commandQueue;

        [Inject]
        public HideLoaderCommand(IUIService uiService)
        {
            _uiService = uiService;
        }

        public Command WithParams(CommandQueue commandQueue)
        {
            _commandQueue = commandQueue;
            return this;
        }

        public override async UniTask Do(CancellationToken token)
        {
            if (_uiService.TryGet(out UILoaderWindow window))
                await window.Close();

            _commandQueue.ClearSubscriptions();
            Status = CommandStatus.Success;
            _commandQueue = null;
        }
    }
}