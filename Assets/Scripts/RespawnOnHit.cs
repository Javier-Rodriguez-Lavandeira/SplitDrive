using UnityEngine;
using UnityEngine.Events;

public class RespawnOnHit : MonoBehaviour
{
    public UnityEvent onDeath;
    private void OnTriggerEnter(Collider other)
    {
        onDeath.Invoke();
        //other.gameObject.SetActive(false);

    }
}
