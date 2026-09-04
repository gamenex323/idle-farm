using IdleChef;
using UnityEngine;

namespace IdleChef
{


public class SetIcon : MonoBehaviour
{
    [SerializeField] private SpriteRenderer render;

    [SerializeField] private string name;
    private void Start()
    {
        render.sprite = InconsHandler.Instance.GetSprite(name);
    }
}

}