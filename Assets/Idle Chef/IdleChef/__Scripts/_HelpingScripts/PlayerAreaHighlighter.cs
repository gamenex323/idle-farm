using DG.Tweening;
using UnityEngine;

public class PlayerAreaHighlighter : MonoBehaviour
{
    private Vector3 _scale;
    private void Start()
    {
        _scale = transform.localScale;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            transform.DOScale(_scale * 1.15f, .15f).SetEase(Ease.Linear);
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            transform.DOScale(_scale, .15f).SetEase(Ease.Linear);
        }
    }
}