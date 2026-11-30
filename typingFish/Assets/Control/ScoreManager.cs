using System.Collections;
using System.Transactions;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [HideInInspector] public static ScoreManager instance;
    int _score;
    int _fishCaught = 0;

    int _wordsAttempted = 0;
    float _accuracy = 0;
    void UpdateAccuracy()
    {
        _accuracy = (float)_fishCaught /(float) _wordsAttempted;
        //Debug.Log($"Accuracy:{_accuracy}");
        ScoreUI.instance.DisplayAccuracy(_accuracy);
    }
    string fastestWord;

    bool UpdateFastestTime(float typeTime)
    {
        if (fastestTime >= typeTime)
        {
            fastestTime = typeTime;
            ScoreUI.instance.DisplayBestTime(fastestTime);
            return true;
        }
        return false;
    }

    void UpdateFastestWord(string typeWord)
    {
        fastestWord = typeWord;
        ScoreUI.instance.DisplayFastestWord(fastestWord);
    }

    float fastestTime = 999;



    public void AttemptWord()
    {
        _wordsAttempted++;
    }

    
    public void TypeWord(float typeTime, string typeWord)
    {
        _fishCaught++;
        if (UpdateFastestTime(typeTime))
            UpdateFastestWord(typeWord);
        ScoreUI.instance.DisplayFishCaught(_fishCaught);
        UpdateAccuracy();
    }

    public void MissWord()
    {
        UpdateAccuracy();
    }

    float _currentScoredWordDifficultyMult;
    public void SetScoredWordDifficulty(WordDifficulty difficulty)
    {
        switch(difficulty)
        {
            case WordDifficulty.EASY:
                _currentScoredWordDifficultyMult = 1f;
                break;
            case WordDifficulty.MEDIUM:
                _currentScoredWordDifficultyMult = 1.5f;
                break;
            case WordDifficulty.HARD:
                _currentScoredWordDifficultyMult = 2.5f;
                break;
        }
    }
    float _currentFishCaughtSizeScore;

    public void SetFishCaughtSize(FishSize size)
    {
        switch (size)
        {
            case FishSize.SMALL:
                _currentFishCaughtSizeScore = 500;
                break;
            case FishSize.MEDIUM:
                _currentFishCaughtSizeScore = 250;
                break;
            case FishSize.LARGE:
                _currentFishCaughtSizeScore = 100;
                break;
        }
    }



    public float CalculateScoreIncrease()
    {
        float scoreIncrease;

        scoreIncrease = _currentFishCaughtSizeScore * _currentScoredWordDifficultyMult;

        return scoreIncrease;
    }

    private void Start()
    {
        if (instance == null)
            instance = this;
    }

    void Update()
    {
        if(_currentScoredWordDifficultyMult != 0 && _currentFishCaughtSizeScore != 0)
        {
            _score += (int) CalculateScoreIncrease();
            ScoreUI.instance.DisplayScore(_score);
            _currentScoredWordDifficultyMult = 0;
            _currentFishCaughtSizeScore = 0;
        }
    }
}
