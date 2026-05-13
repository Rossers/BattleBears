using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Outpost : MonoBehaviour {

    public int team;
    public float captureValue;

    private SkinnedMeshRenderer flag;
    private float captureRate = 0.02f;

    void Start ()
    {
        flag = GetComponentInChildren<SkinnedMeshRenderer>();
    }

    void Update ()
    {
        Color teamColor = GameManager.instance.teamColors[team];
        flag.material.color = Color.Lerp(Color.white, teamColor, captureValue);
    }

    void OnTriggerStay (Collider otherCollider)
    {
        Unit unit = otherCollider.GetComponent<Unit>();
        if (unit.team == team)
        {
            captureValue += captureRate;
            if (captureValue >= 1)
            {
                captureValue = 1;
            }
                
        }
        else
        {
            captureValue -= captureRate;
            if (captureValue <= 0)
            {
                team = unit.team;
                captureValue = 0;
            }
                
        }
    }
}
