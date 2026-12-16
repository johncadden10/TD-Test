using UnityEngine;

// Path 2-1: beams strike several stars at once
public class MultiBeamModifier : SpiritModifier
{
    [SerializeField] private int beamCount = 5;

    protected override void Apply()
    {
        spirit.MaxBeamTargets = Mathf.Max(spirit.MaxBeamTargets, beamCount);
    }
}