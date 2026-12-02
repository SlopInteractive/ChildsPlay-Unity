using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpriteManager : MonoBehaviour
{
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
    void Start()
    {
        _sprites.Add(_hairSprites);
        _sprites.Add(_eyesSprites);
        _sprites.Add(_shoeSprites);
        _sprites.Add(_armSprites); 
        _sprites.Add(_shirtSprites);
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
        // This function might be the worst thing I have ever written, but it's
        // basically midnight, so I'll make it a future me problem
        if (index == 2)
            index = 3;
        else if (index == 3)
        {
            index = 2;
        }
        _indexes[index] += value;
        _indexes[index] %= _sprites[index].Count;
        if (_indexes[index] < 0)
        {
            _indexes[index] += _sprites[index].Count;
        }
        switch (index)
        {
            case 0:
                _hair.sprite = _sprites[index][_indexes[index]];
                break;
            case 1:
                _eyes.sprite = _sprites[index][_indexes[index]];
                break;
            case 3:
                _cube.sprite = _sprites[index + 1][_indexes[index]];
                _rightArm.sprite = _sprites[index][_indexes[index]];
                _leftArm.sprite = _sprites[index][_indexes[index]];
                break;
            case 2:
                _rightShoe.sprite = _sprites[index][_indexes[index]];
                _leftShoe.sprite = _sprites[index][_indexes[index]];
                break;
        }
    }
    void SetTeam(int index)
    {
        _teamMarker.sprite = _teamMarkers[index];
    }
}