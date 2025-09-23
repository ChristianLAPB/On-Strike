using UnityEngine;
using UnityEngine.UIElements;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource SFX;

    public AudioClip rolling;
    public AudioClip honking;
    public AudioClip flapping;
    //public AudioClip background;

    /*private void Start()
    {
        Debug.Log("start");
        bMusic.clip = background;
        bMusic.Play();

    }*/

    public void PlaySFX(AudioClip clip)
    {
        SFX.PlayOneShot(clip);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
