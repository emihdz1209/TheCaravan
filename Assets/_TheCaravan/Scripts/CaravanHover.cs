using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The pointer stays on a stationary hitbox while the artwork underneath it moves.
public sealed class CaravanHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    public enum Style { Button, Ingredient, Underline }

    private Button control;
    private Image art;
    private Style style;
    private Vector2 origin;
    private float amount;
    private bool over, pressed;
    private Action<Vector2> playHover;

    public void Configure(Button button, Image image, Style motion, Action<Vector2> playHover)
    {
        control = button;
        art = image;
        style = motion;
        this.playHover = playHover;
        origin = art.rectTransform.anchoredPosition;
        Pose(0);
    }

    public void OnPointerEnter(PointerEventData e)
    {
        over = true;
        if (control.IsInteractable() && !e.dragging) playHover(e.position);
    }
    public void OnPointerExit(PointerEventData e) => over = false;
    public void OnPointerDown(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left) pressed = true;
    }
    public void OnPointerUp(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left) pressed = false;
    }

    private void Update()
    {
        float target = over && control.IsInteractable() ? (pressed ? -.55f : 1f) : 0f;
        if (amount == target) return;
        amount = Mathf.Lerp(amount, target, 1f - Mathf.Exp(-21f * Time.unscaledDeltaTime));
        if (Mathf.Abs(amount - target) < .002f) amount = target;
        Pose(amount);
    }

    private void Pose(float t)
    {
        var rect = art.rectTransform;
        if (style == Style.Underline)
        {
            float reveal = Mathf.Abs(t);
            rect.localScale = new Vector3(.18f + .82f * reveal, 1, 1);
            art.canvasRenderer.SetAlpha(reveal);
            return;
        }
        bool ingredient = style == Style.Ingredient;
        float scale = 1f + (ingredient ? .09f : .025f) * t;
        rect.localScale = new Vector3(scale, scale, 1);
        // Place() creates top-left pivots; keep the painted centre over its slot.
        rect.anchoredPosition = origin + rect.rect.center * (1f - scale)
            + Vector2.up * ((ingredient ? 6f : 2f) * t);
    }

    private void OnDisable()
    {
        over = pressed = false;
        amount = 0;
        if (art) Pose(0);
    }
}
