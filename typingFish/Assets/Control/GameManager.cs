using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;

public enum GameState
{
    NULL = -1,
    START,
    CASTING,
    FISHING,
    TYPING,
    PAUSED,
    SESSION_OVER,
}


public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] GameObject pauseUIStart;
    [SerializeField] GameObject endUIStart;

    GameState curState = GameState.NULL;
    GameState lastState;

    List<IStateable> stateables = new List<IStateable>();

    void SetStateables()
    {
        stateables.Clear();

        MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach(MonoBehaviour script in allScripts)
        {
            if (script is IStateable)
                stateables.Add(script as IStateable);
        }
    }

    public GameState GetState(){ return curState; }

    public void SetState(int state)
    {
        SetState((GameState)state);
    }

    public void SetState(GameState state)
    {
        SetStateables();

        lastState = curState;
        curState = state;

        //Debug.Log($"Setting state to {curState}");
        foreach(IStateable stateable in stateables)
        {
            stateable.HandleState();
        }

        switch (curState)
        {
            case GameState.PAUSED:
                EventSystem.current.SetSelectedGameObject(pauseUIStart);
            break;
            case GameState.SESSION_OVER:
                EventSystem.current.SetSelectedGameObject(endUIStart);
                break;
        }


    }

    public void Unpause()
    {
        if(GetState() == GameState.PAUSED)
        {
            SetState(lastState);
        }
    }

    void Start()
    {
        if (instance == null)
            instance = this;

        lastState = curState;

        SetStateables();
        SetState(GameState.START);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (curState == GameState.PAUSED)
                SetState(lastState);
            else if (curState != GameState.START && curState != GameState.SESSION_OVER)
                SetState(GameState.PAUSED);
        }
    }
}
