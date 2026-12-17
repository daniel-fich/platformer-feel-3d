using UnityEngine;

public static class Utility
{
    // Floating point //
    public static float Normalize(float a)
    {
        if (0f < a) return 1f;
        if (a < 0f) return -1f;
        return 0f;
    }
    
    public static bool IsEqualSigns(float a, float b)
    {
        return (int) Normalize(a) == (int) Normalize(b);
    }

    public static float MoveTowardsDelta(float current, float target, float maxDelta)
    {
        return Mathf.MoveTowards(current, target, maxDelta) - current;
    }
    // Physics //
}
