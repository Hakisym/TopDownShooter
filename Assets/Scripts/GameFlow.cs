using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public static event Action<GameState> OnGameStateChanged;
    
    [SerializeField] WaveDirector waveDirector;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] PlayerInputReader playerInput;

    public GameState State { get; private set; } = GameState.None;

    GameState stateBeforePause;
    
    void OnEnable() {
        waveDirector.OnWaveClear += HandleWaveClear;
        waveDirector.OnWaveBegin += HandleWaveBegin;
        waveDirector.OnAllWavesCleared += HandleVictory;
        
        playerHealth.OnDied += HandleGameOver;
    }

    void OnDisable() {
        waveDirector.OnWaveClear -= HandleWaveClear;
        waveDirector.OnWaveBegin -= HandleWaveBegin;
        waveDirector.OnAllWavesCleared -= HandleVictory;
        
        playerHealth.OnDied -= HandleGameOver;
    }

    void HandleGameOver() {
        SetState(GameState.GameOver);
    }

    void HandleWaveBegin(int index, int total) {
        SetState(GameState.Playing);
    }

    void HandleWaveClear() {
        SetState(GameState.WaveClear);
    }

    void HandleVictory() {
        SetState(GameState.Victory);
    }

    void SetState(GameState newState) {
        if (State == newState)
            return;

        State = newState;

        OnGameStateChanged?.Invoke(State);
        HandlePause(State);
    }

    void HandlePause(GameState state) {
        if (state is GameState.Playing or GameState.WaveClear)
            Resume();
        else
            Pause();
    }

    public void Pause() {
        if (State != GameState.Playing &&
            State != GameState.WaveClear)
            return;

        Time.timeScale = 0f;
        
        stateBeforePause = State;
        SetState(GameState.Paused);
    }

    public void Resume() {
        if (State != GameState.Paused)
            return;
        
        Time.timeScale = 1f;
        
        SetState(stateBeforePause);
    }
    
    public void Restart() {
        Time.timeScale = 1f;
        
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}

public enum GameState
{
    None,
    Playing,
    Paused,
    WaveClear,
    Victory,
    GameOver
}