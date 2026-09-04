using System.Collections.Generic;
using IdleChef;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.UI;

public class MiniGameItem : MonoBehaviour
{
    [SerializeField] private Image image;

    [SerializeField] private List<Sprite> frames = new List<Sprite>();

    private int _currentFrame;

    public float speed;

    public float currentTime;

    [SerializeField] private bool bomb;

    private void OnEnable()
    {
        //image.sprite = MiniGameItems.Instance.GetIcon();
    }

    private void Start()
    {
        frames.MMShuffle();
    }

    private void Update()
    {
        if(MiniGameItems.Instance.gameOver)
            return;
        
        transform.position -= new Vector3(0,MiniGameItems.Instance.itemDropSpeed * Time.deltaTime,0);
        
        PlayAnimation();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        gameObject.SetActive(false);

        if (other.CompareTag("Player"))
        {
            if (bomb)
            {
                IdleChefEventController.OnGameOver?.Invoke();
            }
        }
    }

    void PlayAnimation()
    {
        currentTime += Time.deltaTime;
        
        if (currentTime >= speed)
        {
            image.sprite = frames[_currentFrame % frames.Count];
            _currentFrame++;
            currentTime = 0;
        }
    }
}
