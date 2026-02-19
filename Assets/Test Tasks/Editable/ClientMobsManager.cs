using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TestTask.NonEditable;

namespace TestTask.Editable
{
    public class ClientMobsManager : MonoBehaviour
    {
        // Singleton instance allowing the ClientPacketsHandler to find and update the UI
        public static ClientMobsManager Instance;

        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI monsterNameText; // Displays the name (e.g., "Goblin")
        [SerializeField] private Image monsterImage;             // Displays the monster's sprite
        [SerializeField] private Image healthBarFill;           // The sliding part of the health bar
        [Tooltip("Optional: Drag the parent object of the Health Bar here to hide the background too")]
        [SerializeField] private GameObject healthBarParent;    // The container for the whole health UI

        [Header("Monster Sprites")]
        [SerializeField] private Sprite orcSprite;
        [SerializeField] private Sprite trollSprite;
        [SerializeField] private Sprite dragonSprite;
        [SerializeField] private Sprite skeletonSprite;
        [SerializeField] private Sprite goblinSprite;

        private void Awake()
        {
            // Set up singleton
            if (Instance == null) Instance = this;
        }

        private void Start()
        {
            // Hide all monster UI elements when the game starts.
            // They stay hidden until a successful login triggers a monster sync.
            SetMonsterUIVisible(false);
        }

        // Triggered by the "Attack/Damage" button in the Unity scene
        public void OnDamageClick()
        {
            // Sends a damage packet to the server for the current monster
            ClientPacketsHandler.SendDamageRequest();
        }

        // Helper method to toggle visibility of all monster-related UI components
        private void SetMonsterUIVisible(bool isVisible)
        {
            if (monsterNameText != null) monsterNameText.gameObject.SetActive(isVisible);
            if (monsterImage != null) monsterImage.gameObject.SetActive(isVisible);

            // If a specific parent object is assigned, toggle that (hides background + bar)
            if (healthBarParent != null)
            {
                healthBarParent.SetActive(isVisible);
            }
            // Fallback: Just hide the parent of the fill image
            else if (healthBarFill != null)
            {
                healthBarFill.transform.parent.gameObject.SetActive(isVisible);
            }
        }
        // Called by ClientPacketsHandler when new monster data arrives from the server
        public void UpdateMonster(int id, MonsterNames type, float maxHealth, float currentHealth)
        {
            // 1. Reveal the UI now that we actually have a monster to show
            SetMonsterUIVisible(true);

            // 2. Set the text name
            if (monsterNameText != null)
                monsterNameText.text = type.ToString();

            // 3. Select and apply the correct sprite based on the monster type
            if (monsterImage != null)
            {
                switch (type)
                {
                    case MonsterNames.Goblin: monsterImage.sprite = goblinSprite; break;
                    case MonsterNames.Orc: monsterImage.sprite = orcSprite; break;
                    case MonsterNames.Troll: monsterImage.sprite = trollSprite; break;
                    case MonsterNames.Dragon: monsterImage.sprite = dragonSprite; break;
                    case MonsterNames.Skeleton: monsterImage.sprite = skeletonSprite; break;
                }
            }

            // 4. Update the health bar fill amount (Current / Max)
            if (healthBarFill != null)
            {
                healthBarFill.fillAmount = currentHealth / maxHealth;
            }

            Debug.Log($"Client: Updated UI for {type}. Health: {currentHealth}/{maxHealth}");
        }
    }
}