using System;
using TMPro;
using UnityEngine;

public class TMPFader : MonoBehaviour
{
    
    [Header("Settings")]
    public float minAlpha = 0f;
    public float maxAlpha = 1f;
    public float fadeInSeconds = 1f;
    public float fadeOutSeconds = 1f;
    
    public bool isFadeIn = true;
    public bool isFadeOut = true;
    
    private TMP_Text _text;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
        Debug.Assert(_text != null, "No text.");
    }

    private void UpdateFadeIn()
    {
        if (fadeOutSeconds == 0) _text.alpha = maxAlpha;
        if (maxAlpha <= _text.alpha) isFadeIn = false;
        _text.alpha += Time.deltaTime / fadeInSeconds;
    }
    
    private void UpdateFadeOut()
    {
        if (fadeOutSeconds == 0) _text.alpha = minAlpha;
        if (_text.alpha <= minAlpha) isFadeOut = false;
        _text.alpha -= Time.deltaTime / fadeOutSeconds;
    }
    
    // If isFadeIn and isFadeOut are true: will fade in first, then fade out
    private void Update()
    {
        if (isFadeIn) UpdateFadeIn();
        else if (isFadeOut) UpdateFadeOut();
    }
}
