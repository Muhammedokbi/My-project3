using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace AlterunaFPS
{
    public class MenuInstance : MonoBehaviour
    {
        public static GameObject Instance;

        [SerializeField] private GameObject _menuObject;

        private void Awake()
        {
            Instance = _menuObject;
            _menuObject.SetActive(false);
            ConfigureUiInput();
            SetCursorForMenu(false);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                _menuObject.SetActive(!_menuObject.activeSelf);
            else if (Keyboard.current == null && Input.GetKeyDown(KeyCode.Escape))
                _menuObject.SetActive(!_menuObject.activeSelf);

            // The Resume button hides the menu directly, so derive cursor state from
            // the actual menu visibility instead of relying only on the Escape path.
            SetCursorForMenu(_menuObject.activeSelf);
        }

        private static void ConfigureUiInput()
        {
            EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
            if (eventSystem == null)
                return;

            StandaloneInputModule legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
                legacyModule.enabled = false;

            InputSystemUIInputModule inputModule = eventSystem.GetComponent<InputSystemUIInputModule>();
            if (inputModule == null)
                inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
            inputModule.AssignDefaultActions();
            eventSystem.enabled = true;
        }

        private static void SetCursorForMenu(bool menuOpen)
        {
            Cursor.visible = menuOpen;
            Cursor.lockState = menuOpen ? CursorLockMode.None : CursorLockMode.Locked;
        }

        public void LoadScene(int sceneIndex) => SceneManager.LoadScene(sceneIndex);
        public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}