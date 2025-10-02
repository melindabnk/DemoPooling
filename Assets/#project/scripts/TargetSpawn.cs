using UnityEngine;

public class TargetSpawn : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerControls component)) { component.Teleport(); }
    }
}
