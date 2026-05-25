using UnityEngine;

public class HintCameraLook : MonoBehaviour
{
    public Transform target; // Fishbone, Bottle, 또는 Tteokbokki 등

    void LateUpdate()
    {
        if (target != null)
            transform.LookAt(target.position);
    }
}
