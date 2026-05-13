using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitPopup : UIScreen {

    // Start() only runs once. OnEnable() runs everytime this object is activated.
    void OnEnable()
    {
        Time.timeScale = 0;
    }

    void OnDisable ()
    {
        Time.timeScale = 1;
    }

    public void OnYesButton()
    {
        UIManager.instance.Show<MainMenu>();
        SceneManager.UnloadSceneAsync("GameScene");
    }

    public void OnNoButton()
    {
        UIManager.instance.Show<GameScreen>();
    }
}
