using System.Threading.Tasks;
using UnityEngine;
#if PURR_SERVICES
using System.Collections.Generic;
using PurrNet.Services;
#endif

namespace PurrNet.Lobby.PurrNet
{
    [ProviderDependency("dev.purrnet.services", "PurrServices")]
    [CreateAssetMenu(menuName = "PurrLobby/PurrNet/Lobby Provider", order = -201)]
    public class PurrNetLobbyProvider : LobbyProvider
    {
        [SerializeField] private int _maxPlayers = 4;
        [SerializeField] private PurrNetSessionProvider _sessionProvider;

        public override int maxPlayer => _maxPlayers;

#if PURR_SERVICES
        private bool _initialized;
        private readonly System.Threading.SemaphoreSlim _initializationLock =
            new System.Threading.SemaphoreSlim(1, 1);

        public override async Task Initialize()
        {
            var services = PurrServices.instance;
            if (_initialized && services.auth.isAuthenticated &&
                !string.IsNullOrWhiteSpace(services.auth.playerId))
                return;

            await _initializationLock.WaitAsync();
            try
            {
                services = PurrServices.instance;
                if (_initialized && services.auth.isAuthenticated &&
                    !string.IsNullOrWhiteSpace(services.auth.playerId))
                    return;

                if (_sessionProvider == null)
                    throw new System.InvalidOperationException("PurrNet session provider is not set.");

                await _sessionProvider.LoginAsGuest();
                if (!services.auth.isAuthenticated ||
                    string.IsNullOrWhiteSpace(services.auth.playerId))
                {
                    throw new System.InvalidOperationException(
                        "PurrNet lobby operations require an authenticated session with a player ID.");
                }

                UnityEngine.Debug.Log($"[LobbyTrace] PurrNet lobby provider initialized: authenticated={services.auth.isAuthenticated}, playerId='{services.auth.playerId}'");
                _initialized = true;
            }
            finally
            {
                _initializationLock.Release();
            }
        }

        public override async Task<LobbyResponse> CreateLobby(LobbySettings settings)
        {
            await Initialize();
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet CreateAsync: name='{settings.name}', maxPlayers={settings.maxPlayers}, visibility={settings.visibility}, playerId='{PurrServices.instance.auth.playerId}'");
            var services = PurrServices.instance;

            var result = await services.lobbies.CreateAsync(new CreateLobbyOptions
            {
                maxPlayers = settings.maxPlayers,
                visibility = settings.visibility == LobbyVisibility.Public ?
                    global::PurrNet.Services.LobbyVisibility.Public :
                    global::PurrNet.Services.LobbyVisibility.Private,
                name = settings.name,
                metadata = settings.metadata
            });

            if (result.success)
                services.activePlayerToken = result.playerToken;
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet CreateAsync result: success={result.success}, lobbyId='{result.lobby.id}', error='{result.error ?? ""}'");

            var response = new LobbyResponse
            {
                error = result.error,
                success = result.success,
                lobby = result.success ? new PurrNetLobby(services.lobbies, result.lobby, result.playerToken, isLocalHost: true) : null
            };

            return response;
        }

        public override async Task<LobbyResponse> JoinLobby(string lobbyId)
        {
            await Initialize();
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet JoinAsync: lobbyId='{lobbyId}', playerId='{PurrServices.instance.auth.playerId}'");
            var result = await PurrServices.instance.lobbies.JoinAsync(lobbyId);
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet JoinAsync result: success={result.success}, lobbyId='{result.lobbyId ?? "<null>"}', error='{result.error ?? ""}'");
            return await PollAndWrap(result);
        }

        public override async Task<LobbyResponse> JoinLobbyByCode(string code)
        {
            await Initialize();
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet JoinByCodeAsync requested: playerId='{PurrServices.instance.auth.playerId}'");
            var result = await PurrServices.instance.lobbies.JoinByCodeAsync(code);
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet JoinByCodeAsync result: success={result.success}, lobbyId='{result.lobbyId ?? "<null>"}', error='{result.error ?? ""}'");
            return await PollAndWrap(result);
        }

        public override async Task<LobbyResponse> JoinRandom(LobbyQuery query = null)
        {
            await Initialize();
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet QuickJoinAsync requested: playerId='{PurrServices.instance.auth.playerId}'");
            var result = await PurrServices.instance.lobbies.QuickJoinAsync(ToServicesQuery(query));
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet QuickJoinAsync result: success={result.success}, lobbyId='{result.lobbyId ?? "<null>"}', error='{result.error ?? ""}'");
            return await PollAndWrap(result);
        }

        private async Task<LobbyResponse> PollAndWrap(JoinResult result)
        {
            if (!result.success)
                return LobbyResponse.Failure(result.error);

            var services = PurrServices.instance;
            services.activePlayerToken = result.playerToken;

            var snapshot = await services.lobbies.PollAsync(result.lobbyId);
            if (!snapshot.success)
            {
                UnityEngine.Debug.LogError($"[LobbyTrace] Initial lobby snapshot failed: lobbyId='{result.lobbyId}', error='{snapshot.error}'");
                return LobbyResponse.Failure(snapshot.error);
            }

            UnityEngine.Debug.Log($"[LobbyTrace] Initial lobby snapshot received: lobbyId='{result.lobbyId}', players={snapshot.snapshot.players?.Count.ToString() ?? "<null>"}");
            var lobby = new PurrNetLobby(services.lobbies, snapshot.snapshot.lobby, result.playerToken);
            return LobbyResponse.Success(lobby);
        }

        public override async Task<LobbyCollectionResponse> QueryLobbies(LobbyQuery query = null)
        {
            await Initialize();
            var services = PurrServices.instance;
            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet ListAsync requested: playerId='{services.auth.playerId}'");
            var result = await services.lobbies.ListAsync(ToServicesQuery(query));

            if (!result.success)
            {
                UnityEngine.Debug.LogError($"[LobbyTrace] PurrNet ListAsync failed: {result.error}");
                return LobbyCollectionResponse.Failure(result.error);
            }

            var lobbies = new List<LobbyInfo>();

            for (int i = 0; i < result.lobbies.Count; i++)
            {
                var l = result.lobbies[i];
                lobbies.Add(new LobbyInfo
                {
                    id = l.id,
                    name = l.name,
                    code = l.code,
                    playerCount = l.playerCount,
                    maxPlayers = l.maxPlayers,
                    joinable = l.joinable,
                    metadata = l.metadata
                });
            }

            UnityEngine.Debug.Log($"[LobbyTrace] PurrNet ListAsync succeeded: count={lobbies.Count}, lobbies={FormatLobbyInfos(lobbies)}");
            return LobbyCollectionResponse.Success(lobbies);
        }

        private static string FormatLobbyInfos(List<LobbyInfo> lobbies)
        {
            var result = new System.Text.StringBuilder("[");
            for (var i = 0; i < lobbies.Count; i++)
            {
                if (i > 0)
                    result.Append(", ");
                result.Append(lobbies[i].id);
                result.Append(":");
                result.Append(lobbies[i].playerCount);
                result.Append("/");
                result.Append(lobbies[i].maxPlayers);
            }

            return result.Append(']').ToString();
        }

        private static global::PurrNet.Services.LobbyQuery ToServicesQuery(LobbyQuery query)
        {
            if (query == null) return null;

            var sq = new global::PurrNet.Services.LobbyQuery();

            if (query.stringFilters != null)
            {
                foreach (var f in query.stringFilters)
                    sq.AddStringFilter(f.key, ToServicesOp(f.op), f.value);
            }

            if (query.numericalFilters != null)
            {
                foreach (var f in query.numericalFilters)
                    sq.AddNumericalFilter(f.key, ToServicesOp(f.op), f.value);
            }

            if (query.nearValueSorts != null)
            {
                foreach (var ns in query.nearValueSorts)
                    sq.AddNearValueFilter(ns.key, ns.target);
            }

            if (query.slotsAvailable > 0)
                sq.SetSlotsAvailable(query.slotsAvailable);

            return sq;
        }

        private static LobbyComparison ToServicesOp(FilterComparison op)
        {
            switch (op)
            {
                case FilterComparison.Equal: return LobbyComparison.Equal;
                case FilterComparison.NotEqual: return LobbyComparison.NotEqual;
                case FilterComparison.LessThan: return LobbyComparison.LessThan;
                case FilterComparison.GreaterThan: return LobbyComparison.GreaterThan;
                case FilterComparison.LessThanOrEqual: return LobbyComparison.LessThanOrEqual;
                case FilterComparison.GreaterThanOrEqual: return LobbyComparison.GreaterThanOrEqual;
                default: return LobbyComparison.Equal;
            }
        }
#else
        private const string MissingServicesError =
            "PurrServices is not installed. Install it from this provider's inspector.";

        public override Task<LobbyResponse> CreateLobby(LobbySettings settings) =>
            Task.FromResult(LobbyResponse.Failure(MissingServicesError));

        public override Task<LobbyResponse> JoinLobby(string lobbyId) =>
            Task.FromResult(LobbyResponse.Failure(MissingServicesError));

        public override Task<LobbyResponse> JoinLobbyByCode(string code) =>
            Task.FromResult(LobbyResponse.Failure(MissingServicesError));

        public override Task<LobbyResponse> JoinRandom(LobbyQuery query = null) =>
            Task.FromResult(LobbyResponse.Failure(MissingServicesError));

        public override Task<LobbyCollectionResponse> QueryLobbies(LobbyQuery query = null) =>
            Task.FromResult(LobbyCollectionResponse.Failure(MissingServicesError));
#endif
    }
}
