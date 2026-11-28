using TMPro;
using UnityEngine;

public class ScoreUI : UI
{
    public static ScoreUI instance;
    [SerializeField] TextMeshProUGUI _scoreTF;
    [SerializeField] TextMeshProUGUI _scoreEndTF;
    public void DisplayScore(float score)
    {
        _scoreTF.text = "SCORE: " + score.ToString("F0");
        _scoreEndTF.text = score.ToString("F0");
    }
	[SerializeField] TextMeshProUGUI _accuracyTF;
	public void DisplayAccuracy(float accuracy)
	{
		_accuracyTF.text = accuracy.ToString("P");
	}
	[SerializeField] TextMeshProUGUI _bestTimeTF;

    public void DisplayBestTime(float bestTime)
    {
        _bestTimeTF.text = bestTime.ToString("F2");
    }

    [SerializeField] TextMeshProUGUI _fastestWordTF;

	public void DisplayFastestWord(string fastestWord)
    { 
        _fastestWordTF.text = fastestWord;
	}
    [SerializeField] TextMeshProUGUI _fishCaughtTF;
    [SerializeField] TextMeshProUGUI _fishEndCaughtTF;
    public void DisplayFishCaught(int numFish)
    {
        _fishCaughtTF.text = "FISH CAUGHT: " + numFish.ToString();
        _fishEndCaughtTF.text = numFish.ToString();
    }
    void Start()
    {
        if (instance == null)
            instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
