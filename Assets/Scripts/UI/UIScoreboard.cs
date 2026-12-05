
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PurrNet.Lobby;

public class UIScoreboard : MonoBehaviour
{
    [System.Serializable]
    public class Player
    {
        public string playerId;
        public string playerName;
        public Color playerColor = Color.white;

        [HideInInspector] public int wins;
    }

    [Header("Players")]
    [SerializeField] private List<Player> _players = new List<Player>();

    [Header("Scoreboard Settings")]
    [SerializeField] private int _winsToWin = 3;
    [SerializeField] private RectTransform _container;

    [Header("Prefabs")]
    [SerializeField] private GameObject _nameHolderPrefab;
    [SerializeField] private Sprite _stampHolderSprite;

    [Header("Stamp Prefab")]
    [SerializeField] private GameObject _stamp;

    [Header("Stamp Rendering")]
    [SerializeField] private RectTransform _stampEffectsPanel;

    [Header("Element Sizes")]
    [SerializeField] private float _nameHolderWidth = 200f;
    [SerializeField] private float _nameHolderHeight = 60f;
    [SerializeField] private float _stampHolderWidth = 70f;
    [SerializeField] private float _stampHolderHeight = 50f;

    [Header("Spacing")]
    [SerializeField] private float _spacing = 8f;
    [SerializeField] private float _rowAreaHeight = 450f;
    [SerializeField] private float _minRowSpacing = 12f;

    [Header("Automatic Scaling")]
    [SerializeField] private float _maxContentWidth = 1100f;
    [SerializeField] private float _minimumScale = 0.5f;

    [SerializeField] private Animator _panelAnimator;

    private List<Image[]> stampSlots = new List<Image[]>();
    private List<GameObject> spawnedStamps = new List<GameObject>();

    public bool MatchFinished { get; private set; }
    public int WinnerIndex { get; private set; } = -1;

    public bool PulledDown { get; private set; }

    private void Start()
    {
        if (_panelAnimator != null)
            _panelAnimator.StopPlayback();

        ConfigureRoundCount();
        GenerateScoreboard();
    }

    public void ConfigureRoundCount()
    {
        var lobby = GameLobbyManager.Instance != null
            ? GameLobbyManager.Instance.CurrentLobby
            : null;

        if (lobby != null &&
            lobby.lobbyData != null &&
            lobby.lobbyData.TryGetData(GameMetadata.RoundCountKey, out var lobbyRoundCount))
        {
            if (!int.TryParse(lobbyRoundCount, out var parsedLobbyRoundCount) ||
                parsedLobbyRoundCount < 1)
            {
                Debug.LogError($"Lobby has an invalid rounds-to-win value: '{lobbyRoundCount}'.");
                return;
            }

            _winsToWin = parsedLobbyRoundCount;
            return;
        }

        var localRoundCount = GameSettingsHolder.Instance?.CurrentGameSettings.RoundCount ?? 0;
        if (localRoundCount > 0)
        {
            _winsToWin = localRoundCount;
            return;
        }

        Debug.LogWarning("No rounds-to-win setting was found; using the scoreboard's configured default.");
    }

    public void PullDown()
    {
        PulledDown = true;

        if (_panelAnimator != null)
        {
            _panelAnimator.Play("ScoreTable");
        }
    }

    public void PullUp()
    {
        PulledDown = false;

        if (_panelAnimator != null)
        {
            _panelAnimator.Play("ScoreTableClose");
        }
    }

    public void GenerateScoreboard()
    {
        foreach (var stamp in spawnedStamps)
        {
            if (stamp != null)
            {
                Destroy(stamp);
            }
        }

        spawnedStamps.Clear();
        
        foreach (Transform child in _container)
        {
            Destroy(child.gameObject);
        }

        stampSlots.Clear();

        MatchFinished = false;
        WinnerIndex = -1;

        _winsToWin = Mathf.Max(1, _winsToWin);

        if (_players.Count == 0)
        {
            _container.sizeDelta = Vector2.zero;
            return;
        }

        var rowHeight = Mathf.Max(
            _nameHolderHeight,
            _stampHolderHeight
        );

        var totalWidth = _nameHolderWidth + _spacing +
                           _winsToWin * _stampHolderWidth +
                           Mathf.Max(0, _winsToWin - 1) * _spacing;

        var rowSpacing = _minRowSpacing;

        if (_players.Count > 1)
        {
            rowSpacing = Mathf.Max(
                _minRowSpacing,
                (_rowAreaHeight - _players.Count * rowHeight) /
                (_players.Count - 1)
            );
        }

        var totalHeight = _players.Count * rowHeight +
                            Mathf.Max(0, _players.Count - 1) * rowSpacing;
        
        _container.anchorMin = new Vector2(0.5f, 0.5f);
        _container.anchorMax = new Vector2(0.5f, 0.5f);
        _container.pivot = new Vector2(0.5f, 0.5f);
        _container.anchoredPosition = Vector2.zero;

        _container.sizeDelta = new Vector2(totalWidth, totalHeight);
        
        var scale = Mathf.Min(1f, _maxContentWidth / totalWidth);
        scale = Mathf.Max(_minimumScale, scale);

        _container.localScale = Vector3.one * scale;

        for (int p = 0; p < _players.Count; p++)
        {
            var player = _players[p];
            var y = -p * (rowHeight + rowSpacing);
            
            var nameObject = Instantiate(
                _nameHolderPrefab,
                _container,
                false
            );

            nameObject.name = "NameHolder_" + player.playerName;

            var nameRect = nameObject.GetComponent<RectTransform>();

            if (nameRect == null)
            {
                Debug.LogError("NameHolder prefab needs a RectTransform!", nameObject);
                Destroy(nameObject);
                continue;
            }

            nameRect.anchorMin = new Vector2(0, 1);
            nameRect.anchorMax = new Vector2(0, 1);
            nameRect.pivot = new Vector2(0, 1);

            nameRect.anchoredPosition = new Vector2(0, y);

            nameRect.sizeDelta = new Vector2(
                _nameHolderWidth,
                _nameHolderHeight
            );

            var nameText =
                nameObject.GetComponentInChildren<TextMeshProUGUI>(true);

            if (nameText == null)
            {
                Debug.LogError(
                    "NameHolder prefab has no TextMeshProUGUI child!",
                    nameObject
                );
            }
            else
            {
                nameText.text = player.playerName;
            }
            
            var playerSlots = new Image[_winsToWin];

            for (var i = 0; i < _winsToWin; i++)
            {
                var stampHolder = new GameObject(
                    "StampHolder_" + (i + 1),
                    typeof(RectTransform),
                    typeof(Image)
                );

                stampHolder.transform.SetParent(_container, false);

                var holderRect =
                    stampHolder.GetComponent<RectTransform>();

                holderRect.anchorMin = new Vector2(0, 1);
                holderRect.anchorMax = new Vector2(0, 1);
                holderRect.pivot = new Vector2(0, 1);

                var x = _nameHolderWidth + _spacing +
                          i * (_stampHolderWidth + _spacing);

                holderRect.anchoredPosition = new Vector2(x, y);

                holderRect.sizeDelta = new Vector2(
                    _stampHolderWidth,
                    _stampHolderHeight
                );

                var holderImage = stampHolder.GetComponent<Image>();
                holderImage.sprite = _stampHolderSprite;
                holderImage.color = Color.white;
                holderImage.preserveAspect = true;

                playerSlots[i] = holderImage;
            }

            stampSlots.Add(playerSlots);

            for (int win = 0; win < Mathf.Min(player.wins, _winsToWin); win++)
            {
                RenderWinStamp(p, win);
            }

            if (player.wins >= _winsToWin)
            {
                MatchFinished = true;
                WinnerIndex = p;
            }
        }
    }

    public void SetPlayersFromLobby(ILobby lobby)
    {
        if (lobby == null)
            return;

        var previousPlayers = new Dictionary<string, Player>();
        foreach (var player in _players)
        {
            if (!string.IsNullOrEmpty(player.playerId))
            {
                previousPlayers[player.playerId] = player;
            }
        }

        var lobbyPlayers = new List<Player>(lobby.players.Count);
        foreach (var lobbyPlayer in lobby.players)
        {
            if (lobbyPlayer == null || string.IsNullOrEmpty(lobbyPlayer.id)) continue;

            var displayName = lobbyPlayer.userData != null &&
                              lobbyPlayer.userData.TryGetData("PLAYER_DISPLAY_NAME", out var customName)
                ? customName
                : null;
            
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = lobbyPlayer.displayName;
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = "Player";
            }

            previousPlayers.TryGetValue(lobbyPlayer.id, out var previousPlayer);
            lobbyPlayers.Add(new Player
            {
                playerId = lobbyPlayer.id,
                playerName = displayName,
                playerColor = previousPlayer != null ? previousPlayer.playerColor : Color.white,
                wins = previousPlayer != null ? previousPlayer.wins : 0
            });
        }

        _players.Clear();
        _players.AddRange(lobbyPlayers);
    }

    public void AwardWinByPlayerId(string playerId)
    {
        var playerIndex = _players.FindIndex(player => player.playerId == playerId);
        if (playerIndex < 0)
        {
            Debug.LogWarning($"Scoreboard: No player with lobby ID '{playerId}' is registered.");
            return;
        }

        AwardWin(playerIndex);
    }

    public void SaveFinalStandings()
    {
        var settingsHolder = GameSettingsHolder.Instance;
        if (settingsHolder == null)
        {
            settingsHolder = new GameObject("GameSettingsHolder").AddComponent<GameSettingsHolder>();
        }

        settingsHolder.SetFinalStandings(
            _players
                .OrderByDescending(player => player.wins)
                .Select(player => player.playerName)
                .ToArray()
        );
    }

    public void AwardWin(int playerIndex)
    {
        if (MatchFinished)
            return;

        if (playerIndex < 0 || playerIndex >= _players.Count)
        {
            Debug.LogWarning("Scoreboard: Invalid player index!");
            return;
        }

        if (_stamp == null || _stampEffectsPanel == null)
        {
            Debug.LogError(
                "Scoreboard: Stamp prefab or Stamp Effects Panel is missing!"
            );
            return;
        }

        Player player = _players[playerIndex];

        if (player.wins >= _winsToWin)
            return;

        if (!RenderWinStamp(playerIndex, player.wins))
            return;

        player.wins++;

        Debug.Log(
            player.playerName + " now has " +
            player.wins + " wins!"
        );

        if (player.wins >= _winsToWin)
        {
            MatchFinished = true;
            WinnerIndex = playerIndex;

            Debug.Log(player.playerName + " wins the match!");
        }
    }

    private bool RenderWinStamp(int playerIndex, int winIndex)
    {
        if (_stamp == null || _stampEffectsPanel == null)
        {
            Debug.LogError(
                "Scoreboard: Stamp prefab or Stamp Effects Panel is missing!"
            );
            return false;
        }

        if (playerIndex < 0 || playerIndex >= stampSlots.Count ||
            winIndex < 0 || winIndex >= stampSlots[playerIndex].Length)
            return false;

        var slot = stampSlots[playerIndex][winIndex];
        if (slot == null) return false;

        var slotRect = slot.GetComponent<RectTransform>();
        var mainCanvas = _stampEffectsPanel.GetComponentInParent<Canvas>();

        Camera uiCamera = null;

        if (mainCanvas != null &&
            mainCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = mainCanvas.worldCamera;
        }

        // Convert holder center to screen coordinates
        var worldCenter = slotRect.TransformPoint(slotRect.rect.center);

        var screenPosition =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera,
                worldCenter
            );

        // Convert screen coordinates to panel coordinates
        Vector2 localPosition;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _stampEffectsPanel,
            screenPosition,
            uiCamera,
            out localPosition))
        {
            Debug.LogError("Scoreboard: Could not calculate stamp position!");
            return false;
        }

        // Instantiate stamp inside the effects panel
        var stampObject = Instantiate(
            _stamp,
            _stampEffectsPanel,
            false
        );

        spawnedStamps.Add(stampObject);

        var stampRect =
            stampObject.GetComponent<RectTransform>();

        if (stampRect == null)
        {
            Debug.LogError("Stamp prefab needs a RectTransform!");
            Destroy(stampObject);
            spawnedStamps.Remove(stampObject);
            return false;
        }

        // Position and size stamp over holder
        stampRect.anchorMin = new Vector2(0.5f, 0.5f);
        stampRect.anchorMax = new Vector2(0.5f, 0.5f);
        stampRect.pivot = new Vector2(0.5f, 0.5f);

        stampRect.anchoredPosition = localPosition;
        stampRect.sizeDelta = slotRect.rect.size;

        stampRect.localScale = Vector3.one;
        stampRect.localRotation = Quaternion.identity;

        // Draw stamp above other panel children
        stampObject.transform.SetAsLastSibling();

        var stampImage = stampObject.GetComponent<Image>();

        if (stampImage != null)
        {
            stampImage.enabled = true;
            stampImage.raycastTarget = false;
        }

        return true;
    }

    public void ResetScoreboard()
    {
        foreach (var player in _players)
            player.wins = 0;

        GenerateScoreboard();
    }
}
