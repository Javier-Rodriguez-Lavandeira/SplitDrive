using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    public VehicleRespawn respawn;
    private void OnTriggerEnter(Collider other)
    {

        //VehicleRespawn respawn = other.GetComponentInParent<VehicleRespawn>();

        if (respawn != null)
        {
            respawn.SetCheckpoint(this.transform);
        }
    }
}
