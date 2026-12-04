using System;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISlider : MonoBehaviour
{
    [SerializeField] private Button _increaseButton;
    [SerializeField] private Button _decreaseButton;
    [SerializeField] private TextMeshProUGUI _valueText;
    [SerializeField] private string[] _values;
    
    private int _currentIndex = 0;
    
    public event Action<string> OnValueChanged;
    
    private void Awake()
    {
        UpdateValueText();
        
        _increaseButton.onClick.AddListener(() =>
        {
            _currentIndex = (_currentIndex + 1) % _values.Length;
            UpdateValueText();
            OnValueChanged?.Invoke(_values[_currentIndex]);
        });
        
        _decreaseButton.onClick.AddListener(() =>
        {
            _currentIndex = (_currentIndex - 1 + _values.Length) % _values.Length;
            UpdateValueText();
            OnValueChanged?.Invoke(_values[_currentIndex]);
        });
    }
    
    public string GetCurrentValue()
    {
        return _values[_currentIndex];
    }

    private void UpdateValueText()
    {
        _valueText.text = _values[_currentIndex];
    }
}