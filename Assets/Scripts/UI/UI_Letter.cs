using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Decoration
{
    public class UI_Letter : MonoBehaviour
    {
        [SerializeField]
        float _hoverFrequency;
        [SerializeField]
        float _hoverAmplitude;

        private Vector2 _startPosition;

        private float _offset;

        private RectTransform _rectTransform;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _startPosition = _rectTransform.anchoredPosition;
            _offset = UnityEngine.Random.Range(0f, 2f * Mathf.PI);
        }

        private void Update()
        {
            float newY = _startPosition.y + Mathf.Sin(Time.time * _hoverFrequency + _offset) * _hoverAmplitude;
            _rectTransform.anchoredPosition = new Vector2(_startPosition.x, newY);
        }
    }
}