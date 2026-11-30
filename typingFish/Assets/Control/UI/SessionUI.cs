using TMPro;
using UnityEngine;

public class SessionUI : UI
{
    [HideInInspector] public static SessionUI instance;
    [SerializeField] TextMeshProUGUI sessionTF;
    
    void Start()
    {
		if (instance == null)
			instance = this;
	}

    public void DisplayTime(float secondsElapsed)
    {
        sessionTF.text = "i " + System.TimeSpan.FromSeconds(secondsElapsed).ToString("m':'ss") + " i";
    }
}
