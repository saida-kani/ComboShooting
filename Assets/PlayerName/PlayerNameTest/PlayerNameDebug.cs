using UnityEngine;

public class PlayerNameDebug : MonoBehaviour
{
    private void Start()
    {
        PlayerNameManager.DebugPrintRegisteredNames();
    }
}