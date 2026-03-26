using System.Collections;
using UnityEngine;

public class VehicleRespawn : MonoBehaviour
{
    //host respawn function
    //save checkpoints
    public Transform vehicleTransform;
    public Transform startSpawn;
    private Transform currentCheckpoint;


    private Rigidbody rb;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        currentCheckpoint = startSpawn;
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        currentCheckpoint = checkpoint;
    }

    public void respawnOnCheckPoint()
    {
        StartCoroutine(respawnOnCheckPointCorroutine()); 

    }

    IEnumerator respawnOnCheckPointCorroutine()
    {
        //Debug.Log("spawn");
        
        //rb.useGravity = false;

        //rb.linearVelocity = Vector3.zero;
        //rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;

        vehicleTransform.position = currentCheckpoint.position;
        vehicleTransform.rotation = currentCheckpoint.rotation;

        yield return null; // wait 1 frame
        rb.isKinematic = false;
        //rb.useGravity = true;


    }

    public void respawnAtStart()
    {
        currentCheckpoint.position = startSpawn.position;
        currentCheckpoint.rotation = startSpawn.rotation;
        StartCoroutine(respawnAtStartCorroutine());
    }

    IEnumerator respawnAtStartCorroutine()
    {
        //Debug.Log("spawn");
        
        //rb.useGravity = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;

        vehicleTransform.position = startSpawn.position;
        vehicleTransform.rotation = startSpawn.rotation;

        yield return null; // wait 1 frame
        rb.isKinematic = false;
       // rb.useGravity = true;


    }
}
