using UnityEngine;

namespace IdleChef
{
    // [Wheat] makes a wheat field look natural: every plant gets its own turn, lean and a little size variety,
    // a warmer golden tint, and sways gently in the wind (own phase per plant). Values come from the plant's
    // position, so the field looks the same every time. Remote Config "newUI" = false keeps the old look.
    public class CropSway : MonoBehaviour
    {
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color Gold = new Color(1f, .9f, .7f);
        const float Amp = 3.5f, Speed = 1.6f;

        Quaternion _base;
        float _phase;

        public static void Dress(Transform t)
        {
            if (t.GetComponent<CropSway>()) return;
            var p = t.position;
            float h = Mathf.Abs(Mathf.Sin(p.x * 12.9898f + p.z * 78.233f) * 43758.5453f) % 1f;
            float h2 = (h * 7.31f) % 1f, h3 = (h * 3.17f + .5f) % 1f;
            t.Rotate(0, h * 360f, 0, Space.World);
            t.localScale *= Mathf.Lerp(.9f, 1.1f, h2);
            t.rotation = Quaternion.Euler((h2 - .5f) * 10f, 0, (h3 - .5f) * 10f) * t.rotation;
            var mpb = new MaterialPropertyBlock();
            foreach (var r in t.GetComponentsInChildren<Renderer>(true))
            {
                r.GetPropertyBlock(mpb);
                mpb.SetColor(BaseColor, Gold);
                r.SetPropertyBlock(mpb);
            }
            var s = t.gameObject.AddComponent<CropSway>();
            s._base = t.localRotation;
            s._phase = h * 6.283f;
        }

        void Update()
        {
            float k = Time.time * Speed + _phase;
            transform.localRotation = _base * Quaternion.Euler(Mathf.Sin(k) * Amp, 0, Mathf.Sin(k * .8f + 1.3f) * Amp * .6f);
        }
    }
}
