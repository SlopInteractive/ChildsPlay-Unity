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
        if(!IsReady()) return false;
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
                OnError?.Invoke($"Failed to create lobby: {response.error}");
                return false;
            }
            
            SetLobby(response.lobby);
            return true;
        }
        catch(Exception e)
        {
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
        if(!IsReady()) return false;
        _isBusy = true;

        try
        {
            var response = await _lobbyProvider.JoinLobby(lobbyId);
            if(!response.success)
            {
                OnError?.Invoke($"Failed to join lobby: {response.error}");
                return false;
            }
            SetLobby(response.lobby);
            return true;
        }
        catch(Exception e)
        {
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
        if(!IsReady()) return false;
        _isBusy = true;

        try
        {
            var response = await _lobbyProvider.JoinLobbyByCode(lobbyCode);
            if(!response.success)
            {
                OnError?.Invoke($"Failed to join lobby via code: {response.error}");
                return false;
            }
            SetLobby(response.lobby);
            return true;
        } catch(Exception e)
        {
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
        try
        {
            var response = await _lobbyProvider.QueryLobbies(query);
            
            if(!response.success)
            {
                OnError?.Invoke($"Failed to query lobbies: {response.error}");
                return new List<LobbyInfo>();
            }
            
            return response.lobbies;
        } catch(Exception e)
        {
            OnError?.Invoke($"Failed to query lobbies: {e.Message}");
            return new List<LobbyInfo>();
        }
    }

    public void LeaveLobby()
    {
        if (CurrentLobby == null) return;
        
        UnsubscribeFromLobby();
        CurrentLobby.LeaveLobby();
        CurrentLobby = null;
        OnLobbyLeft?.Invoke();
    }
    
    public void SetLobbyJoinable(bool joinable)
    {
        if (!IsHost) return;
        
        CurrentLobby.SetIsLobbyJoinable(joinable);
        OnLobbyUpdated?.Invoke();
    }

    public void KickPlayer(IPlayer player)
    {
        if (!IsHost || player == null) return;
        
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
        OnPlayerJoined?.Invoke(player);
        OnLobbyUpdated?.Invoke();
    }
    
    private void HandlePlayerLeft(IPlayer player)
    {
        OnPlayerLeft?.Invoke(player);
        OnLobbyUpdated?.Invoke();
    }
    
    private void HandlePlayerUpdated(IPlayer player)
    {
        OnPlayerUpdated?.Invoke(player);
        OnLobbyUpdated?.Invoke();
    }
    
    private void HandleOwnerChanged(IPlayer newOwner)
    {
        OnOwnerChanged?.Invoke(newOwner);
        OnLobbyUpdated?.Invoke();
    }

    private void HandleLobbyDestroyed()
    {
        UnsubscribeFromLobby();
        CurrentLobby = null;
        
        OnLobbyDestroyed?.Invoke();
        OnLobbyLeft?.Invoke();
    }
    
    private bool IsReady()
    {
        if (_lobbyProvider == null)
        {
            OnError?.Invoke("Lobby provider is not set.");
            return false;
        }
        
        if(_isBusy || CurrentLobby != null)
        {
            return false;
        }

        return true;
    }
}
