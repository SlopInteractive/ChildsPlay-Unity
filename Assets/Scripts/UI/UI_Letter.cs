using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Decoration
{
    public class UI_Letter : MonoBehaviour
    {
        [SerializeField]
        float _hoverFrequency;
        [SerializeField]
        float _hoverAmplitude;
        [SerializeField]
        Sprite _alternativeTexture;

        private Sprite _normalTexture;

        private Vector2 _startPosition;

        private float _offset;

        private RectTransform _rectTransform;

        
        public void OnSwitchSprite()
        {
            GetComponent<Animator>().Play("UILetterAnim");
            if (GetComponent<Image>().sprite != _alternativeTexture)
            {
                GetComponent<Image>().sprite = _alternativeTexture;
            }
            else
            {
                GetComponent<Image>().sprite = _normalTexture;
            }
        }

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _startPosition = _rectTransform.anchoredPosition;
            _offset = UnityEngine.Random.Range(0f, 2f * Mathf.PI);
            _normalTexture = GetComponent<Image>().sprite;
        }

        private void Update()
        {
            float newY = _startPosition.y + Mathf.Sin(Time.time * _hoverFrequency + _offset) * _hoverAmplitude;
            _rectTransform.anchoredPosition = new Vector2(_startPosition.x, newY);
        }
    }
}