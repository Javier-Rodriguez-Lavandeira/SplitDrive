using UnityEngine;
using UnityEngine.Events;

public class EndPoint : MonoBehaviour
{
    public UnityEvent onEndGame;
    private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponentInParent<VehicleController1>() != null)
            onEndGame.Invoke();
    }
}
