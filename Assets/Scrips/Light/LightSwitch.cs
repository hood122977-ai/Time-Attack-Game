using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light targetLight;
    public bool isOn = true;
    private bool playerInRange = false;

    void Update()
    {
        if (playerInRange && isOn && Input.GetKeyDown(KeyCode.E))
        {
            targetLight.enabled = false;
            isOn = false;
            FindObjectOfType<LightGameManager>()?.RegisterSwitchOff();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }
}
