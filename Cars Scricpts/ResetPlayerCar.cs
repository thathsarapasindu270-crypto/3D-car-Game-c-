using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetPlayerCar : MonoBehaviour
{
    Checkpoints checkpoints;  // Reference to the Checkpoints script
    Rigidbody rb;  // Reference to the player's Rigidbody

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();  // Get the Rigidbody component
        checkpoints = GetComponent<Checkpoints>();  // Get the Checkpoints component
    }

    // Update is called once per frame
    void Update()
    {
        // Check if the player presses the 'R' key to reset the car's position
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (checkpoints.PrevCheckpoint != null)  // Ensure that the PrevCheckpoint is not null
            {
                // Reset the car's position to the last checkpoint's position
                transform.position = checkpoints.PrevCheckpoint.transform.position;
            }
        }
    }
}

