using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpriteManager : MonoBehaviour
{
    private List<SpriteRenderer> _shirt = new List<SpriteRenderer>();
    
    [Header("Sprite Parts")]
    [SerializeField] private SpriteRenderer _hair;
    [SerializeField] private SpriteRenderer _eyes;
    [SerializeField] private SpriteRenderer _leftLeg;
    [SerializeField] private SpriteRenderer _rightLeg;
    [SerializeField] private SpriteRenderer _leftArm;
    [SerializeField] private SpriteRenderer _rightArm;
    [SerializeField] private SpriteRenderer _torso;
    
    [SerializeField]
    private Animator _legAnimator;
    
    [SerializeField]
    private Animator _armAnimator;
    
    void Start()
    {
        // for (int i = 0; i < transform.childCount; i++)
        // {
        //     switch(transform.GetChild(i).name) {
        //         case "Hair":
        //             _hair = transform.GetChild(i).GetComponent<SpriteRenderer>();
        //             break;
        //         case "Eyes":
        //             _eyes = transform.GetChild(i).GetComponent<SpriteRenderer>();
        //             break;
        //         case "LeftArm":
        //         case "RightArm":
        //         case "Torso":
        //             _shirt.Add(transform.GetChild(i).GetComponent<SpriteRenderer>());
        //             break;
        //     }
        // }
        // Debug.Log(_shirt.Count);
        // Debug.Log(_eyes.sprite);
        // Debug.Log(_hair.name);
        ChangeHair(0);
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
        // _hair.sprite = Resources.Load<Sprite>("" + index.ToString());
    }

    void ChangeEyes(int index)
    {
        
    }

    void ChangeShirt(int index)
    {
        
    }
}