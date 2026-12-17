using UnityEngine;
using UnityEngine.EventSystems;

namespace TFight
{
    /// <summary>
    /// Mjesto u liniji koda gdje se pušta jedan CodePiece. Ako je slot zauzet, stari dio se vraća u zonu.
    /// Izgled se mijenja u prefabu CodeSlot.
    /// </summary>
    public class CodeSlot : MonoBehaviour, IDropHandler
    {
        [SerializeField] private UnityEngine.UI.Image background;

        public CodePiece Piece { get; private set; }
        public int Index { get; private set; }

        private TFightGame game;
        private Color normalColor;

        public void Init(TFightGame owner, int index)
        {
            game = owner;
            Index = index;
            if (background != null) normalColor = background.color;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (eventData.pointerDrag == null) return;
            CodePiece piece = eventData.pointerDrag.GetComponent<CodePiece>();
            if (piece == null || piece == Piece) return;

            if (Piece != null) Piece.ReturnToArea();
            Piece = piece;
            piece.PlaceInSlot(this);
            game.OnSlotsChanged();
        }

        public void Clear(CodePiece piece)
        {
            if (Piece == piece) Piece = null;
        }

        /// <summary>Vrati dio iz slota u zonu (npr. kad je krivo).</summary>
        public void Eject()
        {
            if (Piece == null) return;
            CodePiece p = Piece;
            Piece = null;
            p.ReturnToArea();
        }

        public void SetHighlight(Color? color)
        {
            if (background != null) background.color = color ?? normalColor;
        }
    }
}
