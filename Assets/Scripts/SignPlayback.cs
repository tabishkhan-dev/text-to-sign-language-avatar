using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SignPlayback : MonoBehaviour
{
    [System.Serializable]
    public class SignData
    {
        public string animationName;
        public int startFrame;
        public int endFrame;

        public float ToSeconds(int frame, float fps) => frame / fps;
        public float Duration(float fps) => (endFrame - startFrame) / fps;
    }

    public TMP_InputField inputField;
    public Button playButton;
    public Animator animator;

    private const string MainStateName = "ArmatureAction";

    // ✅ Fine-tuned keyframes
    Dictionary<string, SignData> signDictionary = new Dictionary<string, SignData>()
    {
        { "A", new SignData { animationName = MainStateName, startFrame = 75,   endFrame = 205 } },
        { "B", new SignData { animationName = MainStateName, startFrame = 205, endFrame = 302 } },
        { "V", new SignData { animationName = MainStateName, startFrame = 302, endFrame = 430 } },
        { "L", new SignData { animationName = MainStateName, startFrame = 450, endFrame = 525 } },
        { "Y", new SignData { animationName = MainStateName, startFrame = 545, endFrame = 678 } },
        { "HELLO", new SignData { animationName = MainStateName, startFrame = 678, endFrame = 805 } },
        { "THANK YOU", new SignData { animationName = MainStateName, startFrame = 805, endFrame = 938 } },
        { "BYE", new SignData { animationName = MainStateName, startFrame = 938, endFrame = 1100 } }
    };

    void Start()
    {
        if (playButton != null)
        {
            playButton.onClick.AddListener(() =>
            {
                PlayFromText(inputField.text);
            });
        }
        else
        {
            Debug.LogError("Play button not assigned in Inspector!");
        }
    }

    // ✅ Public wrapper so other scripts (like VoiceInput) can call it
    public void PlayFromText(string inputText)
    {
        StopAllCoroutines();
        StartCoroutine(PlaySignSequence(inputText));
    }

    private IEnumerator PlaySignSequence(string inputText)
    {
        string upperText = inputText.ToUpper().Trim();

        if (signDictionary.ContainsKey(upperText))
        {
            yield return PlayAnimation(signDictionary[upperText]);
            yield break;
        }

        string[] words = upperText.Split(' ');
        foreach (string word in words)
        {
            if (signDictionary.ContainsKey(word))
            {
                yield return PlayAnimation(signDictionary[word]);
            }
            else
            {
                foreach (char c in word)
                {
                    string key = c.ToString();
                    if (signDictionary.ContainsKey(key))
                    {
                        yield return PlayAnimation(signDictionary[key]);
                    }
                    else
                    {
                        Debug.LogWarning("No sign found for: " + key);
                    }
                }
            }
        }
    }

    private IEnumerator PlayAnimation(SignData data)
    {
        if (animator.runtimeAnimatorController == null ||
            animator.runtimeAnimatorController.animationClips.Length == 0)
        {
            Debug.LogError("Animator has no clips! Check AnimatorController setup.");
            yield break;
        }

        AnimationClip clip = animator.runtimeAnimatorController.animationClips[0];
        float fps = clip.frameRate; 
        float clipLength = clip.length;

        float startTime = data.ToSeconds(data.startFrame, fps);
        float endTime = data.ToSeconds(data.endFrame, fps);
        float currentTime = startTime;

        animator.speed = 0f;
        animator.Play(data.animationName, 0, currentTime / clipLength);
        animator.Update(0);

        while (currentTime < endTime)
        {
            currentTime += Time.deltaTime;
            float normalizedTime = currentTime / clipLength;

            animator.Play(data.animationName, 0, normalizedTime);
            animator.Update(0);

            yield return null;
        }

        animator.Play("Idle", 0, 0f);
        animator.Update(0);
    }
}
