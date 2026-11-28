using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpriteManager : MonoBehaviour
{
    private List<SpriteRenderer> _shirt = new List<SpriteRenderer>();
    private SpriteRenderer _hair;
    private SpriteRenderer _eyes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            switch(transform.GetChild(i).name) {
                case "Hair":
                    _hair = transform.GetChild(i).GetComponent<SpriteRenderer>();
                    break;
                case "Eyes":
                    _eyes = transform.GetChild(i).GetComponent<SpriteRenderer>();
                    break;
                case "LeftArm":
                case "RightArm":
                case "Torso":
                    _shirt.Add(transform.GetChild(i).GetComponent<SpriteRenderer>());
                    break;
            }
        }
        Debug.Log(_shirt.Count);
        Debug.Log(_eyes.sprite);
        Debug.Log(_hair.name);
        ChangeHair(0);
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }

    void ChangeHair(int index)
    {
        _hair.sprite = Resources.Load<Sprite>("" + index.ToString());
    }

    void ChangeEyes(int index)
    {
        
    }

    void ChangeShirt(int index)
    {
        
    }
}