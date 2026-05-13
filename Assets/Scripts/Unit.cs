using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour {

    // Team is an int so we can use it to get color index in array.
    public int team;
    public Laser laserPrefab;
    public int health;
    public int attackDamage;

    protected Rigidbody rb;
    protected Animator anim;

    protected Eye[] eyes;
    // fov is the angle from forward to each side which AI will be able to 'see' enemies.
    private float fov = 60;

    //A virtual method CAN BE OVERRIDDEN (but doesn't have to be)
    protected virtual void Start ()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        eyes = GetComponentsInChildren<Eye>();

        Color teamColor = GameManager.instance.teamColors[team];
        transform.Find("Teddy/Teddy_Body").GetComponent<Renderer>().material.color = teamColor;
        laserPrefab.GetComponent<LineRenderer>().sharedMaterial.color = teamColor;
    }

    protected bool CanSee(Vector3 hitPoint, Transform hitTransform)
    {
        foreach(Eye eye in eyes)
        {
            Vector3 startPos = eye.transform.position;
            // Direction from the Unit to the point that we hit.
            Vector3 direction = hitPoint - startPos;

            // If the angle between the forward vector and the target is greater
            // than the fov, the unit can't see the target.
            if (Vector3.Angle(transform.forward, direction) > fov)
            {
                return false;
            }

            Ray eyeRay = new Ray(startPos, direction);
            RaycastHit hitInfo;
            if (Physics.Raycast(eyeRay, out hitInfo))
            {
                // If the ray hits something that wasn't what the camera ray hit, then
                // the Teddy can't see it.
                if (hitInfo.transform != hitTransform)
                {
                    return false;
                }
            }
        }
        // If neither eye return false by hitting different transforms, then we can see it,
        // so return true.
        return true;
    }

    protected void ShootLasers(Vector3 hitPoint, Transform hitTransform)
    {
        foreach(Eye eye in eyes)
        {
            Laser laserClone = Instantiate(laserPrefab);
            laserClone.Init(eye.transform.position, hitPoint);
        }
        // If unit isn't null, then the object we hit was a Unit.
        Unit unit = hitTransform.GetComponent<Unit>();
        if (unit != null)
        {
            unit.OnHit(attackDamage);
        }
    }

    public void OnHit(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        anim.SetBool("Death", true);
    }
}
