using System.Collections.Generic;
using UnityEngine;

public class ArrowContainer : MonoBehaviour
{
    private readonly List<List<Transform>> _arrows = new();
    private readonly List<Vector3[]> _originalPositions = new();

    private int _highlighted = 0;
    private bool _highlightEnabled = true;

    private const float HighlightWidth = 30f;

    private void Awake()
    {
        AddArrowGroup("HairPrevious", "HairNext");
        AddArrowGroup("EyesPrevious", "EyesNext");
        AddArrowGroup("TorsoPrevious", "TorsoNext");
        AddArrowGroup("ShoesPrevious", "ShoesNext");

        ApplyHighlight();
    }

    private void AddArrowGroup(string previous, string next)
    {
        var left = transform.Find(previous);
        var right = transform.Find(next);

        _arrows.Add(new List<Transform> { left, right });

        _originalPositions.Add(new[]
        {
            left.localPosition,
            right.localPosition
        });
    }

    private void ApplyHighlight()
    {
        for (int i = 0; i < _arrows.Count; i++)
        {
            var arrows = _arrows[i];
            var positions = _originalPositions[i];

            float offset = _highlightEnabled && i == _highlighted
                ? HighlightWidth
                : 0f;

            arrows[0].localPosition =
                positions[0] + Vector3.left * offset;

            arrows[1].localPosition =
                positions[1] + Vector3.right * offset;
        }
    }

    public int GetHighlight() => _highlighted;

    public void DisableHighlight()
    {
        _highlightEnabled = false;
        ApplyHighlight();
    }

    public void EnableHighlight()
    {
        _highlightEnabled = true;
        ApplyHighlight();
    }

    public void ChangeHighlighted(int value)
    {
        _highlighted = (_highlighted + value + _arrows.Count) % _arrows.Count;

        ApplyHighlight();
    }
}