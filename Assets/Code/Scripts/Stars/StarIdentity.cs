using UnityEngine;

public class StarIdentity : MonoBehaviour
{
    public string enemyId;

    private void Start()
    {
        StarIntroManager.Notify(enemyId, transform);
    }
}