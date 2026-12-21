using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Required references")]
    public TMP_Text coinCountText;
    public GameObject winScreen;
    
    [Header("Settings")]
    public float winDelay = 1f;
    public float winTimeScale = .5f;

    private TMPFader _textFader;
    private Timer _winScreenTimer;

    private readonly HashSet<Coin> _collectedCoins = new();
    private readonly HashSet<Coin> _totalCoins = new();
    //private int _currentCoinCount;
    //private int _totalCoinCount;

    private bool _hasWon = false;

    public void RegisterCoin(Coin coin)
    {
        _totalCoins.Add(coin);
        //_totalCoinCount++;
        UpdateCoinCount();
    }

    public void RegisterCollected(Coin coin)
    {
        _collectedCoins.Add(coin);
        //_currentCoinCount++;
        UpdateCoinCount();
        CheckWin();
    }

    public void Die()
    {
        if (_hasWon) return;
        SceneManager.LoadScene("Main");
    }
    
    private void Awake()
    {
        _winScreenTimer = gameObject.AddComponent<Timer>();
        
        Debug.Assert(Instance == null, "There is only supposed to be one GameManager.");
        Debug.Assert(coinCountText != null, "No coin count text.");
        _textFader = coinCountText.GetComponent<TMPFader>();
        Debug.Assert(_textFader != null, "No text fader.");
        Debug.Assert(winScreen != null, "No win screen.");
        if (Instance != null) return;
        Instance = this;
        winScreen.SetActive(false);
    }

    private void UpdateCoinCount()
    {
        coinCountText.text = String.Format($"Coins: {_collectedCoins.Count} / {_totalCoins.Count}");
        _textFader.isFadeIn = true;
        _textFader.isFadeOut = true;
    }

    // - Shows win screen text
    // - Slows the game down to winTimeScale
    // - Reloads Main scene
    private void Win()
    {
        _hasWon = true;
        winScreen.SetActive(true);
        Time.timeScale = winTimeScale;
        _winScreenTimer.StartTimer(winDelay * winTimeScale, () =>
        {
            SceneManager.LoadScene("Main");
            Time.timeScale = 1f;
        });
    }
    
    private void CheckWin()
    {
        if (_collectedCoins.Count < _totalCoins.Count) return;
        Win();
    }
}
