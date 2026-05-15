using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] AudioSource gunFire;
    [SerializeField] GameObject Boomstick;
    [SerializeField] bool canFire = true;
    [SerializeField] AudioSource emptyBoomstickSound;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            if (canFire == true)
            {
                if (GlobalAmmo.boomstickAmmoCount == 0)
                {
                    canFire = false;
                    StartCoroutine(EmptyBoomstick());
                }
                else
                {
                    canFire = false;
                    StartCoroutine(FiringGun());
                }

            }
        }
    }

     IEnumerator FiringGun()
    {
        gunFire.Play();
        GlobalAmmo.boomstickAmmoCount -= 1;
        Boomstick.GetComponent<Animator>().Play("BoomstickFire");
        yield return new WaitForSeconds(0.5f);
        Boomstick.GetComponent<Animator>().Play("New State");
        yield return new WaitForSeconds(0.1f);
        canFire = true;
    }

    IEnumerator EmptyBoomstick()
    {
        emptyBoomstickSound.Play();
        yield return new WaitForSeconds(0.6f);
        canFire = true;
    }
}

