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
    
    [SerializeField]
    private Animator _legAnimator;
    
    [SerializeField]
    private Animator _armAnimator;

    [SerializeField] private Sprite[] _hairSprites;
    [SerializeField] private Sprite[] _eyesSprites;
    [SerializeField] private Sprite[] _armSprites;
    [SerializeField] private Sprite[] _shirtSprites;
    [SerializeField] private Sprite[] _shoeSprites;
    
    void Start()
    { 
        // ChangeHair(4);
        // ChangeShirt(15);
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

    void ChangeHair(int index)
    {
        Debug.Log(_hair);
        var path = "Sprites/BodyParts/Hair";
        // Debug.Log(path);

        // var resource = Resources.Load<Texture2D>(path);
        // Debug.Log(resource);
        // _hair.sprite = Resources.Load<Sprite>("Sprites/BodyParts/Hair_" + index.ToString());
    }

    void ChangeEyes(int index)
    {
        _eyes.sprite = Resources.Load<Sprite>("Sprites/BodyParts/Eyes_" + index.ToString());
    }

    void ChangeShirt(int index)
    {
        _cube.sprite = Resources.Load<Sprite>("Sprites/BodyParts/Torsos_" + index.ToString());
        _rightArm.sprite = Resources.Load<Sprite>("Sprites/BodyParts/Arms_" + index.ToString());
        _leftArm.sprite = Resources.Load<Sprite>("Sprites/BodyParts/Arms_" + index.ToString());
    }

    void ChangeShoes(int index)
    {
        _rightShoe.sprite = Resources.Load<Sprite>("Sprites/BodyParts/Shoes_" + index.ToString());
        _leftShoe.sprite = Resources.Load<Sprite>("Sprites/BodyParts/Shoes_" + index.ToString());
    }
}