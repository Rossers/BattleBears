using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : Unit {

    public float speed;
    public float jumpHeight;
    public float respawnTime;
    public DeathLaser deathLaserPrefab;

    private Transform camPivot;
    private float raycastDistance = .1f;
    private float maxLookAngle = -0.5f; // Above horizontal.
    private float minLookAngle = 0.5f; // Below horizontal.
    private bool deathLaserActivated;
    // deathLaserMultiplier determines how many factors more powerful
    // the deathLaser is than the normal lasers.
    private int deathLaserMultiplier = 10;

    //We can override virtual methods. 
    //This means the Start method in the PlayerController is called,
    //instead of the Start in the Unit
	protected override void Start ()
    {
        //Calling base.Start(), will call Start in the Unit-class
        base.Start();
        //Here I can put whatever I want, which will execute on Start of the PlayerController
        camPivot = transform.Find("CamPivot");
        deathLaserActivated = false;
    }
	
	// Update is called once per frame
	void Update () {

        if (Time.timeScale == 0)
        {
            return;
        }

        float horizontalInput = Input.GetAxis("Horizontal") * speed;
        // Clamp left/right movement to 4.
        horizontalInput = Mathf.Clamp(horizontalInput, -4.0f, 4.0f);

        float verticalInput = Input.GetAxis("Vertical") * 6;
        // Clamp forward/backward movement to 6/2 respectively.
        verticalInput = Mathf.Clamp(verticalInput, -2.0f, 6.0f);

        // Clamp the camera angle.
        float mouseYInput = Input.GetAxis("Mouse Y");
        if (camPivot.localRotation.x > maxLookAngle && camPivot.localRotation.x < minLookAngle)
        {
            camPivot.Rotate(-mouseYInput, 0, 0);
        }
        else if (camPivot.localRotation.x <= maxLookAngle && -mouseYInput >= 0)
        {
            camPivot.Rotate(-mouseYInput, 0, 0);
        }
        else if (camPivot.localRotation.x >= minLookAngle && -mouseYInput <= 0)
        {
            camPivot.Rotate(-mouseYInput, 0, 0);
        }

        if (health <= 0)
        {
            return;
        }
        
        //We clamp the magnitude of our input vector (= we ensure the input vector has a max length of 'speed')
        //This way, when the player pressed both left and forward, the input vector won't be larger 
        Vector3 input = new Vector3(horizontalInput, 0, verticalInput);
        input = Vector3.ClampMagnitude(input, speed + 1);

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            input.y = jumpHeight;
            anim.SetTrigger("Jump");
        }
        else
        {
            //We make sure that the y-value of input, is not 0. If it would always be 0, the y velocity is always reset to 0 as well
            //This way (unless Space was pressed) the y velocity remains what it was (and the object falls down properly through gravity)
            input.y = rb.velocity.y;
        }

        // X button toggles the death laser!
        if (Input.GetKeyDown(KeyCode.X))
        {
            deathLaserActivated = !deathLaserActivated;
        }

        if (deathLaserActivated)
        {
            if (Input.GetMouseButton(0))
            {
                Ray camRay = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
                RaycastHit hitInfo;
                if (Physics.Raycast(camRay, out hitInfo)) // Out is basically just a pointer.
                {
                    if (CanSee(hitInfo.point, hitInfo.transform))
                    {
                        ShootDeathLasers(hitInfo.point, hitInfo.transform);
                    }
                }
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                Ray camRay = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
                // hitInfo is object we pass to Raycast method. In the raycastMethod, the object is created
                // & given values. Use 'out' keyword to reference hitInfo instead of create a new one.
                RaycastHit hitInfo;

                // If we shoot a ray from the camera, do we hit the same point with a ray form the teddy?
                // If not, the player may be behind a wall where the camera can see but the bear cannot.
                if (Physics.Raycast(camRay, out hitInfo)) // Out is basically just a pointer.
                {
                    if (CanSee(hitInfo.point, hitInfo.transform))
                    {
                        ShootLasers(hitInfo.point, hitInfo.transform);
                    }
                }
            }
        }

        //transform.TransformVector rotates a Vector from local to world space
        rb.velocity = transform.TransformVector(input);

        //We get the sideways delta movement of the mouse
        float mouseXInput = Input.GetAxis("Mouse X");
        transform.Rotate(0, mouseXInput, 0);

        anim.SetFloat("HorizontalSpeed", horizontalInput);
        anim.SetFloat("VerticalSpeed", verticalInput);
	}

    // Called to shoot the Death Lasers, which only the player can do when they've switched firemodes.
    private void ShootDeathLasers(Vector3 hitPoint, Transform hitTransform)
    {
        foreach (Eye eye in eyes)
        {
            DeathLaser deathLaserClone = Instantiate(deathLaserPrefab);
            deathLaserClone.Init(eye.transform.position, hitPoint);
        }
        // If unit isn't null, then the object we hit was a Unit.
        Unit unit = hitTransform.GetComponent<Unit>();
        if (unit != null)
        {
            unit.OnHit(attackDamage * deathLaserMultiplier);
        }
    }

    bool IsGrounded ()
    {
        //Shooting a raycast from our feet downwards, return true if it hit something, false if it didn't
        return Physics.Raycast(transform.position, Vector3.down, raycastDistance);
    }

    protected override void Die()
    {
        base.Die();
        // Invoke calls a named function after a set time in seconds.
        Invoke("Respawn", respawnTime);
    }

    void Respawn ()
    {
        deathLaserActivated = false;
        health = GameManager.instance.maxHealth;
        anim.SetBool("Death", false);
    }
}
