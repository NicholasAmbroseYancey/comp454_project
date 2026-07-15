using UnityEngine;

public class Footsteps : MonoBehaviour
{
    public AudioSource footstepsSound;
    public CharacterController characterController;

    void Update()
    {
        Vector3 velocity = characterController.velocity;
        velocity.y = 0f;

        if (velocity.magnitude > 0.1f)
        {
            if (!footstepsSound.isPlaying)
                footstepsSound.Play();
        }
        else
        {
            if (footstepsSound.isPlaying)
                footstepsSound.Stop();
        }
    }
}