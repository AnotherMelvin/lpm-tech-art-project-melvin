using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls and the reward sequence presentation in the game.
/// This component manages animations, particle effects, and UI transitions
/// to create a cinematic reward reveal sequence when triggered.
/// </summary>
public class RewardSequenceController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject _keyFrames;
    [SerializeField] GameObject _boxStatic;
    [SerializeField] GameObject _rewardBox;
    [SerializeField] GameObject _pinwheelVFX;
    [SerializeField] ParticleSystem _rewardTitleVFX;
    [SerializeField] ParticleSystem _rewardItemVFX;

    [Header("Intial Sequence Settings")]
    [SerializeField] AppendSequence[] _initialSequences;

    [Header("Shake Settings")]
    [SerializeField] float _shakeDelay = 0.5f;
    [SerializeField] float _shakeDuration = 0.5f;
    [SerializeField] float _shakeStrength = 10f;
    [SerializeField] int _shakeVibrato = 10;

    [Header("Opening Sequence Settings")]
    [SerializeField] AppendSequence[] _openingSequences;

    [Header("Overlay Fade Settings")]
    [SerializeField] CanvasGroup _overlayCanvasGroup;
    [SerializeField] float _overlayFadeDelay;
    [SerializeField] float _overlayFadeDuration;
    [SerializeField] Ease _overlayFadeEase = Ease.Linear;

    [Header("Result Sequence Settings")]
    [SerializeField] AppendSequence[] _resultSequences;

    [Header("Spotlight Settings")]
    [SerializeField] Image[] _spotlightImages;
    [SerializeField] float _spotlightFillDelay;
    [SerializeField] float _spotlightFillDuration;
    [SerializeField] Ease _spotlightFillEase = Ease.Linear;

    private bool isPlaying = false;

    /// <summary>
    /// Initializes the reward sequence state.
    /// Ensures all objects and VFX start hidden or disabled
    /// before any sequence is triggered.
    /// </summary>
    void Awake()
    {
        _keyFrames.SetActive(false);
        _boxStatic.SetActive(true);
        _rewardBox.SetActive(false);
        _pinwheelVFX.SetActive(false);
        _rewardTitleVFX.Stop();
        _rewardItemVFX.Stop();

        foreach (var img in _spotlightImages)
        {
            img.fillAmount = 0;
        }
    }

    /// <summary>
    /// Starts the reward sequence if it is not already playing.
    /// Switches box states and triggers the initial animation sequence.
    /// </summary>
    public void StartSequence()
    {
        if (isPlaying) return;
        isPlaying = true;

        _boxStatic.SetActive(false);
        _rewardBox.SetActive(true);
        PlayInitialSequence();
    }

    /// <summary>
    /// Plays the configured initial sequence animations,
    /// then transitions to the shake sequence.
    /// </summary>
    private void PlayInitialSequence()
    {
        PlayAppendSequence(_initialSequences, PlayShakeSequence);
    }

    /// <summary>
    /// Plays a shake animation on the reward box,
    /// then transitions into the opening sequence.
    /// </summary>
    private void PlayShakeSequence()
    {
        _rewardBox.transform
            .DOShakeRotation(_shakeDuration, _shakeStrength, _shakeVibrato)
            .SetDelay(_shakeDelay)
            .OnComplete(PlayOpeningSequence);
    }

    /// <summary>
    /// Plays the overlay fade-in animation and
    /// triggers the opening sequences before moving into the result sequence.
    /// </summary>
    private void PlayOpeningSequence()
    {
        PlayFadeSequence(_overlayCanvasGroup, 1, _overlayFadeDuration, _overlayFadeDelay, _overlayFadeEase);
        PlayAppendSequence(_openingSequences, PlayResultSequence);
    }

    /// <summary>
    /// Animates the spotlight images sequentially,
    /// filling each one over the defined duration.
    /// </summary>
    private void PlaySpotlightSequence()
    {
        Sequence spotlightSequence = DOTween.Sequence();

        spotlightSequence.Append(_spotlightImages[0].DOFillAmount(1, _spotlightFillDuration).SetDelay(_spotlightFillDelay).SetEase(_spotlightFillEase));
        spotlightSequence.Append(_spotlightImages[1].DOFillAmount(1, _spotlightFillDuration).SetDelay(_spotlightFillDelay).SetEase(_spotlightFillEase));
        spotlightSequence.Append(_spotlightImages[2].DOFillAmount(1, _spotlightFillDuration).SetDelay(_spotlightFillDelay).SetEase(_spotlightFillEase));

        spotlightSequence.Play();
    }

    /// <summary>
    /// Activates VFX and plays the spotlight sequence,
    /// followed by the configured result animation sequences.
    /// </summary>
    private void PlayResultSequence()
    {
        _pinwheelVFX.SetActive(true);
        _rewardTitleVFX.Play();
        _rewardItemVFX.Play();
        PlaySpotlightSequence();
        PlayAppendSequence(_resultSequences);
    }

    /// <summary>
    /// Plays a sequence of appended transform animations (move, rotate, scale).
    /// Each step can be delayed and eased.
    /// </summary>
    /// <param name="appendSequence">The sequence configuration array.</param>
    /// <param name="onComplete">Optional callback when the sequence finishes.</param>
    private void PlayAppendSequence(AppendSequence[] appendSequence, Action onComplete = null)
    {
        Sequence sequence = DOTween.Sequence();

        foreach (var seq in appendSequence)
        {
            sequence.AppendInterval(seq.Delay);
            foreach (var transformSequence in seq.TransformSequences)
            {
                sequence.AppendInterval(transformSequence.Delay);

                if (transformSequence.Target != null && transformSequence.KeyFrame != null)
                {
                    sequence.Join(transformSequence.Target.DOMove(transformSequence.KeyFrame.position, transformSequence.Duration).SetEase(transformSequence.PositionEase));
                    sequence.Join(transformSequence.Target.DORotate(transformSequence.KeyFrame.eulerAngles, transformSequence.Duration).SetEase(transformSequence.RotationEase));
                    sequence.Join(transformSequence.Target.DOScale(transformSequence.KeyFrame.localScale, transformSequence.Duration).SetEase(transformSequence.ScaleEase));
                }
            }
        }

        sequence.AppendCallback(() => onComplete?.Invoke());
        sequence.Play();
    }

    /// <summary>
    /// Plays a fade animation on a <see cref="CanvasGroup"/>.
    /// Sets interactivity and raycast blocking based on target alpha value.
    /// </summary>
    /// <param name="canvasGroup">The target canvas group.</param>
    /// <param name="targetAlpha">Target alpha (0 = transparent, 1 = fully visible).</param>
    /// <param name="duration">Duration of the fade.</param>
    /// <param name="delay">Delay before starting fade.</param>
    /// <param name="ease">Easing type for the fade.</param>
    private void PlayFadeSequence(CanvasGroup canvasGroup, float targetAlpha, float duration, float delay, Ease ease)
    {
        canvasGroup.DOFade(targetAlpha, duration)
            .SetDelay(delay)
            .SetEase(ease)
            .OnComplete(() =>
            {
                canvasGroup.interactable = targetAlpha == 1;
                canvasGroup.blocksRaycasts = targetAlpha == 1;
            });
    }
}
