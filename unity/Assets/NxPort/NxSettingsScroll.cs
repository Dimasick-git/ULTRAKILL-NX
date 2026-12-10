using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NxPort
{
    public sealed class NxSettingsScroll : MonoBehaviour
    {
        ScrollRect scroll;
        GameObject previous;

        void Awake() => scroll = GetComponent<ScrollRect>();
        void OnEnable() => previous = null;

        void LateUpdate()
        {
            var events = EventSystem.current;
            var selected = events ? events.currentSelectedGameObject : null;
            if (selected == previous) return;
            previous = selected;
            // Moving the content beneath a pressed finger can cancel a valid click.
            if (events && events.TryGetComponent<NxTouchModule>(out var touch) && touch.Holding) return;
            if (selected && selected.transform is RectTransform row && scroll.content && row.IsChildOf(scroll.content))
                Reveal(scroll, row);
        }

        internal static void Reveal(ScrollRect scroll, RectTransform row)
        {
            var viewport = scroll.viewport ? scroll.viewport : (RectTransform)scroll.transform;
            var rowBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, row);
            var contentBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, scroll.content);
            float range = contentBounds.size.y - viewport.rect.height;
            if (range <= 0.01f) return;
            float offset = rowBounds.max.y > viewport.rect.yMax ? viewport.rect.yMax - rowBounds.max.y
                : rowBounds.min.y < viewport.rect.yMin ? viewport.rect.yMin - rowBounds.min.y : 0f;
            if (Mathf.Abs(offset) <= 0.01f) return;
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition - offset / range);
        }
    }
}
