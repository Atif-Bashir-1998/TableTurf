using UnityEngine;

public class StartCreditsScript : Interactive
{
    public new void Interact()
    {
        Debug.Log("Load credits");
        // Move from Menu to Game
        AppSceneManager.Instance.LoadScene(AppSceneManager.GameScene.Credits);
    }
}