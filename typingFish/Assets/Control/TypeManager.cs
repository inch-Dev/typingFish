using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class TypeManager : MonoBehaviour, IStateable
{
	public bool isActive = false;
	public void HandleState()
	{
		if (GameManager.instance.GetState() == GameState.TYPING)
		{
			isActive = true;
			canType = true;
			if (!wasTyping)
			{
				ChooseLearningWord();
			}
			wasTyping = true;
		}
		else
		{
			canType = false;
			isActive = false;
		}
	}
	public static TypeManager instance;
	[SerializeField] float typeTimer;

	public float GetTypeTimer(){  return typeTimer; }


	bool canType = false;
	bool wasTyping = false;
	float timeToType = 0f;

	public float GetTimeToType(){ return timeToType; }

	Word learningWord;
	string learningWordValue;

	public string GetLearningWordValue(){ return learningWordValue; }

	public void SetLearningWordValue(string value) { learningWordValue = value; }

	public Word GetLearningWord(){ return learningWord; }

	public void SetLearningWord(Word newWord)
	{
		//Debug.Log($"Learning:{newWord.value}");
		learningWord = newWord;
		SetLearningWordValue(newWord.value);
        typeInput = "";

        TypeUI.instance.DisplayWord(newWord.value);

		ScoreManager.instance.AttemptWord();
		learningWord.timesEncountered++;
	}

	string typeInput;

	public string GetTypeInput(){ return typeInput; }
	public void SetTypeInput(string newWord)
	{ 
		typeInput = newWord;
		TypeUI.instance.DisplayKeystrokes();

		if (typeInput == learningWordValue)
			TypedWord();
	}
	public void AddTypeInput(char newLetter)
	{
		if (!canType)
			return;

		if(typeInput.Length == 0 || typeInput.Length + 1 <= learningWordValue.Length)
		{
            typeInput += newLetter;
            TypeUI.instance.DisplayKeystrokes();

            if (typeInput == learningWordValue)
                TypedWord();
        }
	}

	public void DeleteTypeInputChar()
	{
		if (!canType)
			return;

		if(typeInput.Length - 1 > 0)
		{
			typeInput = typeInput.Substring(0, typeInput.Length - 1);
		}

		else
		{
			typeInput = "";
		}

        TypeUI.instance.DisplayKeystrokes();
    }

	public void Clear()
	{
		learningWord = null;
		learningWordValue = null;
		typeInput = null;
	}


	private void Start()
	{
		if (instance == null)
			instance = this;
	}

	private void FixedUpdate()
	{
		if(canType)
		{
			timeToType += Time.fixedDeltaTime;
			TypeUI.instance.DisplayTimer();


			if(timeToType >= typeTimer)
			{
				canType = false;
				TypedWord();
			}
		}
	}

	void ChooseLearningWord()
	{
		SetLearningWord(WordManager.instance.GetRandomWord(FishManager.instance.GetCatchingFish()));
	}

	void TypedWord()
	{
		

		canType = false;

		if (typeInput == learningWordValue)
		{
			learningWord.speed += timeToType;
			ScoreManager.instance.SetScoredWordDifficulty(learningWord.difficulty);
			ScoreManager.instance.TypeWord(timeToType, learningWord.value);
			WordManager.instance.TypedWord(learningWord);
			FishManager.instance.CatchFish();
			TypeUI.instance.DisplayPoints();
		}

		else
		{
			ScoreManager.instance.MissWord();
			FishManager.instance.MissFish();
		}
		learningWord.UpdateStats();
		timeToType = 0f;
		wasTyping = false;
        Clear();
	}

}
