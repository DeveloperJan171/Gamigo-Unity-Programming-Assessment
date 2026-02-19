using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TestTask.Editable
{
    public class ClientColors : MonoBehaviour
    {
        // Singleton instance so the Packet Handler can easily find this script
        public static ClientColors Instance;

        [Header("UI References")]
        [SerializeField] private GameObject colorPrefab;    // The small UI circle/box template
        [SerializeField] private Transform colorContainer;  // The Layout Group parent for the colors

        private void Awake()
        {
            // Standard singleton setup
            if (Instance == null) Instance = this;
        }

        // Triggered by the "Request Colors" button in the Unity UI
        public void OnRequestColorsClick()
        {
            // Ask the Packet Handler to send a request to the server
            ClientPacketsHandler.RequestColors();
        }

        // Called by ClientPacketsHandler when the server sends back the list of colors
        public void ReceiveColors(List<Color> colors)
        {
            // 1. Clear existing UI elements to make room for the new list
            foreach (Transform child in colorContainer)
            {
                Destroy(child.gameObject);
            }

            // 2. Loop through each color received from the server
            foreach (Color color in colors)
            {
                // Create a new UI object from the prefab inside the container
                GameObject newColorObj = Instantiate(colorPrefab, colorContainer);

                // Get the Image component and apply the server's color to it
                Image img = newColorObj.GetComponent<Image>();
                if (img != null)
                {
                    img.color = color;
                }
            }

            Debug.Log($"Client: Displayed {colors.Count} colors from server.");
        }
    }
}