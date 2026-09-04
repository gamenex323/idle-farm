using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{


    public class SetImageIcon : MonoBehaviour
    {
        [SerializeField] private Image render;

        [SerializeField] private string name;
        private void Start()
        {
            render.sprite = InconsHandler.Instance.GetSprite(name);
        }
    }

}