using System.Collections;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class F2FPeeingSystem : MonoBehaviour
{

    private bool CanInteract = true;

    [SerializeField] private GameObject PeeParticle;
    [SerializeField] private ParticleSystem PP;

    [SerializeField] private AudioSource PeeingSource;
    [SerializeField] private AudioSource ZipPlayer;
    [SerializeField] private AudioClip[] ZipClips; // 0 = zip down, 1 = zip up

    [SerializeField] private FirstPersonController FpsScript;

    // Update is called once per frame
    void Update()
    {

        if(CanInteract == true)
        {

            if(Input.GetMouseButtonDown(0))
            {

                Ray ray = new Ray(transform.position, transform.forward);
                RaycastHit hit;

                if(Physics.Raycast(ray, out hit, 10f))
                {

                    if (hit.collider.CompareTag("Toilet"))
                    {

                        // pee
                        StartCoroutine(PeeCo());

                    }



                }


            }


        }

        
    }


    IEnumerator PeeCo()
    {

        CanInteract = false;
        ZipPlayer.PlayOneShot(ZipClips[0]);
        FpsScript.enabled = false;
        yield return new WaitForSeconds(0.5f);
        PeeParticle.SetActive(true);
        PeeingSource.Play();

        yield return new WaitForSeconds(5f);

        PeeingSource.Stop();
        ZipPlayer.PlayOneShot(ZipClips[1]);
        PP.Stop();
        yield return new WaitForSeconds(1f);

        PeeParticle.SetActive(false);
        FpsScript.enabled = true;
        CanInteract = true;

    }

}
