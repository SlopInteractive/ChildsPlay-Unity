using System.Collections.Generic;
using UnityEngine;

public class ArrowContainer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<List<Transform>> _arrows = new List<List<Transform>>();
    private int _highlighted = 0;
    private const int HighlightWidth = 30;
    void Start()
    {
        _arrows.Add(new List<Transform>() { transform.Find("HairPrevious"), transform.Find("HairNext")});
        _arrows.Add(new List<Transform>() { transform.Find("EyesPrevious"), transform.Find("EyesNext")});
        _arrows.Add(new List<Transform>() { transform.Find("TorsoPrevious"), transform.Find("TorsoNext")});
        _arrows.Add(new List<Transform>() { transform.Find("ShoesPrevious"), transform.Find("ShoesNext")});
        
        AddHighlight(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void RemoveHighlight(int index)
    {
        _arrows[index][0].transform.Translate(new Vector3(HighlightWidth, 0, 0));
        _arrows[index][1].transform.Translate(new Vector3(-HighlightWidth, 0, 0));
    }
    void AddHighlight(int index)
    {
        _arrows[index][0].transform.Translate(new Vector3(-HighlightWidth, 0, 0));
        _arrows[index][1].transform.Translate(new Vector3(HighlightWidth, 0, 0));
    }

    public int GetHighlight()
    {
        return _highlighted;
    }
    public void ChangeHighlighted(int value)
    {
        RemoveHighlight(_highlighted);
        _highlighted += value;
        if (_highlighted < 0)
        {
            _highlighted += _arrows.Count;
        }
        _highlighted %= _arrows.Count;
        AddHighlight(_highlighted);
    }
}