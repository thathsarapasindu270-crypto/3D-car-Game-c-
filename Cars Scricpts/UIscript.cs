using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIscript : MonoBehaviour
{
    GameObject Player;
    public GameObject missedcheckpointText;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");  // Fixed typo here
    }

    // Update is called once per frame
    void Update()
    {
        // Check if the player missed a checkpoint
        if (Player.GetComponent<Checkpoints>().missed == true)
        {
            StartCoroutine(ShowMissedCheckpointText());  // Fixed the typo and the method name
            Player.GetComponent<Checkpoints>().missed = false;  // Fixed typo in 'Checkpoints'
        }
    }

    // Coroutine to show the missed checkpoint text for 10 seconds
    IEnumerator ShowMissedCheckpointText()
    {
        missedcheckpointText.SetActive(true);  // Fixed the typo here
        yield return new WaitForSeconds(10);  // Fixed 'WaitForSeconds'
        missedcheckpointText.SetActive(false);  // Fixed the typo
    }
}

