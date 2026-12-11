using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;
    void Awake()
    {
                // Empêche les doublons si on recharge la scène
                 if (instance == null)
                    {
                        instance = this;
                        DontDestroyOnLoad(gameObject); // garde la musique entre les scènes
                    }
                    AudioSource src = GetComponent<AudioSource>();
                if (src != null && !src.isPlaying){
                     src.Play();
                }
                else if (instance != this)
                {
                    Destroy(gameObject); // supprime les doublons
                }
         }
}
    