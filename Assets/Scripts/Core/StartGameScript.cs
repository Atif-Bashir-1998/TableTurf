using UnityEngine;

public class StartGameScript : Interactive
{
    public new void Interact()
    {
        Debug.Log("Load game");
        // Move from Menu to Game
        AppSceneManager.Instance.LoadScene(AppSceneManager.GameScene.Game);
    }
}