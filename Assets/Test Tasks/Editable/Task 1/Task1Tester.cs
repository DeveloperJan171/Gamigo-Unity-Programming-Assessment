using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GamigoAssessment;

public class Task1Tester : MonoBehaviour
{
    void Start()
    {
        // Test cases from the assignment
        uint test1 = 48778584;
        uint test2 = 17308459;

        Debug.Log($"<color=orange>Task 1 Test 1 (48778584):</color> Result: {DigitUtilities.AllDigitsUnique(test1)} (Expected: False)");
        Debug.Log($"<color=cyan>Task 1 Test 2 (17308459):</color> Result: {DigitUtilities.AllDigitsUnique(test2)} (Expected: True)");

        // Additional edge case check
        Debug.Log($"<color=white>Task 1 Edge Case (0):</color> Result: {DigitUtilities.AllDigitsUnique(0)} (Expected: True)");
    }
}