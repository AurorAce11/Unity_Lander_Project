using UnityEngine;

public class LandingPad : MonoBehaviour
{
    // ÃÖİäÇ = 1 áÖãÇä ÚÏã ÖÑÈ ÇáäÊíÌÉ İí ÕİÑ ÈÇáÎØÃ
    [SerializeField] private int scorMultiplier = 1;

    public int GetScoreMultiplier()
    {
        return scorMultiplier;
    }
}