using UnityEngine;

public class WorldButton : MonoBehaviour
{
	[SerializeField] int badButtonFunctionNum;
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(collision.gameObject.CompareTag("Player"))
		{
			switch (badButtonFunctionNum)
			{
				case 0:
					Quit();
					break;
				case 1:
					StartGame();
					break;
			}	

		}
	}

	public void Quit()
	{
		Application.Quit();
	}

	public void StartGame()
	{
		if (GameManager.instance != null)
		{
			GameManager.instance.SetState(GameState.CASTING);
			//Debug.Log("Setting start");
		}
	}
}
