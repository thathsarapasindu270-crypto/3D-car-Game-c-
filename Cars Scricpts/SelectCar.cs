using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectCar : MonoBehaviour
{
    public GameObject Car1;
    public GameObject Car2;
    public GameObject Car3;
    public GameObject Car4;
    public GameObject carSelectMenu;
    public GameObject maincamera;
    public GameObject camera1;
    public GameObject lapcountPanel;
    public GameObject minimapcam;
    public GameObject AIcars;
    public GameObject checkpointmissedwarning;
    public GameObject pausesystem;

    // Start is called before the first frame update
    void Awake()
    {
        Time.timeScale = 0;  // Pause the game at the start
    }

    // Activate Car1 and relevant components
    public void car1Active()
    {
        SetActiveCar(Car1);
    }

    // Activate Car2 and relevant components
    public void car2Active()
    {
        SetActiveCar(Car2);
    }

    // Activate Car3 and relevant components
    public void car3Active()
    {
        SetActiveCar(Car3);
    }

    // Activate Car4 and relevant components
    public void car4Active()
    {
        SetActiveCar(Car4);
    }

    // Helper method to activate the car and its components
    private void SetActiveCar(GameObject selectedCar)
    {
        // Deactivate all cars first (you might want to add a deactivate step for other cars here)
        Car1.SetActive(false);
        Car2.SetActive(false);
        Car3.SetActive(false);
        Car4.SetActive(false);

        // Now activate the selected car
        selectedCar.SetActive(true);

        // Activate the common components
        ActivateComponents();
    }

    // Activate common components
    private void ActivateComponents()
    {
        carSelectMenu.SetActive(false);  // Hide car select menu
        maincamera.SetActive(true);      // Enable main camera
        camera1.SetActive(false);        // Disable camera1
        lapcountPanel.SetActive(true);   // Show lap count panel
        minimapcam.SetActive(true);
        AIcars.SetActive(true);
        checkpointmissedwarning.SetActive(true);
        pausesystem.SetActive(true);
    }
}
