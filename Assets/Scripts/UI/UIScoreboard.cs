
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIScoreboard : MonoBehaviour
{
    [System.Serializable]
    public class Player
    {
        public string playerName;
        public Color playerColor = Color.white;

        [HideInInspector] public int wins;
    }

    [Header("Players")]
    [SerializeField] private List<Player> _players = new List<Player>();

    [Header("Scoreboard Settings")]
    [SerializeField] private int _winsToWin = 3;
    [SerializeField] private RectTransform _container;

    [Header("Sprites")]
    [SerializeField] private Sprite _nameHolderSprite;
    [SerializeField] private Sprite _stampHolderSprite;

    [Header("Stamp Prefab")]
    [SerializeField] private GameObject _stamp;

    [Header("Stamp Rendering")]
    [SerializeField] private RectTransform _stampEffectsPanel;

    [Header("Text Settings")]
    [SerializeField] private TMP_FontAsset _font;
    [SerializeField] private float _fontSize = 24f;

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
    
    public bool PulledDown { get; private set; } = false;

    private void Start()
    {
        _panelAnimator.StopPlayback();
        GenerateScoreboard();
    }

    public void PullDown()
    {
        PulledDown = true;
        _panelAnimator.Play("ScoreTable");
    }    
    
    public void PullUp()
    { 
        _panelAnimator.Play("ScoreTableClose");
        PulledDown = false;
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            AwardWin(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            AwardWin(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            AwardWin(2);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            AwardWin(3);
    }

    public void GenerateScoreboard()
    {
        if (_container == null)
        {
            Debug.LogError("Scoreboard: Container has not been assigned!");
            return;
        }

        if (_stamp == null)
        {
            Debug.LogError("Scoreboard: Stamp prefab has not been assigned!");
            return;
        }

        if (_stampEffectsPanel == null)
        {
            Debug.LogError("Scoreboard: Stamp Effects Panel has not been assigned!");
            return;
        }

        // Remove previously spawned stamps
        foreach (GameObject stamp in spawnedStamps)
        {
            if (stamp != null)
                Destroy(stamp);
        }

        spawnedStamps.Clear();

        // Clear old scoreboard elements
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

        float rowHeight = Mathf.Max(
            _nameHolderHeight,
            _stampHolderHeight
        );

        float totalWidth = _nameHolderWidth + _spacing +
                           _winsToWin * _stampHolderWidth +
                           Mathf.Max(0, _winsToWin - 1) * _spacing;

        float rowSpacing = _minRowSpacing;

        if (_players.Count > 1)
        {
            rowSpacing = Mathf.Max(
                _minRowSpacing,
                (_rowAreaHeight - _players.Count * rowHeight) /
                (_players.Count - 1)
            );
        }

        float totalHeight = _players.Count * rowHeight +
                            Mathf.Max(0, _players.Count - 1) * rowSpacing;

        // Center container
        _container.anchorMin = new Vector2(0.5f, 0.5f);
        _container.anchorMax = new Vector2(0.5f, 0.5f);
        _container.pivot = new Vector2(0.5f, 0.5f);
        _container.anchoredPosition = Vector2.zero;

        _container.sizeDelta = new Vector2(totalWidth, totalHeight);

        // Automatic scaling
        float scale = Mathf.Min(1f, _maxContentWidth / totalWidth);
        scale = Mathf.Max(_minimumScale, scale);

        _container.localScale = Vector3.one * scale;

        for (int p = 0; p < _players.Count; p++)
        {
            Player player = _players[p];
            player.wins = 0;

            float y = -p * (rowHeight + rowSpacing);

            // NAME HOLDER
            GameObject nameObject = new GameObject(
                "NameHolder_" + player.playerName,
                typeof(RectTransform),
                typeof(Image)
            );

            nameObject.transform.SetParent(_container, false);

            RectTransform nameRect = nameObject.GetComponent<RectTransform>();

            nameRect.anchorMin = new Vector2(0, 1);
            nameRect.anchorMax = new Vector2(0, 1);
            nameRect.pivot = new Vector2(0, 1);
            nameRect.anchoredPosition = new Vector2(0, y);

            nameRect.sizeDelta = new Vector2(
                _nameHolderWidth,
                _nameHolderHeight
            );

            Image nameImage = nameObject.GetComponent<Image>();
            nameImage.sprite = _nameHolderSprite;
            nameImage.color = Color.white;
            nameImage.preserveAspect = true;

            // PLAYER NAME TEXT
            GameObject textObject = new GameObject(
                "PlayerName",
                typeof(RectTransform),
                typeof(TextMeshProUGUI)
            );

            textObject.transform.SetParent(nameObject.transform, false);
            textObject.transform.SetAsLastSibling();

            RectTransform textRect = textObject.GetComponent<RectTransform>();

            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(8, 4);
            textRect.offsetMax = new Vector2(-8, -4);

            TextMeshProUGUI nameText =
                textObject.GetComponent<TextMeshProUGUI>();

            nameText.text = player.playerName;
            nameText.font = _font;
            nameText.fontSize = _fontSize;
            nameText.color = player.playerColor;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.raycastTarget = false;

            // STAMP HOLDERS
            Image[] playerSlots = new Image[_winsToWin];

            for (int i = 0; i < _winsToWin; i++)
            {
                GameObject stampHolder = new GameObject(
                    "StampHolder_" + (i + 1),
                    typeof(RectTransform),
                    typeof(Image)
                );

                stampHolder.transform.SetParent(_container, false);

                RectTransform holderRect =
                    stampHolder.GetComponent<RectTransform>();

                holderRect.anchorMin = new Vector2(0, 1);
                holderRect.anchorMax = new Vector2(0, 1);
                holderRect.pivot = new Vector2(0, 1);

                float x = _nameHolderWidth + _spacing +
                          i * (_stampHolderWidth + _spacing);

                holderRect.anchoredPosition = new Vector2(x, y);

                holderRect.sizeDelta = new Vector2(
                    _stampHolderWidth,
                    _stampHolderHeight
                );

                Image holderImage = stampHolder.GetComponent<Image>();
                holderImage.sprite = _stampHolderSprite;
                holderImage.color = Color.white;
                holderImage.preserveAspect = true;

                playerSlots[i] = holderImage;
            }

            stampSlots.Add(playerSlots);
        }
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

        Image slot = stampSlots[playerIndex][player.wins];

        if (slot == null)
            return;

        RectTransform slotRect = slot.GetComponent<RectTransform>();

        // Get the Canvas camera
        Canvas mainCanvas = _stampEffectsPanel.GetComponentInParent<Canvas>();

        Camera uiCamera = null;

        if (mainCanvas != null &&
            mainCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = mainCanvas.worldCamera;
        }

        // Convert holder center to screen coordinates
        Vector3 worldCenter = slotRect.TransformPoint(slotRect.rect.center);

        Vector2 screenPosition =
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
            return;
        }

        // Instantiate stamp inside the effects panel
        GameObject stampObject = Instantiate(
            _stamp,
            _stampEffectsPanel,
            false
        );

        spawnedStamps.Add(stampObject);

        RectTransform stampRect =
            stampObject.GetComponent<RectTransform>();

        if (stampRect == null)
        {
            Debug.LogError("Stamp prefab needs a RectTransform!");
            Destroy(stampObject);
            spawnedStamps.Remove(stampObject);
            return;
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

        Image stampImage = stampObject.GetComponent<Image>();

        if (stampImage != null)
        {
            stampImage.enabled = true;
            stampImage.raycastTarget = false;
        }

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

    public void ResetScoreboard()
    {
        GenerateScoreboard();
    }
}
