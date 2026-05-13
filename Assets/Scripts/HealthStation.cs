using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthStation : MonoBehaviour {

    // healRate is the amount healed per frame when within the HealthStation's healing radius.
    private int healRate = 1;
    private int numberOfTeams = 3;
    // teamCounts stores the number of bears from each team currently within the healing radius.
    // Only the team with the most bears in the radius gets healing.
    private int[] teamCounts;

	void Start () {
        teamCounts = new int[numberOfTeams];
        for (int i = 0; i < numberOfTeams; i++)
        {
            teamCounts[i] = 0;
        }
	}

    // When the bear enters the radius, increment the teamCounts[].
    void OnTriggerEnter (Collider otherCollider)
    {
        Unit unit = otherCollider.GetComponent<Unit>();
        IncermentTeamCounts(unit.team, +1);
    }

    // As long as a bear is within range, see if that bear's team has majority control of the
    // health station. If they have control and they aren't at max health, the stations heals them.
    void OnTriggerStay (Collider otherCollider)
    {
        Unit unit = otherCollider.GetComponent<Unit>();
        int team = unit.team;
        bool unitsTeamIsInControl = true;
        for (int i = 0; i < numberOfTeams; i++)
        {
            if (teamCounts[team] < teamCounts[i])
            {
                unitsTeamIsInControl = false;
                break;
            }
        }
        if (unitsTeamIsInControl && unit.health < GameManager.instance.maxHealth)
        {
            unit.health += healRate;
        }
    }

    // When the bear leaves the radius, adjust the station's teamCounts[].
    void OnTriggerExit (Collider otherCollider)
    {
        Unit unit = otherCollider.GetComponent<Unit>();
        IncermentTeamCounts(unit.team, -1);
    }

    void IncermentTeamCounts (int team, int increment)
    {
        teamCounts[team] += increment;
    }
}
