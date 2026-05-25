using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public Transform teleportTarget; // 이 Teleporter가 이동시킬 위치

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
                other.transform.position = teleportTarget.position;
                cc.enabled = true;
            }
            else
            {
                other.transform.position = teleportTarget.position;
            }
        }
    }
}
