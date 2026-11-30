using System.Security.Cryptography;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TypeUI : UI, IStateable
{

    public void HandleState()
    {
        switch (GameManager.instance.GetState())
        {
            case GameState.CASTING:
            case GameState.FISHING:
                Toggle(false);
                break;
            case GameState.TYPING:
                Toggle(true);
                break;
            case GameState.PAUSED:
            case GameState.SESSION_OVER:
                break;
        }
    }
    public static TypeUI instance;
    [SerializeField] TextMeshProUGUI wordTF;
    [SerializeField] TextMeshProUGUI typeTF;
    [SerializeField] TMP_Text typeText;
    [SerializeField] Slider timeSlider;
    Animator animator;

	private void Start()
	{
        if (instance == null)
            instance = this;
        animator = GetComponent<Animator>();
	}

	public void Clear()
    {
        wordTF.text = string.Empty;
        typeTF.text = string.Empty;
        typeText.text = string.Empty;
    }
    
    public void DisplayTimer()
    {

        //Debug.Log("DisplayingTimer...");
        timeSlider.maxValue = TypeManager.instance.GetTypeTimer();
        timeSlider.value = TypeManager.instance.GetTimeToType();
        //Debug.Log($"Displaying timer:{timeSlider.value}");

        //Debug.Log("Timer Values...Max:{timeSlider.maxValue}, Value:{timeSlider.value}");
    }

    public void DisplayWord(string wordToDisplay)
    {
        wordTF.text = wordToDisplay;
        //Debug.Log($"Setting ui to {wordTF.text}");
    }

	public void DisplayKeystrokes()
    {
        if (!isActive)
            return;

        string typedInput = TypeManager.instance.GetTypeInput();
		char[] typedInputArray = typedInput.ToCharArray();

        //Debug.Log($"Typed input:{typedInput}");

        if (typedInput.Length > TypeManager.instance.GetLearningWordValue().Length)
            return;

		for(int i = 0; i < typedInputArray.Length; i++)
        {
            ValidateKeystroke(i);
        }

        if (typedInput.Length == 0)
            typeText.text = "";
    }

    bool ValidateKeystroke(int index)
    {
        if (!isActive)
            return false;

        //Debug.Log($"Validating keystroke at {index}");
        

        string learningWord = TypeManager.instance.GetLearningWordValue();
        char[] learningWordArray = learningWord.ToCharArray();

        string typedInput = TypeManager.instance.GetTypeInput();
        char[] typedInputArray = typedInput.ToCharArray();

		if (index >= learningWord.Length)
			return false;

		typeTF.text = typedInput;


        if(learningWordArray[index] == typedInput[index])
        {
            ChangeKeystrokeColor(index, Color.green);
            return true;
        }

        else
        {
            ChangeKeystrokeColor(index, Color.red);
			return false;
		}
	}

    void ChangeKeystrokeColor(int index, Color color)
    {
        if (!isActive)
            return;

		typeText.ForceMeshUpdate();
		TMP_TextInfo textInfo = typeText.textInfo;

        if (index > textInfo.characterCount || !textInfo.characterInfo[index].isVisible)
            return;


        int materialIndex = textInfo.characterInfo[index].materialReferenceIndex;
        int vertexIndex = textInfo.characterInfo[index].vertexIndex;
        Color32[] vertexColors = textInfo.meshInfo[materialIndex].colors32;

        for(int i = 0; i < 4; i++)
        {
			vertexColors[vertexIndex + i] = color;
		}
	

		//textInfo.characterInfo[index].color = color;

        typeText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

	}

    public void DisplayPoints()
    {
        animator.Play("TypedWord");
    }
}
