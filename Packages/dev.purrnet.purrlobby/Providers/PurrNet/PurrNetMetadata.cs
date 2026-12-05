#if PURR_SERVICES
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PurrNet.Services;

namespace PurrNet.Lobby.PurrNet
{
    public class PurrNetMetadata : LobbyMetadataBase
    {
        private readonly LobbyService _service;
        private readonly string _lobbyId;
        private readonly bool _isPlayerMetadata;
        private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);

        public PurrNetMetadata(LobbyService service, string lobbyId, bool isPlayerMetadata)
        {
            _service = service;
            _lobbyId = lobbyId;
            _isPlayerMetadata = isPlayerMetadata;
        }

        protected override void PushChange(string key, string value)
        {
            PushSnapshot().Forget("[PurrNetMetadata] Metadata update failed");
        }

        protected override void PushChanges(IReadOnlyList<KeyValuePair<string, string>> changes)
        {
            PushSnapshot().Forget("[PurrNetMetadata] Metadata update failed");
        }

        private async Task PushSnapshot()
        {
            await _writeLock.WaitAsync();
            try
            {
                var full = new Dictionary<string, string>(Snapshot());
                var result = _isPlayerMetadata
                    ? await _service.SetPlayerMetadataAsync(_lobbyId, full)
                    : await _service.SetMetadataAsync(_lobbyId, full);

                if (!result.success)
                    throw new System.InvalidOperationException(result.error);
            }
            finally
            {
                _writeLock.Release();
            }
        }
    }
}
#endif
