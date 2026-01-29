using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CutsceneSequence : MonoBehaviour
{
    [System.Serializable]
    public class CutsceneStep
    {
        [Header("Animation")]
        public string animationName;
        public float duration = 2f;
        public float transitionTime = 0.25f;

        [Header("Movement")]
        public bool moveForward = false;
        public float moveSpeed = 1.5f;

        [Header("Sound")]
        public AudioClip soundClip;
        public bool loopSound = false;
        [Range(0f, 1f)] public float volume = 1f;
    }

    public Animator animator;
    public AudioSource audioSource;
    public List<CutsceneStep> steps = new List<CutsceneStep>();

    private bool isMoving = false;
    private float currentSpeed = 0f;

    void Start()
    {
        StartCoroutine(PlaySequence());
    }

    void Update()
    {
        if (isMoving)
        {
            transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
        }
    }

    IEnumerator PlaySequence()
    {
        foreach (CutsceneStep step in steps)
        {
            // Animation
            if (!string.IsNullOrEmpty(step.animationName))
            {
                animator.CrossFade(step.animationName, step.transitionTime);
            }

            // Movement
            isMoving = step.moveForward;
            currentSpeed = step.moveSpeed;

            // Sound
            HandleSound(step);

            yield return new WaitForSeconds(step.duration);

            StopSound();
        }

        isMoving = false;
    }

    void HandleSound(CutsceneStep step)
    {
        if (audioSource == null || step.soundClip == null) return;

        audioSource.clip = step.soundClip;
        audioSource.volume = step.volume;
        audioSource.loop = step.loopSound;
        audioSource.Play();
    }

    void StopSound()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}
