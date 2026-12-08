using UnityEngine;
using UnityEngine.UI;

public partial class CaravanGame
{
    private void CharacterArt(string key, float x, float y, float width, float height, int phase)
    {
        var image = Cut(key, x, y, width, height);
        var rect = image.rectTransform;
        rect.pivot = new Vector2(.5f, 0);
        rect.anchoredPosition += new Vector2(width * .5f, -height);
        var shadow = image.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(.12f, .055f, .16f, .34f);
        shadow.effectDistance = new Vector2(7, -8);
        image.gameObject.AddComponent<CaravanSway>().phase = phase;
    }
}

public sealed class CaravanSway : MonoBehaviour
{
    internal float phase;

    private void LateUpdate()
    {
        float t = Time.unscaledTime * 1.1f + phase * 1.7f;
        transform.localRotation = Quaternion.Euler(0, 0, .72f * Mathf.Sin(t) + .18f * Mathf.Sin(t * 1.73f));
    }
}
