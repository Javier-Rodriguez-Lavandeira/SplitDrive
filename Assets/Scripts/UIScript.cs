using UnityEngine;

public class UIScript : MonoBehaviour
{

    public VehicleRespawn vehicleRespawn;
    public VehicleController1 vehicleController;
    public GameObject StartPanel;
    public GameObject EndPanel;

    public void StartGame()
    {
        StartPanel.SetActive(false);
        EndPanel.SetActive(false);

        vehicleRespawn.respawnAtStart();
        vehicleController.playing = true;

    }

    public void EndGame()
    {

        vehicleController.playing = false;
        EndPanel.SetActive(true);
    }
}
