using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GamigoAssessment; // Ensure this matches the namespace in your StringTools/SortUtilities script

public class Task2Tester : MonoBehaviour
{
    void Start()
    {
        RunSortTest();
    }

    private void RunSortTest()
    {
        string inputStr = "trion world network";
        string sortOrder = " oinewkrtdl"; // Space is index 0

        string result = StringUtilities.SortLetters(inputStr, sortOrder);

        // This is the EXACT string from the prompt. 
        // Count carefully: 'trion world network' has TWO spaces.
        // ' oinewkrtdl' says spaces come first.
        // So there should be TWO spaces at the start.
        string expected = "  oooinnewwkrrrttdl";

        Debug.Log($"Result Length: {result.Length} | Expected Length: {expected.Length}");

        // Brackets help see leading/trailing spaces in the console
        Debug.Log($"Actual:   [{result}]");
        Debug.Log($"Expected: [{expected}]");

        if (result == expected)
        {
            Debug.Log("<color=lime><b>SUCCESS: Matches exactly!</b></color>");
        }
        else
        {
            // Check for common mismatch: "trion world network" has 19 chars.
            // If your result length is different, the logic is skipping chars.
            Debug.Log("<color=red><b>FAILED: Mismatch found.</b></color>");
        }
    }
}