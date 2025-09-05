using System.Collections;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class PeeingTest : MonoBehaviour
{

    bool caninteract = true;
    public GameObject PeeParticle;

    public AudioSource PeeingSound;
    public AudioSource ZipPlayer;
    public AudioClip[] ZipClips;

    public FirstPersonController fpsscript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (caninteract)
        {
            if(Input.GetMouseButtonDown(0))
            {

                Ray ray = new Ray(transform.position, transform.forward);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, 100f))
                {

                    if (hit.collider.CompareTag("Toilet"))
                    {

                        // pee
                        StartCoroutine(PeeCO());

                    }

                }

            }
            

        }

    }


    IEnumerator PeeCO()
    {

        caninteract = false;
        ZipPlayer.PlayOneShot(ZipClips[0]);
        fpsscript.enabled = false;
        yield return new WaitForSeconds(0.5f);
        PeeParticle.SetActive(true);
        ParticleSystem ps = PeeParticle.gameObject.GetComponent<ParticleSystem>();
        PeeingSound.Play();
        yield return new WaitForSeconds(5f);
        fpsscript.enabled = true;
        ps.Stop();
        PeeingSound.Stop();
        ZipPlayer.PlayOneShot(ZipClips[1]);
        yield return new WaitForSeconds(1f);
        PeeParticle.SetActive(false);
        caninteract = true;

    }

}
