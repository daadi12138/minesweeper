using fsm;
using Manager;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

public class DoneEvents : MonoBehaviour
{
    [FormerlySerializedAs("_gridManager")] public GridManager gridManager;
    private UIDocument _document;

    private Button _restart;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();

        _restart = _document.rootVisualElement.Q("Restart") as Button;
        _restart.RegisterCallback<ClickEvent>(OnStartButtonClicked);
    }

    private void OnStartButtonClicked(ClickEvent evt)
    {
        gridManager.GenerateRestartGrid();
        GameStateManager.Instance.StartGame();
    }

    private void OnDestroy()
    {
        _restart.UnregisterCallback<ClickEvent>(OnStartButtonClicked);
    }
}