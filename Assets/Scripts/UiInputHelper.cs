using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Routes UI clicks through StandaloneInputModule (works with Active Input Handling = Both).
/// Use on menu / pause; PlayerInput stays off until gameplay.
/// </summary>
public static class UiInputHelper
{
    public static void UseMenuInput(PlayerInput playerInput = null)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

#if ENABLE_INPUT_SYSTEM
        playerInput ??= FindPlayerInput();
        if (playerInput != null)
        {
            playerInput.DeactivateInput();
            playerInput.enabled = false;
        }
#endif

        var eventSystem = EventSystem.current ?? Object.FindObjectOfType<EventSystem>();
        if (eventSystem == null)
            return;

#if ENABLE_INPUT_SYSTEM
        var inputSystemUi = eventSystem.GetComponent<InputSystemUIInputModule>();
        if (inputSystemUi != null)
            inputSystemUi.enabled = false;
#endif

        var standalone = eventSystem.GetComponent<StandaloneInputModule>();
        if (standalone == null)
            standalone = eventSystem.gameObject.AddComponent<StandaloneInputModule>();
        standalone.enabled = true;
    }

    public static void UseGameplayInput(PlayerInput playerInput = null)
    {
#if ENABLE_INPUT_SYSTEM
        playerInput ??= FindPlayerInput();
        if (playerInput != null)
        {
            playerInput.enabled = true;
            playerInput.ActivateInput();
        }
#endif

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

#if ENABLE_INPUT_SYSTEM
    static PlayerInput FindPlayerInput()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        return player != null ? player.GetComponent<PlayerInput>() : null;
    }
#endif
}
