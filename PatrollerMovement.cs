using System.Collections;
using System.Collections.Generic;
using Unity.MLAgents;
using UnityEngine;
using Unity.MLAgents.Sensors;

public class PatrollerMovement : Agent
{
    private CharacterController controller;
    private float speed = 6f;      
    public Transform cam;
    float turnSmoothVelocity;
    private float trunSmoothTime = 0.1f;

    private Transform startPosition;

    private Transform playerPosition;

    
    public override void initialize(){
        controller = GetComponent<CharacterController>();
        startPosition = GetComponent<Transform>();
        playerPosition = GameObject.Find("Third Person Player").transform;

    }

    public override void OnActionReceived(float[] vectorAction){

    }
    
    public override void Heuristic(float[] actionOut){

    }


    void FixedUpdate()
    {

        directionMovement();
        
    }

    void directionMovement ()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, trunSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);

        }
    }
}

