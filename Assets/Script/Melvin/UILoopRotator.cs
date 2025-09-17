using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class UILoopRotator : MonoBehaviour
{
    [SerializeField] float _rotationSpeed;
    [SerializeField] bool _counterClockwise;

    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        float rotationThisFrame = (_counterClockwise ? 1 : -1) * _rotationSpeed * Time.deltaTime;
        rectTransform.Rotate(0, 0, rotationThisFrame);
    }
}
