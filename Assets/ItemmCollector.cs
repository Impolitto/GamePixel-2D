using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace TP1
{
    public class ItemmCollector : MonoBehaviour
    {
        private int Cherries = 0;
        private AudioSource audioSource;
        [SerializeField] private Text CherriesText;
        [SerializeField] private AudioClip collectSound;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {

            if (collision.gameObject.CompareTag("cherry"))
            {
                if (audioSource != null && collectSound != null)
                {
                    audioSource.PlayOneShot(collectSound);
                }

                Destroy(collision.gameObject);
                Cherries++;
                CherriesText.text = "Cherries: " + Cherries;

            }
        }
    }
}
