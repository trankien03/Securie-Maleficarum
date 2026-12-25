using System;
using System.Collections.Generic;
using UnityEngine;

// Draws the flames of the burning axe skill. Every picture of the character has its own flame,
// placed so that it covers the axe in that pose
public class AxeFlame : MonoBehaviour
{
    [Serializable]
    private struct Pose
    {
        public Sprite character;
        public Sprite flame;
        public Vector2 position;
        public Vector2 axeHead;
    }

    [SerializeField] private SpriteRenderer characterRenderer;
    [SerializeField] private SpriteRenderer flameRenderer;
    [SerializeField] private ParticleSystem embers;
    [SerializeField] private float fadeTime = .25f;
    [SerializeField] private Pose[] poses;

    private readonly Dictionary<Sprite, Pose> poseOf = new Dictionary<Sprite, Pose>();
    private float strength;

    private void Awake()
    {
        foreach (Pose pose in poses)
            poseOf[pose.character] = pose;

        flameRenderer.enabled = false;
    }

    // After the animation picked the picture of this frame
    private void LateUpdate()
    {
        bool isBurning = SkillManager.instance.burningAxe.isBurning;
        strength = Mathf.MoveTowards(strength, isBurning ? 1 : 0, Time.deltaTime / fadeTime);

        bool hasFlame = poseOf.TryGetValue(characterRenderer.sprite, out Pose pose) && characterRenderer.color.a > 0;

        flameRenderer.enabled = hasFlame && strength > 0;

        if (flameRenderer.enabled)
        {
            flameRenderer.sprite = pose.flame;
            flameRenderer.color = new Color(1, 1, 1, strength);
            flameRenderer.transform.localPosition = pose.position;
            embers.transform.localPosition = pose.axeHead;
        }

        bool shouldEmit = hasFlame && isBurning;

        if (shouldEmit && !embers.isEmitting)
            embers.Play();
        else if (!shouldEmit && embers.isEmitting)
            embers.Stop();
    }
}
