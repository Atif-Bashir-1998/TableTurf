using UnityEngine;

public class MainMenuScript : Interactive
{
    public new void Interact()
    {
        Debug.Log("Load main menu");
        // Move from Menu to Game
        AppSceneManager.Instance.LoadScene(AppSceneManager.GameScene.Menu);
    }
}