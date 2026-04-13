using UnityEngine;
using UnityEngine.UIElements;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource SFX;
    [SerializeField] AudioSource Music;

    public AudioClip rolling;
    public AudioClip rightRolling;
    public AudioClip leftRolling;
    public AudioClip honking;
    public AudioClip flapping;
    public AudioClip background;
    //public AudioClip background;

    /*private void Start()
    {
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
