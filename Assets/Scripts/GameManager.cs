using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool IsModifyMode { get; private set; }

    public void SetModifyMode(bool modifyMode)
    {
        IsModifyMode = modifyMode;
    }
}
