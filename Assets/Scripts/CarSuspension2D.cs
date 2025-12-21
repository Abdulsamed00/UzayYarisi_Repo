using UnityEngine;

public class CarSuspension2D : MonoBehaviour
{
    public WheelJoint2D[] wheels;

    private float[] baseFrequency;
    private float[] baseDamping;

    void Awake()
    {
        baseFrequency = new float[wheels.Length];
        baseDamping = new float[wheels.Length];

        for (int i = 0; i < wheels.Length; i++)
        {
            baseFrequency[i] = wheels[i].suspension.frequency;
            baseDamping[i] = wheels[i].suspension.dampingRatio;
        }
    }

    public void ApplySuspension(float gravityMultiplier)
    {
        for (int i = 0; i < wheels.Length; i++)
        {
            JointSuspension2D susp = wheels[i].suspension;

            // Frequency gravity ile artabilir
            susp.frequency = baseFrequency[i] * gravityMultiplier;

            // Damping her zaman 0–1 arası olmalı (yoksa lastik çöker)
            susp.dampingRatio = Mathf.Clamp(baseDamping[i] * gravityMultiplier * 0.5f, 0.1f, 1f);

            wheels[i].suspension = susp;
        }
    }
}