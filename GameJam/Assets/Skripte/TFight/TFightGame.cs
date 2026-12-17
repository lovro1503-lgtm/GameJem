using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace TFight
{

    public class TFightGame : MonoBehaviour
    {
        [Header("Leveli")]
        [SerializeField] private List<TFightLevel> levels = new List<TFightLevel>
        {
            new TFightLevel
            {
                hint = "Pomakni objekt na poziciju (2, 4, 2)",
                correctPieces = new[] { "transform", ".position", "=", "new Vector3", "(2, 4, 2)", ";" },
                decoyPieces = new[] { "New Vector3", ".rotation", "==", "(2, 4)" },
                completedCode = "transform.position = new Vector3(2, 4, 2);"
            },
            new TFightLevel
            {
                hint = "Uništi sve što uđe u trigger",
                correctPieces = new[] { "private void", "OnTriggerEnter", "(Collider other)", "{", "Destroy(", "other.gameObject", ");", "}" },
                decoyPieces = new[] { "OnCollisionEnter", "(Collision other)", "Destroy(this", "public int" },
                completedCode = "private void OnTriggerEnter(Collider other)\n{\n    Destroy(other.gameObject);\n}"
            },
            new TFightLevel
            {
                hint = "Aktiviraj ultu!",
                correctPieces = new[] { "public void", "AktivirajUltu()", "{", "Debug.Log(", "\"Samo nebo je granica\\n\"", "+ \"Make no mistake\"", ");", "}" },
                decoyPieces = new[] { "Debug.log(", "/n", "private int", "AktivirajUltu;", "- \"Make no mistake\"" },
                completedCode = "public void AktivirajUltu()\n{\n    Debug.Log(\"Samo nebo je granica\\n\" + \"Make no mistake\");\n}"
            }
        };

        [Header("Boss")]
        [Tooltip("Sličice bossa: [0] početak, [1] nakon levela 1, [2] nakon levela 2, [3] poražen. Prazno = koristi boje ispod.")]
        [SerializeField] private Sprite[] bossStages = new Sprite[4];
        [Tooltip("Boje za placeholder dok nema sličica.")]
        [SerializeField] private Color[] bossStageColors =
        {
            new Color(0.85f, 0.25f, 0.25f), new Color(0.9f, 0.55f, 0.2f), new Color(0.9f, 0.8f, 0.25f), new Color(0.35f, 0.35f, 0.4f)
        };
        [SerializeField] private UnityEngine.UI.Image bossImage;
        [SerializeField] private UnityEngine.UI.Image bossHealthFill;
        [SerializeField] private TMPro.TMP_Text bossStatusText;

        [Header("UI reference")]
        [SerializeField] private RectTransform slotsContainer;
        [SerializeField] private RectTransform piecesArea;
        [SerializeField] private RectTransform dragLayer;
        [SerializeField] private CanvasGroup boardGroup;
        [SerializeField] private TMPro.TMP_Text levelText;
        [SerializeField] private TMPro.TMP_Text hintText;
        [SerializeField] private TMPro.TMP_Text feedbackText;
        [SerializeField] private TMPro.TMP_Text consoleText;
        [SerializeField] private GameObject winPanel;
        [SerializeField] private UnityEngine.UI.Button restartButton;

        [Header("Prefabi")]
        [SerializeField] private CodePiece piecePrefab;
        [SerializeField] private CodeSlot slotPrefab;

        [Header("Podešavanja")]
        [SerializeField] private Color correctColor = new Color(0.3f, 0.8f, 0.4f);
        [SerializeField] private Color wrongColor = new Color(0.9f, 0.3f, 0.3f);
        [SerializeField] private float typeSpeed = 40f; // znakova u sekundi
        [SerializeField] private float delayBeforeNextLevel = 1f;
        [Tooltip("Kad je linija kriva, vrati samo krive dijelove (true) ili sve (false).")]
        [SerializeField] private bool ejectOnlyWrongPieces = true;

        [Header("Eventi")]
        public UnityEvent<int> onLevelCompleted;
        public UnityEvent onFightWon;
        
        [Header("Zvukovi")]
        [SerializeField] private AudioSource audioIzvor;
        [Tooltip("Tri zvuka, redom: level 1, level 2, level 3.")]
        [SerializeField] private AudioClip[] zvukoviUdarca = new AudioClip[3];

        [SerializeField] private AudioClip zvukNaPocetku;

        public RectTransform PiecesArea => piecesArea;
        public RectTransform DragLayer => dragLayer;
        public int CurrentLevel { get; private set; }
        public bool IsWon { get; private set; }

        private readonly List<CodeSlot> slots = new List<CodeSlot>();
        private readonly List<CodePiece> pieces = new List<CodePiece>();
        private string consoleLog = "";
        private bool busy;

        private void Awake()
        {
            if (restartButton != null) restartButton.onClick.AddListener(RestartFight);
            if (audioIzvor == null) audioIzvor = GetComponent<AudioSource>();
        }

        private void Start()
        {
            RestartFight();
            audioIzvor.PlayOneShot(zvukNaPocetku);
        }
        private void PustiZvukUdarca(int indeks)
        {
            if (indeks < 0 || indeks >= zvukoviUdarca.Length || zvukoviUdarca[indeks] == null)
                return;

            audioIzvor.PlayOneShot(zvukoviUdarca[indeks]);
        }

        public void RestartFight()
        {
            StopAllCoroutines();
            IsWon = false;
            consoleLog = "";
            if (consoleText != null) consoleText.text = "";
            if (winPanel != null) winPanel.SetActive(false);
            SetBossStage(0);
            StartLevel(0);
        }

        public void StartLevel(int index)
        {
            CurrentLevel = Mathf.Clamp(index, 0, levels.Count - 1);
            TFightLevel level = levels[CurrentLevel];
            ClearBoard();

            if (levelText != null) levelText.text = $"Level {CurrentLevel + 1}/{levels.Count}";
            if (hintText != null) hintText.text = level.hint;
            SetFeedback("", Color.white);

            for (int i = 0; i < level.correctPieces.Length; i++)
            {
                CodeSlot slot = Instantiate(slotPrefab, slotsContainer);
                slot.Init(this, i);
                slots.Add(slot);
            }

            var codes = new List<string>(level.correctPieces);
            if (level.decoyPieces != null) codes.AddRange(level.decoyPieces);
            Shuffle(codes);

            Canvas.ForceUpdateCanvases();
            Vector2 pieceSize = ((RectTransform)piecePrefab.transform).sizeDelta;
            List<Vector2> positions = ScatterPositions(codes.Count, pieceSize);
            for (int i = 0; i < codes.Count; i++)
            {
                CodePiece piece = Instantiate(piecePrefab, piecesArea);
                piece.Init(this, codes[i], positions[i]);
                pieces.Add(piece);
            }

            SetBoardInteractable(true);
        }

        /// <summary>Zovu ga slotovi i dijelovi kad se nešto promijeni.</summary>
        public void OnSlotsChanged()
        {
            if (busy || IsWon) return;
            foreach (CodeSlot s in slots) s.SetHighlight(null);
            foreach (CodeSlot s in slots)
                if (s.Piece == null) return;
            CheckAnswer();
        }

        private void CheckAnswer()
        {
            string[] correct = levels[CurrentLevel].correctPieces;
            bool allCorrect = true;
            for (int i = 0; i < slots.Count; i++)
                if (slots[i].Piece.Code != correct[i]) { allCorrect = false; break; }

            if (allCorrect) StartCoroutine(SolvedRoutine());
            else StartCoroutine(WrongRoutine(correct));
        }

        private IEnumerator SolvedRoutine()
        {
            busy = true;
            SetBoardInteractable(false);
            foreach (CodeSlot s in slots) s.Piece.SetColor(correctColor);
            SetFeedback("Točno!", correctColor);

            yield return TypeToConsole(levels[CurrentLevel].completedCode);

            SetBossStage(CurrentLevel + 1);
            PustiZvukUdarca(CurrentLevel);
            yield return ShakeBoss();
            onLevelCompleted?.Invoke(CurrentLevel);

            yield return new WaitForSeconds(delayBeforeNextLevel);
            busy = false;

            if (CurrentLevel + 1 < levels.Count) StartLevel(CurrentLevel + 1);
            else Win();
        }

        private IEnumerator WrongRoutine(string[] correct)
        {
            busy = true;
            SetBoardInteractable(false);
            SetFeedback("Greška u kodu! Pokušaj ponovno.", wrongColor);
            for (int i = 0; i < slots.Count; i++)
            {
                bool wrong = slots[i].Piece.Code != correct[i];
                if (wrong || !ejectOnlyWrongPieces) slots[i].SetHighlight(wrongColor);
            }

            yield return new WaitForSeconds(0.8f);

            for (int i = 0; i < slots.Count; i++)
            {
                bool wrong = slots[i].Piece != null && slots[i].Piece.Code != correct[i];
                if (wrong || !ejectOnlyWrongPieces) slots[i].Eject();
                slots[i].SetHighlight(null);
            }
            busy = false;
            SetBoardInteractable(true);
        }

        private void Win()
        {
            IsWon = true;
            ClearBoard();
            if (hintText != null) hintText.text = "";
            if (levelText != null) levelText.text = "";
            SetFeedback("", Color.white);
           // Scena nakon
           SceneManager.LoadScene(4);
            onFightWon?.Invoke();
        }

        private IEnumerator TypeToConsole(string code)
        {
            string prefix = consoleLog.Length > 0 ? consoleLog + "\n\n" : "";
            for (int i = 1; i <= code.Length; i++)
            {
                if (consoleText != null) consoleText.text = prefix + code.Substring(0, i) + "_";
                yield return new WaitForSeconds(1f / typeSpeed);
            }
            consoleLog = prefix + code;
            if (consoleText != null) consoleText.text = consoleLog;
        }

        private void SetBossStage(int stage)
        {
            int max = levels.Count;
            stage = Mathf.Clamp(stage, 0, max);
            if (bossImage != null)
            {
                Sprite sprite = stage < bossStages.Length ? bossStages[stage] : null;
                if (sprite != null)
                {
                    bossImage.sprite = sprite;
                    bossImage.color = Color.white;
                }
                else if (stage < bossStageColors.Length)
                {
                    bossImage.color = bossStageColors[stage];
                }
            }
            if (bossHealthFill != null)
            {
                // Traka se skraćuje preko desnog anchora, pa radi sa bilo kojim spriteom.
                RectTransform fill = bossHealthFill.rectTransform;
                fill.anchorMax = new Vector2(1f - (float)stage / max, fill.anchorMax.y);
            }
            if (bossStatusText != null)
                bossStatusText.text = stage >= max ? "Tomislav je poražen!" : $"Tomislav  HP {max - stage}/{max}";
        }

        private IEnumerator ShakeBoss()
        {
            if (bossImage == null) yield break;
            RectTransform t = bossImage.rectTransform;
            Vector2 start = t.anchoredPosition;
            for (float time = 0; time < 0.4f; time += Time.deltaTime)
            {
                t.anchoredPosition = start + Random.insideUnitCircle * 15f;
                yield return null;
            }
            t.anchoredPosition = start;
        }

        private void ClearBoard()
        {
            foreach (CodePiece p in pieces) if (p != null) Destroy(p.gameObject);
            foreach (CodeSlot s in slots) if (s != null) Destroy(s.gameObject);
            pieces.Clear();
            slots.Clear();
        }

        private void SetBoardInteractable(bool value)
        {
            if (boardGroup != null) boardGroup.blocksRaycasts = value;
        }

        private void SetFeedback(string text, Color color)
        {
            if (feedbackText == null) return;
            feedbackText.text = text;
            feedbackText.color = color;
        }

        private List<Vector2> ScatterPositions(int count, Vector2 size)
        {
            Rect r = piecesArea.rect;
            float maxX = Mathf.Max(0, r.width * 0.5f - size.x * 0.5f - 10f);
            float maxY = Mathf.Max(0, r.height * 0.5f - size.y * 0.5f - 10f);
            var result = new List<Vector2>();
            for (int i = 0; i < count; i++)
            {
                Vector2 best = Vector2.zero;
                float bestDist = -1f;
                // Probaj više nasumičnih mjesta i uzmi ono najudaljenije od ostalih dijelova.
                for (int tries = 0; tries < 40; tries++)
                {
                    var candidate = new Vector2(Random.Range(-maxX, maxX), Random.Range(-maxY, maxY));
                    float minDist = float.MaxValue;
                    foreach (Vector2 other in result)
                    {
                        Vector2 d = candidate - other;
                        minDist = Mathf.Min(minDist, Mathf.Max(Mathf.Abs(d.x) / size.x, Mathf.Abs(d.y) / size.y));
                    }
                    if (minDist > bestDist) { bestDist = minDist; best = candidate; }
                    if (minDist >= 1.15f) break;
                }
                result.Add(best);
            }
            return result;
        }

        private static void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
