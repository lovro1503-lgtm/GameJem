using UnityEngine;
using UnityEngine.EventSystems;

namespace TFight
{
    /// <summary>
    /// Jedan dio koda koji se vuče mišem/prstom. Radi preko EventSystema (InputSystemUIInputModule),
    /// pa podržava novi Input System bez ikakvih Input akcija.
    /// Izgled se mijenja u prefabu CodePiece (Image + Label).
    /// </summary>
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class CodePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private TMPro.TMP_Text label;
        [SerializeField] private UnityEngine.UI.Image background;
        [SerializeField] private float dragScale = 1.08f;

        public string Code { get; private set; }
        public CodeSlot CurrentSlot { get; private set; }

        private RectTransform rect;
        private CanvasGroup canvasGroup;
        private Canvas rootCanvas;
        private TFightGame game;
        private Vector2 homePosition;
        private Vector2 baseSize;
        private bool droppedOnSlot;

        private void Awake()
        {
            rect = (RectTransform)transform;
            canvasGroup = GetComponent<CanvasGroup>();
            baseSize = rect.sizeDelta;
        }

        public void Init(TFightGame owner, string code, Vector2 startPosition)
        {
            game = owner;
            Code = code;
            if (label != null) label.text = code;
            rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
            homePosition = startPosition;
            ReturnToArea(startPosition);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            droppedOnSlot = false;
            if (CurrentSlot != null)
            {
                CurrentSlot.Clear(this);
                CurrentSlot = null;
                game.OnSlotsChanged();
            }

            // Prebaci na drag layer (iznad svega) i zadrži poziciju na ekranu.
            Vector3 worldPos = rect.position;
            rect.SetParent(game.DragLayer, false);
            SetCenteredAnchors();
            rect.position = worldPos;
            rect.localScale = Vector3.one * dragScale;
            canvasGroup.blocksRaycasts = false; // da slot ispod primi OnDrop
        }

        public void OnDrag(PointerEventData eventData)
        {
            rect.anchoredPosition += eventData.delta / rootCanvas.scaleFactor;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            canvasGroup.blocksRaycasts = true;
            rect.localScale = Vector3.one;
            if (droppedOnSlot) return;

            // Pušten u zonu s dijelovima -> ostaje tamo. Inače se vraća na svoje mjesto.
            RectTransform area = game.PiecesArea;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eventData.position, eventData.pressEventCamera, out Vector2 local)
                && area.rect.Contains(local))
            {
                homePosition = ClampInside(area, local);
            }
            ReturnToArea(homePosition);
        }

        /// <summary>Poziva CodeSlot kad je dio pušten na njega.</summary>
        public void PlaceInSlot(CodeSlot slot)
        {
            droppedOnSlot = true;
            CurrentSlot = slot;
            rect.SetParent(slot.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
        }

        /// <summary>Vraća dio u zonu s razbacanim dijelovima.</summary>
        public void ReturnToArea() => ReturnToArea(homePosition);

        private void ReturnToArea(Vector2 position)
        {
            CurrentSlot = null;
            rect.SetParent(game.PiecesArea, false);
            SetCenteredAnchors();
            rect.anchoredPosition = position;
            rect.localScale = Vector3.one;
        }

        public void SetColor(Color color)
        {
            if (background != null) background.color = color;
        }

        private void SetCenteredAnchors()
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = baseSize;
        }

        private Vector2 ClampInside(RectTransform area, Vector2 local)
        {
            Rect r = area.rect;
            float hx = baseSize.x * 0.5f, hy = baseSize.y * 0.5f;
            // local je relativan na pivot zone; pozicija dijela je relativna na centar zone.
            Vector2 center = r.center;
            float x = Mathf.Clamp(local.x, r.xMin + hx, r.xMax - hx) - center.x;
            float y = Mathf.Clamp(local.y, r.yMin + hy, r.yMax - hy) - center.y;
            return new Vector2(x, y);
        }
    }
}
