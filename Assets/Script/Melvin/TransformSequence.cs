using System;
using DG.Tweening;
using UnityEngine;

[Serializable]
public class TransformSequence
{
    public RectTransform Target;
    public RectTransform KeyFrame;
    public Ease PositionEase = Ease.Linear;
    public Ease RotationEase = Ease.Linear;
    public Ease ScaleEase = Ease.Linear;
    public float Delay;
    public float Duration;
}
