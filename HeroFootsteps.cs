using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HeroFootsteps : MonoBehaviour
{
    private AudioSource footstepSource;
    [SerializeField] private float movementThreshold = 0.1f; // sensitivitas input

    void Start()
    {
        // Ambil komponen AudioSource dari Hero
        footstepSource = GetComponent<AudioSource>();
        footstepSource.playOnAwake = false;
        footstepSource.loop = true;
    }

    void Update()
    {
        // Baca input gerakan
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Hitung besar input
        bool isMoving = new Vector2(h, v).magnitude > movementThreshold;

        // Jika bergerak, mainkan suara langkah
        if (isMoving)
        {
            if (!footstepSource.isPlaying)
                footstepSource.Play();
        }
        else
        {
            if (footstepSource.isPlaying)
                footstepSource.Stop();
        }
    }
}
