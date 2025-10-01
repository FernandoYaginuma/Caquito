using UnityEngine;
using UnityEngine.SceneManagement;

public class UnlockCursor : MonoBehaviour
{
    void Start()
    {
        // Torna o cursor do mouse visível
        Cursor.visible = true;

        // Desbloqueia o cursor, permitindo que ele se mova livremente pela tela.
        Cursor.lockState = CursorLockMode.None;
    }
}