using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSetup : MonoBehaviour
{
    [SerializeField] private Aavegotchi_Base aavegotchiBase;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (GotchiSelection.Selected != null)
            aavegotchiBase.UpdateForData(GotchiTraitMapper.Map(GotchiSelection.Selected));

        // ESC returns to wallet screen
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("WalletConnect");
        }
    }
}
