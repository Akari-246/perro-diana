using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    public class Door : MonoBehaviour
    {
        public AudioSource asource;
        public AudioClip playerTouchSound;

        void Start()
        {
            asource = GetComponent<AudioSource>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                asource.PlayOneShot(playerTouchSound);
            }
        }
    }