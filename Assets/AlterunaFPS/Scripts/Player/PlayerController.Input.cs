using Alteruna.Multiplayer.Unity.InputSynchronizable;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AlterunaFPS
{
	public partial class PlayerController
	{
		private SyncedAxis _horizontal;
		private SyncedAxis _vertical;
		
		private SyncedKey _jump;
		private SyncedKey _sprint;
		private SyncedKey _reload;
		private SyncedKey _camera;
		private SyncedKey _leanLeft;
		private SyncedKey _leanRight;
		
		private InputSynchronizable _input;

		[Header("Input")]
		[SerializeField, Min(0.1f)] private float _mouseSensitivity = 2.5f;
		private float MouseX => Mouse.current != null
			? Mouse.current.delta.ReadValue().x * 0.1f * _mouseSensitivity
			: Input.GetAxisRaw("Mouse X") * _mouseSensitivity;
		private float MouseY => Mouse.current != null
			? Mouse.current.delta.ReadValue().y * 0.1f * _mouseSensitivity
			: Input.GetAxisRaw("Mouse Y") * _mouseSensitivity;
		private bool _offlineCameraToggle;
		private float HorizontalInput => _offline
			? OfflineHorizontal()
			: _horizontal;
		private float VerticalInput => _offline
			? OfflineVertical()
			: _vertical;
		private bool JumpInput => _offline ? OfflineKeyDown(KeyCode.Space) : _jump;
		private bool SprintInput => _offline ? OfflineKeyHeld(KeyCode.LeftShift) : _sprint;
		private bool ReloadInput => _offline ? OfflineKeyDown(KeyCode.R) : _reload;
		private float LeanInput =>
			(_offline ? (OfflineKeyHeld(KeyCode.E) ? 1f : 0f) : (_leanRight ? 1f : 0f)) -
			(_offline ? (OfflineKeyHeld(KeyCode.Q) ? 1f : 0f) : (_leanLeft ? 1f : 0f));
		private bool CameraInput
		{
			get
			{
				if (_offline && OfflineKeyDown(KeyCode.V))
					_offlineCameraToggle = !_offlineCameraToggle;

				return _offline ? _offlineCameraToggle : _camera;
			}
		}
		
		private void InitializeInput()
		{
			if (_isOwner)
			{
				SetGameplayCursor(true);
			}

			// Offline play reads Unity input directly and does not need Alteruna's input bridge.
			if (_offline)
				return;
			
			_input = GetComponent<InputSynchronizable>();
			if (_input == null)
			{
				Debug.LogError("PlayerController requires an InputSynchronizable component for multiplayer input.", this);
				return;
			}
			
			_horizontal = new SyncedAxis(_input, "Horizontal");
			_vertical = new SyncedAxis(_input, "Vertical");
			
			_jump = new SyncedKey(_input, KeyCode.Space, SyncedKey.KeyMode.KeyDown); 
			_sprint = new SyncedKey(_input, KeyCode.LeftShift);
			_reload = new SyncedKey(_input, KeyCode.R, SyncedKey.KeyMode.KeyDown);
			_camera = new SyncedKey(_input, KeyCode.V, SyncedKey.KeyMode.ToggleKeyDown);
			_leanLeft = new SyncedKey(_input, KeyCode.Q);
			_leanRight = new SyncedKey(_input, KeyCode.E);
		}

		private static void SetGameplayCursor(bool gameplay)
		{
			Cursor.visible = !gameplay;
			Cursor.lockState = gameplay ? CursorLockMode.Locked : CursorLockMode.None;
		}

		private void UpdateOfflineCursor()
		{
			if (!_offline || !_isOwner)
				return;

			bool menuOpen = MenuInstance.Instance != null && MenuInstance.Instance.activeSelf;
			if (menuOpen)
			{
				if (Cursor.lockState != CursorLockMode.None)
					SetGameplayCursor(false);
				return;
			}

			// Clicking the game reacquires the pointer if Unity released it.
			if (Cursor.lockState != CursorLockMode.Locked && MousePressedThisFrame())
				SetGameplayCursor(true);
		}

		private static float OfflineHorizontal()
		{
			var keyboard = Keyboard.current;
			if (keyboard == null) return Input.GetAxisRaw("Horizontal");
			return (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f) -
			       (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
		}

		private static float OfflineVertical()
		{
			var keyboard = Keyboard.current;
			if (keyboard == null) return Input.GetAxisRaw("Vertical");
			return (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f) -
			       (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
		}

		private static bool OfflineKeyHeld(KeyCode key)
		{
			var keyboard = Keyboard.current;
			return keyboard != null ? keyboard[ToInputKey(key)].isPressed : Input.GetKey(key);
		}

		private static bool OfflineKeyDown(KeyCode key)
		{
			var keyboard = Keyboard.current;
			return keyboard != null ? keyboard[ToInputKey(key)].wasPressedThisFrame : Input.GetKeyDown(key);
		}

		private static Key ToInputKey(KeyCode key)
		{
			switch (key)
			{
				case KeyCode.Space: return Key.Space;
				case KeyCode.LeftShift: return Key.LeftShift;
				case KeyCode.R: return Key.R;
				case KeyCode.V: return Key.V;
				case KeyCode.Q: return Key.Q;
				case KeyCode.E: return Key.E;
				default: return Key.None;
			}
		}

		private static bool MousePressedThisFrame() => Mouse.current != null
			? Mouse.current.leftButton.wasPressedThisFrame
			: Input.GetMouseButtonDown(0);
		private static bool MouseHeld() => Mouse.current != null
			? Mouse.current.leftButton.isPressed
			: Input.GetMouseButton(0);
		private static bool MouseRightHeld() => Mouse.current != null
			? Mouse.current.rightButton.isPressed
			: Input.GetMouseButton(1);
	}
}
