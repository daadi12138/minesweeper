using UnityEngine;
using UnityEngine.UIElements;

public class PageSwitcher : MonoBehaviour
{
    [SerializeField] private VisualTreeAsset mianPage;
    [SerializeField] private VisualTreeAsset gamepage;
    private VisualElement root;
    private VisualElement currentPage;

    void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        currentPage = mianPage.CloneTree();
        root.Add(currentPage);
    }

    public void SwitchToPage2()
    {
        root.Remove(currentPage);

        currentPage = mianPage.CloneTree();
        root.Add(currentPage);
    }
}