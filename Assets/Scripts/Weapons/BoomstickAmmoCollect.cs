using UnityEngine;

public class BoomstickAmmoCollect : MonoBehaviour
{
    [SerializeField] AudioSource ammoCollect;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        ammoCollect.Play();
        GlobalAmmo.boomstickAmmoCount += 5;
        Destroy(gameObject);
    }
}
