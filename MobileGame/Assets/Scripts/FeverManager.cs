using UnityEngine;
using UnityEngine.UI;
// Manages the Fever mode state, duration, and visual background feedback.
public class FeverManager : MonoBehaviour
{
    public static FeverManager Instance { get; private set; }

    public bool IsFeverActive { get; private set; } = false;

    [SerializeField] private Image backgroundImage = default;
    
    private float feverTimer = 0f;
    private const float FeverDuration = 5f;
    private const int FeverComboThreshold = 10;
    
    private Color originalBgColor;
    private readonly Color feverBgColor = new Color(0.25f, 0.08f, 0.35f, 1f);

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (backgroundImage != null)
        {
            originalBgColor = backgroundImage.color;
        }
    }

    private void Update()
    {
        if (IsFeverActive)
        {
            feverTimer -= Time.deltaTime;
            
            // Pulse the background color slightly for visual effect
            if (backgroundImage != null)
            {
                float pulse = Mathf.PingPong(Time.time * 2f, 0.2f);
                backgroundImage.color = Color.Lerp(feverBgColor, new Color(feverBgColor.r + pulse, feverBgColor.g, feverBgColor.b + pulse), 0.5f);
            }

            if (feverTimer <= 0f)
            {
                EndFever();
            }
        }
    }
    // Check if the player combo satisfies the threshold to start Fever Mode.
    public void CheckFever(int currentCombo)
    {
        if (!IsFeverActive && currentCombo >= FeverComboThreshold)
        {
            StartFever();
        }
    }

    private void StartFever()
    {
        IsFeverActive = true;
        feverTimer = FeverDuration;
        
        if (FeedbackManager.Instance != null)
        {
            Vector3 centerPos = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
            FeedbackManager.Instance.SpawnFeedback(centerPos, "FEVER TIME!!!", new Color(1f, 0.85f, 0f));
        }
    }

    private void EndFever()
    {
        IsFeverActive = false;
        if (backgroundImage != null)
        {
            backgroundImage.color = originalBgColor;
        }
    }
    // Reset Fever mode when game resets or stops.
    public void ResetFever()
    {
        if (IsFeverActive)
        {
            EndFever();
        }
    }
}
