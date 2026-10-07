using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace AlterunaFPS
{
    public partial class PlayerController
    {
        [Header("Health")]
        public float MaxHealth = 20f;

        private Health _health;
        private int _lastSpawnIndex;

        private void InitializeHealth()
        {
            _health = GetComponent<Health>();
            if (_isOwner)
            {
                _health.OnDeath.AddListener(OnDeath);
                _health.HealthPoints = MaxHealth;
            }
        }

        private void OnGUI()
        {
            if (!_isOwner || _health == null)
                return;

            float health = Mathf.Clamp(_health.HealthPoints, 0f, MaxHealth);
            float ratio = MaxHealth > 0f ? health / MaxHealth : 0f;
            const float width = 230f;
            const float height = 48f;
            Rect box = new Rect(22f, Screen.height - height - 22f, width, height);
            GUI.Box(box, GUIContent.none);
            GUI.Label(new Rect(box.x + 12f, box.y + 5f, width - 24f, 18f), $"HEALTH  {Mathf.CeilToInt(health)} / {Mathf.CeilToInt(MaxHealth)}");

            Color oldColor = GUI.color;
            GUI.color = Color.black;
            GUI.Box(new Rect(box.x + 12f, box.y + 27f, width - 24f, 10f), GUIContent.none);
            GUI.color = ratio > 0.35f ? new Color(0.24f, 0.82f, 0.38f) : new Color(0.92f, 0.18f, 0.16f);
            GUI.Box(new Rect(box.x + 12f, box.y + 27f, (width - 24f) * ratio, 10f), GUIContent.none);
            GUI.color = oldColor;
        }

        private void OnDeath(ushort senderID)
        {
            if (_possesed)
            {
                CinemachineVirtualCameraInstance.Instance.gameObject.SetActive(false);
                CinemachineVirtualCameraInstance.Instance.Follow(null);
                ScoreBoard.Instance.AddDeaths(Avatar.Possessor, 1);
                ScoreBoard.Instance.AddKills(senderID, 1);
            }

            _health.HealthPoints = MaxHealth;

            if (_offline)
            {
                transform.position = Vector3.zero;
            }
            else
            {
                int spawnIndex = 0;
                int spawnLocationsCount = Multiplayer.AvatarSpawnLocations.Count;

                if (spawnLocationsCount > 1)
                {
                    do
                    {
                        spawnIndex = Random.Range(0, spawnLocationsCount);
                    }
                    while (_lastSpawnIndex == spawnIndex);
                }
                else if (spawnLocationsCount <= 0)
                {
                    throw new IndexOutOfRangeException("AvatarSpawnLocations must be greater than zero.");
                }

                Transform spawn = spawnLocationsCount > 0
                    ? Multiplayer.AvatarSpawnLocations[spawnIndex]
                    : Multiplayer.AvatarSpawnLocation;

                _controller.enabled = false;
                transform.position = spawn.position;
                transform.rotation = spawn.rotation;
                _cinemachineTargetYaw = _bodyRotate = spawn.rotation.eulerAngles.y;
                _controller.enabled = true;
            }

            RespawnController.Respawn(gameObject);
        }
    }
}