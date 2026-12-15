using System.Collections;
using UnityEngine;

/// <summary>
/// Controls one reel: shows three symbols and animates them scrolling downwards.
/// It does not decide the result. It is told which symbol to stop on.
/// </summary>
public class SlotReel : MonoBehaviour
{
    [Tooltip("Seven, Cherries, Bell, BAR - in that order.")]
    [SerializeField] private Sprite[] symbolSprites;

    [SerializeField] private float symbolSpacing = 1f;
    [SerializeField] private float overshoot = 0.2f;    // how far it passes the stop, in symbols
    [SerializeField] private float settleTime = 0.15f;  // time taken to bounce back

    private SpriteRenderer[] slots;  // the three visible symbol objects
    private float position;          // how far the reel has scrolled, measured in symbols

    public bool IsSpinning { get; private set; }

    /// <summary>The symbol on the middle (winning) line.</summary>
    public SlotSymbol CurrentSymbol => (SlotSymbol)Wrap(Mathf.RoundToInt(position));

    private void Awake()
    {
        slots = GetComponentsInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        // Each reel begins on a random symbol.
        position = Random.Range(0, symbolSprites.Length);
        Draw();
    }

    /// <summary>Spins the reel and stops with the target symbol in the middle.</summary>
    public IEnumerator Spin(SlotSymbol target, float duration, int fullTurns)
    {
        if (IsSpinning) yield break;
        IsSpinning = true;

        int count = symbolSprites.Length;
        float start = position;
        int stepsToTarget = Wrap((int)target - Mathf.RoundToInt(start));
        float end = Mathf.RoundToInt(start) + fullTurns * count + stepsToTarget;

        // Speed up, spin, slow down, going slightly past the stop.
        yield return Move(start, end + overshoot, duration);
        // Settle back into place, like a mechanical reel.
        yield return Move(end + overshoot, end, settleTime);

        position = Wrap((int)end);
        Draw();
        IsSpinning = false;
    }

    private IEnumerator Move(float from, float to, float duration)
    {
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            position = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, time / duration));
            Draw();
            yield return null; // wait for the next frame
        }

        position = to;
        Draw();
    }

    // Places the three symbol objects to match the current scroll position.
    private void Draw()
    {
        int middle = Mathf.RoundToInt(position);

        for (int i = 0; i < slots.Length; i++)
        {
            int stripIndex = middle - 1 + i; // below, middle, above
            float y = (stripIndex - position) * symbolSpacing;

            slots[i].transform.localPosition = new Vector3(0f, y, 0f);
            slots[i].sprite = symbolSprites[Wrap(stripIndex)];
        }
    }

    // Keeps an index inside 0..3, including negative numbers.
    private int Wrap(int index)
    {
        int count = symbolSprites.Length;
        return ((index % count) + count) % count;
    }

    // Temporary test: in Play mode, right-click the component title and choose Test Spin.
    [ContextMenu("Test Spin")]
    private void TestSpin()
    {
        if (!Application.isPlaying) return;

        SlotSymbol target = (SlotSymbol)Random.Range(0, symbolSprites.Length);
        StartCoroutine(Spin(target, 2f, 3));
    }
}