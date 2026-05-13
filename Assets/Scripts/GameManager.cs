using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour {

    // Singleton design pattern:
    // A script with a static variable, that refers to an instance 
    // of that script in the Scene. We have to ensure there's only
    // one instance of this type in our scene.
    public static GameManager instance
    {
        get
        {
            // Only the first call will be null.
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
            }
            return _instance;
        }
    }

    private static GameManager _instance;

    // Units get team color by using team # as index in array.
    public Color[] teamColors;

    // Internal variables are accessible by other classes, but not 
    // visible in the Unity inspector.
    internal Outpost[] outposts;
    internal HealthStation[] stations;
    internal int maxHealth = 50;

    // void Awake() gets called before Start(), Start() depends on scene heirarchy.
	void Awake () {
        // We assign this variable in the Awake, otherwise the AI Start() will
        // have a null reference to it. Awake() is always called before Start().
        outposts = FindObjectsOfType<Outpost>();
        stations = FindObjectsOfType<HealthStation>();
	}
}
