using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PurrNet.Lobby;
using UnityEngine;

public class GameLobbyManager : MonoBehaviour
{
    public static GameLobbyManager Instance { get; private set; }
    
    [SerializeField] private LobbyProvider _lobbyProvider;
    
    public ILobby CurrentLobby { get; private set; }
    
    public bool IsInLobby => CurrentLobby != null;
    public bool IsHost => CurrentLobby is { isOwner: true };
    
    public IReadOnlyList<IPlayer> Players => CurrentLobby?.players ?? new List<IPlayer>();
    
    public event Action<ILobby> OnLobbyJoined;
    public event Action OnLobbyLeft;
    public event Action OnLobbyUpdated;

    public event Action<IPlayer> OnPlayerJoined;
    public event Action<IPlayer> OnPlayerLeft;
    public event Action<IPlayer> OnPlayerUpdated;
    public event Action<IPlayer> OnOwnerChanged;
    
    public event Action OnLobbyDestroyed;
    public event Action<string> OnError;

    private bool _isBusy = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        UnsubscribeFromLobby();
    }

    public async Task<bool> CreateLobby(string lobbyName, int maxPlayers, LobbyVisibility visibility, Dictionary<string, string> meta)
    {
        Debug.Log($"[LobbyTrace] Create requested: name='{lobbyName}', maxPlayers={maxPlayers}, visibility={visibility}, metadataKeys={(meta == null ? "<null>" : string.Join(", ", meta.Keys))}");
        if(!IsReady())
        {
            Debug.LogWarning("[LobbyTrace] Create blocked because the lobby manager is not ready.");
            return false;
        }
        _isBusy = true;

        try
        {
            var response = await _lobbyProvider.CreateLobby(new LobbySettings
            {
                name = lobbyName,
                maxPlayers = maxPlayers,
                metadata = meta,
                visibility = visibility
            });
            
            if(!response.success)
            {
                Debug.LogError($"[LobbyTrace] Create failed: {response.error}");
                OnError?.Invoke($"Failed to create lobby: {response.error}");
                return false;
            }
            
            Debug.Log($"[LobbyTrace] Create provider succeeded; lobbyNull={response.lobby == null}");
            SetLobby(response.lobby);
            return true;
        }
        catch(Exception e)
        {
            Debug.LogException(e, this);
            OnError?.Invoke($"Failed to create lobby: {e.Message}");
            return false;
        }
        finally
        {
            _isBusy = false;
        }
    }

    public async Task<bool> JoinLobby(string lobbyId)
    {
        Debug.Log($"[LobbyTrace] Join requested: id='{lobbyId}'");
        if(!IsReady())
        {
            Debug.LogWarning($"[LobbyTrace] Join blocked: busy={_isBusy}, alreadyInLobby={CurrentLobby != null}");
            return false;
        }
        _isBusy = true;

        try
        {
            var response = await _lobbyProvider.JoinLobby(lobbyId);
            if(!response.success)
            {
                Debug.LogError($"[LobbyTrace] Join failed: id='{lobbyId}', error='{response.error}'");
                OnError?.Invoke($"Failed to join lobby: {response.error}");
                return false;
            }
            Debug.Log($"[LobbyTrace] Join provider succeeded: id='{lobbyId}', lobbyNull={response.lobby == null}");
            SetLobby(response.lobby);
            return true;
        }
        catch(Exception e)
        {
            Debug.LogException(e, this);
            OnError?.Invoke($"Failed to join lobby: {e.Message}");
            return false;
        }
        finally
        {
            _isBusy = false;
        }
    }
    
    public async Task<bool> JoinLobbyViaCode(string lobbyCode)
    {
        Debug.Log("[LobbyTrace] Join by code requested.");
        if(!IsReady())
        {
            Debug.LogWarning($"[LobbyTrace] Join by code blocked: busy={_isBusy}, alreadyInLobby={CurrentLobby != null}");
            return false;
        }
        _isBusy = true;

        try
        {
            var response = await _lobbyProvider.JoinLobbyByCode(lobbyCode);
            if(!response.success)
            {
                Debug.LogError($"[LobbyTrace] Join by code failed: {response.error}");
                OnError?.Invoke($"Failed to join lobby via code: {response.error}");
                return false;
            }
            Debug.Log($"[LobbyTrace] Join by code provider succeeded; lobbyNull={response.lobby == null}");
            SetLobby(response.lobby);
            return true;
        } catch(Exception e)
        {
            Debug.LogException(e, this);
            OnError?.Invoke($"Failed to join lobby via code: {e.Message}");
            return false;
        }
        finally
        {
            _isBusy = false;
        }
    }

    public async Task<IReadOnlyList<LobbyInfo>> QueryLobbies(LobbyQuery query = null)
    {
        Debug.Log($"[LobbyTrace] Query requested: provider='{(_lobbyProvider != null ? _lobbyProvider.name : "<null>")}'");
        try
        {
            var response = await _lobbyProvider.QueryLobbies(query);
            
            if(!response.success)
            {
                Debug.LogError($"[LobbyTrace] Query failed: {response.error}");
                OnError?.Invoke($"Failed to query lobbies: {response.error}");
                return new List<LobbyInfo>();
            }
            
            Debug.Log($"[LobbyTrace] Query succeeded: count={(response.lobbies != null ? response.lobbies.Count : 0)}, lobbies={FormatLobbies(response.lobbies)}");
            return response.lobbies;
        } catch(Exception e)
        {
            Debug.LogException(e, this);
            OnError?.Invoke($"Failed to query lobbies: {e.Message}");
            return new List<LobbyInfo>();
        }
    }

    public void LeaveLobby()
    {
        if (CurrentLobby == null) return;
        
        Debug.Log($"[LobbyTrace] Leaving lobby: id='{CurrentLobby.id}', players={FormatPlayers(CurrentLobby.players)}");
        UnsubscribeFromLobby();
        CurrentLobby.LeaveLobby();
        CurrentLobby = null;
        OnLobbyLeft?.Invoke();
    }
    
    public void SetLobbyJoinable(bool joinable)
    {
        if (!IsHost) return;
        
        Debug.Log($"[LobbyTrace] Set lobby joinable: lobby='{CurrentLobby.id}', joinable={joinable}");
        CurrentLobby.SetIsLobbyJoinable(joinable);
        OnLobbyUpdated?.Invoke();
    }

    public void KickPlayer(IPlayer player)
    {
        if (!IsHost || player == null) return;
        
        Debug.Log($"[LobbyTrace] Kick requested: lobby='{CurrentLobby.id}', player='{player.id}'");
        CurrentLobby.KickPlayer(player);
    }

    private void SetLobby(ILobby lobby)
    {
        if (lobby == null)
        {
            OnError?.Invoke("Lobby is null.");
            return;
        }

        LeaveLobby();
        CurrentLobby = lobby;

        Debug.Log($"[LobbyTrace] Set lobby: id='{CurrentLobby.id}', local='{CurrentLobby.localPlayer?.id ?? "<null>"}', owner='{CurrentLobby.owner?.id ?? "<null>"}', players={FormatPlayers(CurrentLobby.players)}");
        CurrentLobby.onPlayerJoined += HandlePlayerJoined;
        CurrentLobby.onPlayerLeft += HandlePlayerLeft;
        CurrentLobby.onPlayerUpdated += HandlePlayerUpdated;
        CurrentLobby.onOwnerChanged += HandleOwnerChanged;
        CurrentLobby.onLobbyDestroyed += HandleLobbyDestroyed;

        OnLobbyJoined?.Invoke(lobby);
    }
    
    private void UnsubscribeFromLobby()
    {
        if (CurrentLobby == null) return;
        
        CurrentLobby.onPlayerJoined -= HandlePlayerJoined;
        CurrentLobby.onPlayerLeft -= HandlePlayerLeft;
        CurrentLobby.onPlayerUpdated -= HandlePlayerUpdated;
        CurrentLobby.onOwnerChanged -= HandleOwnerChanged;
        CurrentLobby.onLobbyDestroyed -= HandleLobbyDestroyed;
    }

    private void HandlePlayerJoined(IPlayer player)
    {
        Debug.Log($"[LobbyTrace] Player joined: id='{player?.id ?? "<null>"}', ready={player?.isReady}, players={FormatPlayers(CurrentLobby?.players)}");
        OnPlayerJoined?.Invoke(player);
        OnLobbyUpdated?.Invoke();
    }
    
    private void HandlePlayerLeft(IPlayer player)
    {
        Debug.Log($"[LobbyTrace] Player left: id='{player?.id ?? "<null>"}', players={FormatPlayers(CurrentLobby?.players)}");
        OnPlayerLeft?.Invoke(player);
        OnLobbyUpdated?.Invoke();
    }
    
    private void HandlePlayerUpdated(IPlayer player)
    {
        Debug.Log($"[LobbyTrace] Player updated: id='{player?.id ?? "<null>"}', ready={player?.isReady}");
        OnPlayerUpdated?.Invoke(player);
        OnLobbyUpdated?.Invoke();
    }
    
    private void HandleOwnerChanged(IPlayer newOwner)
    {
        Debug.Log($"[LobbyTrace] Owner changed: id='{newOwner?.id ?? "<null>"}'");
        OnOwnerChanged?.Invoke(newOwner);
        OnLobbyUpdated?.Invoke();
    }

    private void HandleLobbyDestroyed()
    {
        Debug.LogWarning($"[LobbyTrace] Lobby destroyed: id='{CurrentLobby?.id ?? "<null>"}'");
        UnsubscribeFromLobby();
        CurrentLobby = null;
        
        OnLobbyDestroyed?.Invoke();
        OnLobbyLeft?.Invoke();
    }
    
    private bool IsReady()
    {
        if (_lobbyProvider == null)
        {
            Debug.LogError("[LobbyTrace] Lobby provider is not set.");
            OnError?.Invoke("Lobby provider is not set.");
            return false;
        }
        
        if(_isBusy || CurrentLobby != null)
        {
            Debug.LogWarning($"[LobbyTrace] Lobby manager unavailable: busy={_isBusy}, alreadyInLobby={CurrentLobby != null}");
            return false;
        }

        return true;
    }

    private static string FormatPlayers(IReadOnlyList<IPlayer> players)
    {
        if (players == null)
            return "<null>";

        var result = new System.Text.StringBuilder("[");
        for (var i = 0; i < players.Count; i++)
        {
            if (i > 0)
                result.Append(", ");
            result.Append(players[i]?.id ?? "<null>");
            result.Append(":ready=");
            result.Append(players[i]?.isReady);
        }

        return result.Append(']').ToString();
    }

    private static string FormatLobbies(IReadOnlyList<LobbyInfo> lobbies)
    {
        if (lobbies == null)
            return "<null>";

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
}
