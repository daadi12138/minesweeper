using fsm;
using Manager;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuEvents : MonoBehaviour
{
    public GridManager _gridManager;
    private UIDocument _document;

    private Button _start;
    private Button _quit;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();

        _start = _document.rootVisualElement.Q("Start") as Button;
        _start.RegisterCallback<ClickEvent>(OnStartButtonClicked);

        _quit = _document.rootVisualElement.Q("Quit") as Button;
        _quit.RegisterCallback<ClickEvent>(OnQuitButtonClicked);
    }

    private void OnStartButtonClicked(ClickEvent evt)
    {
        Debug.Log("Start button clicked");
        _gridManager.GenerateNewGrid(4, 1, 4);
        GameStateManager.Instance.StartGame();
    }

    private void OnQuitButtonClicked(ClickEvent evt)
    {
        Debug.Log("Quit button clicked");
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        _start.UnregisterCallback<ClickEvent>(OnStartButtonClicked);
        _quit.UnregisterCallback<ClickEvent>(OnQuitButtonClicked);
    }
}