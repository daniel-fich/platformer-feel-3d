using System;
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

    // If a will increment in value, i.e. a < b then tPositive will be used. Otherwise, tNegative.
    public static float Lerp(float a, float b, float tNegative, float tPositive)
    {
        return a < b ? Mathf.Lerp(a, b, tPositive) : Mathf.Lerp(a, b, tNegative);
    }
    
    // Vector 3 //
    public static Vector3 ClampMagnitude(Vector3 value, float min, float max)
    {
        if (max * max < value.sqrMagnitude)
        {
            return value.normalized * max;
        }
        if (value.sqrMagnitude < min * min)
        {
            return value.normalized * min;
        }
        return value;
    }
    
    // Physics //
    public static float MoveVelocityTowards(float currentVelocity, float targetVelocity, float acceleration,
        float passiveDeceleration, float activeDeceleration)
    {
        bool isActiveDeceleration = false;
        if (currentVelocity != 0 && targetVelocity != 0 && !IsEqualSigns(currentVelocity, targetVelocity))
        {
            targetVelocity = 0;
            isActiveDeceleration = true;
        }

        if (Mathf.Abs(targetVelocity) < Mathf.Abs(currentVelocity))
        {
            acceleration = passiveDeceleration;
            if (isActiveDeceleration) acceleration = activeDeceleration;
        }
        
        return Mathf.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
    }

    public static Vector3 MoveHorizontalVelocityTowards(Vector3 currentVelocity, Vector3 targetVelocity,
        float acceleration, float passiveDeceleration, float activeDeceleration)
    {
        return new Vector3(
            MoveVelocityTowards(currentVelocity.x, targetVelocity.x, acceleration, passiveDeceleration, activeDeceleration),
            currentVelocity.y,
            MoveVelocityTowards(currentVelocity.z, targetVelocity.z, acceleration, passiveDeceleration, activeDeceleration)
            );
    }
}
