using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class NetworkManagerUI : MonoBehaviour
{
    [SerializeField] private Button startHostButton;
    [SerializeField] private Button startClientButton;
    [SerializeField] private TextMeshProUGUI connectionCode;
    [SerializeField] private TMP_InputField codeInputField;
    [SerializeField] private Button connectClientButton;
    [SerializeField] private GameObject backgroundImage;

    private TestRelay testRelay;
    private void Awake()
    {
        connectClientButton.gameObject.SetActive(false);
        connectionCode.gameObject.SetActive(false);
        codeInputField.gameObject.SetActive(false);

        startHostButton.onClick.AddListener(async () =>
        {
            string joinCode = await testRelay.CreateRelay();
            connectionCode.text = joinCode;
            connectionCode.gameObject.SetActive(true);
            startHostButton.gameObject.SetActive(false);
            startClientButton.gameObject.SetActive(false);
            backgroundImage.gameObject.SetActive(false);
        });

        startClientButton.onClick.AddListener(() =>
        {
            connectClientButton.gameObject.SetActive(true);
            codeInputField.gameObject.SetActive(true);
            startClientButton.gameObject.SetActive(false);
        });

        connectClientButton.onClick.AddListener(() =>
        {
            string codeToJoin = codeInputField.text.Trim();
            codeToJoin = codeToJoin.ToUpper();
            Debug.Log($"Trying to join with code: '{codeToJoin}'");
            testRelay.JoinRelay(codeToJoin);
            Debug.Log($"Trying to join with code: '{codeToJoin}'");
            codeInputField.gameObject.SetActive(false);
            Hide();
        });
    }

    private void Start()
    {
        testRelay = FindAnyObjectByType<TestRelay>();
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
