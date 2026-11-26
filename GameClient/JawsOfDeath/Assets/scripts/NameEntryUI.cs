using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using StarterAssets;

public class NameEntryUI : MonoBehaviour
{
    public static string PlayerName { get; private set; }

    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text messageText;              // optional
    [SerializeField] private StarterAssetsInputs starterInputs; // on PlayerArmature
    [SerializeField] private PlayerInput playerInput;           // on PlayerArmature
    [SerializeField] private MonoBehaviour[] disableWhileNaming; // e.g. PlayerShoot

    private const int MaxLength = 20;

    private void Start()
    {
        PauseGame();
        nameInput.characterLimit = MaxLength;
        nameInput.onSubmit.AddListener(OnSubmit);
        if (messageText != null) messageText.text = "Press ENTER to begin";
        FocusInput();
    }

    private void Update()
    {
        // Keep the box focused so the player can always type.
        if (!nameInput.isFocused) FocusInput();
    }

    private void FocusInput()
    {
        nameInput.Select();
        nameInput.ActivateInputField();
    }

    private void OnSubmit(string value)
    {
        string name = value.Trim();
        if (name.Length == 0 || name.Length > MaxLength)
        {
            if (messageText != null) messageText.text = "Enter a name (1-20 characters)";
            FocusInput();
            return;
        }

        PlayerName = name;

        // Send the name to the backend (the game still starts if the backend is offline).
        if (ApiClient.Instance != null) ApiClient.Instance.RegisterPlayer(name);

        StartGame();
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (starterInputs != null)
        {
            starterInputs.cursorLocked = false;
            starterInputs.cursorInputForLook = false;
            starterInputs.look = Vector2.zero;
            starterInputs.move = Vector2.zero;
        }
        if (playerInput != null) playerInput.enabled = false;
        foreach (var b in disableWhileNaming) if (b != null) b.enabled = false;
    }

    private void StartGame()
    {
        nameInput.onSubmit.RemoveListener(OnSubmit);

        if (playerInput != null) playerInput.enabled = true;
        foreach (var b in disableWhileNaming) if (b != null) b.enabled = true;
        if (starterInputs != null)
        {
            starterInputs.cursorLocked = true;
            starterInputs.cursorInputForLook = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;

        gameObject.SetActive(false); // hides the whole name screen
    }
}