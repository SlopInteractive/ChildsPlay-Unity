using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class PlayerSpriteManager : MonoBehaviour
{
    public const string ClothingSelectionKey = "PLAYER_CLOTHING";

    [Header("Sprite Parts")] 
    
    [SerializeField] private SpriteRenderer _hair;
    [SerializeField] private SpriteRenderer _eyes;
    [SerializeField] private SpriteRenderer _leftShoe;
    [SerializeField] private SpriteRenderer _rightShoe;
    [SerializeField] private SpriteRenderer _leftArm;
    [SerializeField] private SpriteRenderer _rightArm;
    [SerializeField] private SpriteRenderer _cube;

    [SerializeField] private Animator _legAnimator;
    [SerializeField] private Animator _armAnimator;

    [Header("Sprite files")] 
    
    [SerializeField] private List<Sprite> _hairSprites;
    [SerializeField] private List<Sprite> _eyesSprites;
    [SerializeField] private List<Sprite> _armSprites;
    [SerializeField] private List<Sprite> _shirtSprites;
    [SerializeField] private List<Sprite> _shoeSprites;

    [SerializeField] private Sprite[] _teamMarkers;
    [SerializeField] private SpriteRenderer _teamMarker;

    private List<int> _indexes = new List<int>() { 4, 0, 3, 0, };

    private List<List<Sprite>> _sprites = new List<List<Sprite>>();
    void Awake()
    {
        _sprites.Add(_hairSprites);
        _sprites.Add(_eyesSprites);
        _sprites.Add(_shirtSprites);
        _sprites.Add(_shoeSprites);
    }

    public void UpdateAnimators(PlayerMovement.State currentState)
    {
        _legAnimator.SetBool("isWalking", currentState.IsWalking);
        _armAnimator.SetBool("isWalking", currentState.IsWalking);
        _armAnimator.SetBool("isHolding", currentState.HoldingItem);
    }

    public void SlapVisual()
    {
        _armAnimator.CrossFade("ArmsSlap", 0.05f);
    }

    public void DashVisual()
    {
        _legAnimator.CrossFade("LegsDash", 0.05f);
        if (!_armAnimator.GetBool("isHolding"))
        {
            _armAnimator.CrossFade("ArmsDash", 0.05f);
        }
    }

    public void DoubleJumpVisual()
    {
        _legAnimator.CrossFade("LegsDoubleJump", 0.05f);
        if (!_armAnimator.GetBool("isHolding"))
        {
            _armAnimator.CrossFade("ArmsUp", 0.05f);
        }
    }

    public void GroundPoundVisual()
    {
        _legAnimator.CrossFade("LegsGroundPound", 0.05f);
        if (!_armAnimator.GetBool("isHolding"))
        {
            _armAnimator.CrossFade("ArmsUp", 0.05f);
        }
    }

    public void UpdateClothing(int index, int value)
    {
        Debug.Log($"{index}: {value}");

        if (index < 0 || index >= _sprites.Count)
        {
            Debug.LogWarning($"Invalid clothing category {index}");
            return;
        }

        List<Sprite> sprites = _sprites[index];

        if (sprites == null || sprites.Count == 0)
        {
            Debug.LogWarning($"No sprites configured for clothing category {index}");
            return;
        }

        _indexes[index] = (_indexes[index] + value) % sprites.Count;
        if (_indexes[index] < 0)
        {
            _indexes[index] += sprites.Count;
        }

        SetClothingPart(index, _indexes[index]);
    }

    public void GetClothingSelection(out int hair, out int eyes, out int shirt, out int shoes)
    {
        hair = _indexes[0];
        eyes = _indexes[1];
        shirt = _indexes[2];
        shoes = _indexes[3];
    }

    public string SerializeClothingSelection()
    {
        GetClothingSelection(out var hair, out var eyes, out var shirt, out var shoes);
        return string.Join(",", hair.ToString(CultureInfo.InvariantCulture),
            eyes.ToString(CultureInfo.InvariantCulture),
            shirt.ToString(CultureInfo.InvariantCulture),
            shoes.ToString(CultureInfo.InvariantCulture));
    }

    public static bool TryParseClothingSelection(
        string value,
        out int hair,
        out int eyes,
        out int shirt,
        out int shoes)
    {
        hair = eyes = shirt = shoes = 0;
        if (string.IsNullOrEmpty(value))
            return false;

        var selections = value.Split(',');
        return selections.Length == 4 &&
               int.TryParse(selections[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out hair) &&
               int.TryParse(selections[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out eyes) &&
               int.TryParse(selections[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out shirt) &&
               int.TryParse(selections[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out shoes);
    }

    public void SetClothingSelection(int hair, int eyes, int shirt, int shoes)
    {
        SetClothingPart(0, hair);
        SetClothingPart(1, eyes);
        SetClothingPart(2, shirt);
        SetClothingPart(3, shoes);
    }

    private void SetClothingPart(int index, int selection)
    {
        var sprites = _sprites[index];
        if (sprites == null || sprites.Count == 0)
        {
            Debug.LogWarning($"No sprites configured for clothing category {index}", this);
            return;
        }

        selection = (selection % sprites.Count + sprites.Count) % sprites.Count;
        _indexes[index] = selection;
        var selectedSprite = sprites[selection];

        switch (index)
        {
            case 0:
                _hair.sprite = selectedSprite;
                break;
            case 1:
                _eyes.sprite = selectedSprite;
                break;
            case 2:
                _cube.sprite = selectedSprite;
                if (_armSprites != null && _armSprites.Count > 0)
                {
                    var armSprite = _armSprites[selection % _armSprites.Count];
                    _leftArm.sprite = armSprite;
                    _rightArm.sprite = armSprite;
                }
                break;
            case 3:
                _leftShoe.sprite = selectedSprite;
                _rightShoe.sprite = selectedSprite;
                break;
        }
    }

    void SetTeam(int index)
    {
        _teamMarker.sprite = _teamMarkers[index];
    }
}