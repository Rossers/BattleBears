using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UIManager : MonoBehaviour {

    // Singelton pattern.
    public static UIManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<UIManager>();
            }
            return _instance;
        }
    }

    private static UIManager _instance;
    private UIScreen currentScreen;

    // The key in this dictionary is a Type.
    private Dictionary<Type, UIScreen> screens = new Dictionary<Type, UIScreen>();

	void Start () {
        // UIManager is on the canvas, each UIScreen is on a seperate image inside the canvas.
        // Find each UIScreen (aka ExitPopup/MainMenu/GameScreen that inherits from UIScreen)
        // and SetActive to false, effectively hiding the screen.
		foreach(UIScreen screen in GetComponentsInChildren<UIScreen>())
        {
            screen.gameObject.SetActive(false);
            screens.Add(screen.GetType(), screen); // GetType() gets the class name of the child.
            // Ex. MainMenu would be returned, not UIScreen which it inherits from.
        }
        Show(typeof(MainMenu)); // Have to use typeof because you can't send MainMenu.
	}
	
    // Chevron/angular brackets are used for Generic methods. T refers to a type.
    public void Show<T> ()
    {
        Show(typeof(T)); // Call the private Show method.
    }

    void Show (Type screenType)
    {
        if (currentScreen != null)
        {
            currentScreen.gameObject.SetActive(false);
        }
        UIScreen newScreen = screens[screenType];
        newScreen.gameObject.SetActive(true);
        currentScreen = newScreen;
    }

	void Update () {
		
	}
}
