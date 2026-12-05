#if PURR_SERVICES
using System;
using System.Collections.Generic;
using PurrNet.Services;

namespace PurrNet.Lobby.PurrNet
{
    public class PurrNetLobby : LobbyBase<PurrNetPlayer>, IDisposable
    {
        public override string id => _lastData.id;

        public override string joinCode => _lastData.code;

        public override int maxPlayers => _lastData.maxPlayers;

        public override IMetadata lobbyData => _metadata;

        public override bool isLobbyJoinable => _lastData.joinable;

        public override ILobbyChat chat => _chat;

        private readonly LobbyService _service;

        private readonly PurrNetChat _chat;

        private LobbyData _lastData;

        private string _localPlayerId;
        private readonly bool _isLocalHost;

        private readonly LobbyConnection _connection;

        private readonly PurrNetMetadata _metadata;

        private bool _disposed;

        public PurrNetLobby(LobbyService service, LobbyData data, string playerToken, bool isLocalHost = false)
        {
            _localPlayerId = PurrServices.instance.auth.playerId;
            _isLocalHost = isLocalHost;
            if (string.IsNullOrEmpty(_localPlayerId) && _isLocalHost)
                _localPlayerId = data.hostPlayerId;

            _service = service;
            _lastData = data;
            _connection = _service.Connect(data.id, playerToken);
            _metadata = new PurrNetMetadata(service, data.id, false);
            _chat = new PurrNetChat(_connection, this);
            _connection.onDestroyed += OnLobbyDestroyed;
            _connection.onKicked += OnLobbyDestroyed;
            _connection.onSnapshot += OnLobbySnapshot;
            _connection.onPlayerMetadataUpdated += OnPlayerMetadataUpdated;
            _connection.onMetadataUpdated += OnMetadataUpdated;
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet lobby created: lobby='{id}', localPlayer='{_localPlayerId}'");
        }

        private void OnMetadataUpdated(Dictionary<string, string> metadata)
        {
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet lobby metadata updated: lobby='{id}', keys={FormatMetadataKeys(metadata)}");
            _metadata.ReplaceFrom(metadata);
        }

        private void OnPlayerMetadataUpdated(string playerId, Dictionary<string, string> metadata)
        {
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet player metadata updated: lobby='{id}', player='{playerId}', keys={FormatMetadataKeys(metadata)}");
            if (!TryGetPlayerInternal(playerId, out var player))
            {
                UnityEngine.Debug.LogWarning($"[LobbyTrace] Metadata update received for unknown player: lobby='{id}', player='{playerId}'");
                return;
            }

            player.GetMetadata().ReplaceFrom(metadata);
        }

        private void OnLobbySnapshot(LobbySnapshot snapshot)
        {
            var authenticatedPlayerId = PurrServices.instance.auth.playerId;
            if (!string.IsNullOrEmpty(authenticatedPlayerId))
                _localPlayerId = authenticatedPlayerId;

            _lastData = snapshot.lobby;
            if (string.IsNullOrEmpty(_localPlayerId) && _isLocalHost)
                _localPlayerId = _lastData.hostPlayerId;

            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet snapshot received: lobby='{id}', playerCount={snapshot.players?.Count.ToString() ?? "<null>"}, localPlayer='{_localPlayerId}', players={FormatSnapshotPlayers(snapshot.players)}");

            if (snapshot.metadata != null)
                _metadata.ReplaceFrom(snapshot.metadata);

            _removedScratch.Clear();
            for (int i = 0; i < playerList.Count; i++)
            {
                var existing = playerList[i];
                bool found = false;

                for (var j = 0; j < snapshot.players.Count; j++)
                {
                    var p = snapshot.players[j];
                    if (existing.id == p.id)
                    {
                        found = true;
                        if (existing.Update(p))
                        {
                            RaisePlayerUpdated(existing);
                        }
                        ApplyPlayerMetadataFromSnapshot(existing, snapshot);
                        break;
                    }
                }

                if (!found)
                    _removedScratch.Add(existing.id);
            }

            for (int i = 0; i < _removedScratch.Count; i++)
                RemovePlayer(_removedScratch[i], out _);
            _removedScratch.Clear();

            for (var j = 0; j < snapshot.players.Count; j++)
            {
                var p = snapshot.players[j];
                if (TryGetPlayerInternal(p.id, out _))
                    continue;

                var player = new PurrNetPlayer(_service, id);
                player.Update(p);

                ApplyPlayerMetadataFromSnapshot(player, snapshot);

                AddPlayer(player, isLocal: player.id == _localPlayerId);
            }

            localPlayerInternal = !string.IsNullOrEmpty(_localPlayerId) &&
                                  TryGetPlayerInternal(_localPlayerId, out var localPlayer)
                ? localPlayer
                : null;

            var newOwner = TryGetPlayerInternal(_lastData.hostPlayerId, out var host) ? host : null;
            if (newOwner != ownerInternal)
                SetOwner(newOwner);

            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet roster applied: lobby='{id}', playerCount={playerList.Count}, localFound={localPlayerInternal != null}, owner='{ownerInternal?.id ?? "<null>"}'");
        }

        private static string FormatSnapshotPlayers(IReadOnlyList<LobbyPlayer> players)
        {
            if (players == null)
                return "<null>";

            var result = new System.Text.StringBuilder("[");
            for (var i = 0; i < players.Count; i++)
            {
                if (i > 0)
                    result.Append(", ");
                result.Append(players[i].id);
            }

            return result.Append(']').ToString();
        }

        private static string FormatMetadataKeys(Dictionary<string, string> metadata)
        {
            if (metadata == null)
                return "<null>";

            return "[" + string.Join(", ", metadata.Keys) + "]";
        }

        private readonly List<string> _removedScratch = new();

        private static void ApplyPlayerMetadataFromSnapshot(PurrNetPlayer player, LobbySnapshot snapshot)
        {
            if (snapshot.playerMetadata == null)
                return;

            if (snapshot.playerMetadata.TryGetValue(player.id, out var meta) && meta != null)
                player.GetMetadata().ReplaceFrom(meta);
        }

        private void OnLobbyDestroyed()
        {
            UnityEngine.Debug.LogWarning($"[LobbyTrace] PurrNet lobby ended: lobby='{id}'");
            RaiseLobbyDestroyed();
            Dispose();
        }

        public override void KickPlayer(IPlayer player)
        {
            if (!isOwner)
                return;
            _service.KickAsync(_lastData.id, player.id).Forget("[PurrNetLobby] Kick failed");
        }

        public override void SetIsLobbyJoinable(bool isJoinable)
        {
            if (!isOwner)
                return;
            _lastData.joinable = isJoinable;
            _service.SetJoinableAsync(_lastData.id, isJoinable).Forget("[PurrNetLobby] SetJoinable failed");
        }

        public override void LeaveLobby()
        {
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet leave requested: lobby='{id}', localPlayer='{_localPlayerId}'");
            _service.LeaveAsync(_lastData.id).Forget("[PurrNetLobby] Leave failed");
            Dispose();
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet lobby disposed: lobby='{id}', localPlayer='{_localPlayerId}'");

            _connection.onDestroyed -= OnLobbyDestroyed;
            _connection.onKicked -= OnLobbyDestroyed;
            _connection.onSnapshot -= OnLobbySnapshot;
            _connection.onPlayerMetadataUpdated -= OnPlayerMetadataUpdated;
            _connection.onMetadataUpdated -= OnMetadataUpdated;
            _chat.Dispose();
            _connection.Disconnect();
        }
    }
}
#endif
