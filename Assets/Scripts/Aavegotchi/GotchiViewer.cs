using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GotchiViewer : MonoBehaviour
{
    [SerializeField] private Aavegotchi_Base aavegotchiBase;
    [SerializeField] private GameObject aavegotchiPivot;
    [SerializeField] private UIDocument uiDocument;

    private List<SubgraphGotchi> _gotchis = new();
    private int _selectedIndex = -1;
    private SortMode _sortMode = SortMode.Name;

    // Panels
    private VisualElement _loadingPanel;
    private VisualElement _emptyPanel;
    private VisualElement _viewerPanel;

    // Selected gotchi info
    private Label _selectedName;
    private Label _selectedId;
    private Label _selectedHaunt;
    private Label _traitNrg;
    private Label _traitAgg;
    private Label _traitSpk;
    private Label _traitBrn;
    private Button _playButton;

    // Sort buttons
    private Button _sortNameBtn;
    private Button _sortBrsBtn;

    // Grid
    private ScrollView _gridScroll;

    private void Awake()
    {
        var root = uiDocument.rootVisualElement;

        _loadingPanel  = root.Q("loading-panel");
        _emptyPanel    = root.Q("empty-panel");
        _viewerPanel   = root.Q("viewer-panel");

        _selectedName  = root.Q<Label>("selected-name");
        _selectedId    = root.Q<Label>("selected-id");
        _selectedHaunt = root.Q<Label>("selected-haunt");
        _traitNrg      = root.Q<Label>("trait-nrg");
        _traitAgg      = root.Q<Label>("trait-agg");
        _traitSpk      = root.Q<Label>("trait-spk");
        _traitBrn      = root.Q<Label>("trait-brn");

        _playButton = root.Q<Button>("play-btn");
        if (_playButton != null) _playButton.clicked += OnPlayClicked;

        _sortNameBtn = root.Q<Button>("sort-name-btn");
        _sortBrsBtn  = root.Q<Button>("sort-brs-btn");
        if (_sortNameBtn != null) _sortNameBtn.clicked += () => SetSort(SortMode.Name);
        if (_sortBrsBtn  != null) _sortBrsBtn.clicked  += () => SetSort(SortMode.Brs);

        _gridScroll = root.Q<ScrollView>("gotchi-grid");
        if (_gridScroll != null)
            _gridScroll.mode = ScrollViewMode.Vertical;

        SetState(State.Hidden);
    }

    public void ShowLoading()
    {
        SetState(State.Loading);
        SetGotchiActive(false);
    }

    public void Hide()
    {
        SetState(State.Hidden);
        SetGotchiActive(false);
    }

    public void LoadGotchis(List<SubgraphGotchi> gotchis)
    {
        _gotchis = gotchis ?? new List<SubgraphGotchi>();
        _selectedIndex = -1;

        if (_gotchis.Count == 0)
        {
            SetState(State.Empty);
            SetGotchiActive(false);
            return;
        }

        SetState(State.Viewing);
        SortAndRebuild();
        SelectGotchi(0);
    }

    private void SetSort(SortMode mode)
    {
        if (_gotchis.Count == 0) return;
        _sortMode = mode;

        _sortNameBtn?.RemoveFromClassList("sort-btn-active");
        _sortBrsBtn?.RemoveFromClassList("sort-btn-active");
        if (mode == SortMode.Name) _sortNameBtn?.AddToClassList("sort-btn-active");
        else                        _sortBrsBtn?.AddToClassList("sort-btn-active");

        var currentGotchi = _selectedIndex >= 0 && _selectedIndex < _gotchis.Count
            ? _gotchis[_selectedIndex] : null;

        SortAndRebuild();

        // Reselect the same gotchi after rebuild
        if (currentGotchi != null)
        {
            int newIdx = _gotchis.IndexOf(currentGotchi);
            _selectedIndex = -1;
            SelectGotchi(newIdx >= 0 ? newIdx : 0);
        }
    }

    private void SortAndRebuild()
    {
        if (_sortMode == SortMode.Name)
            _gotchis.Sort((a, b) => string.Compare(
                string.IsNullOrEmpty(a.name) ? $"#{a.id}" : a.name,
                string.IsNullOrEmpty(b.name) ? $"#{b.id}" : b.name,
                System.StringComparison.OrdinalIgnoreCase));
        else
            _gotchis.Sort((a, b) => b.modifiedRarityScore.CompareTo(a.modifiedRarityScore));

        _gridScroll?.Clear();
        BuildGrid();
    }

    private void BuildGrid()
    {
        for (int i = 0; i < _gotchis.Count; i++)
        {
            var gotchi = _gotchis[i];
            int index = i;

            var card = new Button(() => SelectGotchi(index));
            card.name = $"card-{i}";
            card.AddToClassList("gotchi-card");

            var nameLabel = new Label(string.IsNullOrEmpty(gotchi.name) ? $"Gotchi #{gotchi.id}" : gotchi.name);
            nameLabel.AddToClassList("card-name");

            var meta = new Label($"Haunt {gotchi.hauntId}  ·  #{gotchi.id}");
            meta.AddToClassList("card-meta");

            var brsLabel = new Label($"Rarity  {gotchi.modifiedRarityScore}");
            brsLabel.AddToClassList("card-brs");

            card.Add(nameLabel);
            card.Add(meta);
            card.Add(brsLabel);
            _gridScroll?.Add(card);
        }
    }

    private void SelectGotchi(int index)
    {
        if (index < 0 || index >= _gotchis.Count) return;

        if (_selectedIndex >= 0)
            _gridScroll?.Q($"card-{_selectedIndex}")?.RemoveFromClassList("card-selected");

        _selectedIndex = index;
        _gridScroll?.Q($"card-{_selectedIndex}")?.AddToClassList("card-selected");

        var gotchi = _gotchis[index];
        var data = GotchiTraitMapper.Map(gotchi);

        if (_selectedName  != null) _selectedName.text  = string.IsNullOrEmpty(gotchi.name) ? $"Gotchi #{gotchi.id}" : gotchi.name;
        if (_selectedId    != null) _selectedId.text    = $"#{gotchi.id}";
        if (_selectedHaunt != null) _selectedHaunt.text = $"Haunt {gotchi.hauntId}";

        if (gotchi.numericTraits != null && gotchi.numericTraits.Length >= 4)
        {
            if (_traitNrg != null) _traitNrg.text = $"NRG  {gotchi.numericTraits[0]}";
            if (_traitAgg != null) _traitAgg.text = $"AGG  {gotchi.numericTraits[1]}";
            if (_traitSpk != null) _traitSpk.text = $"SPK  {gotchi.numericTraits[2]}";
            if (_traitBrn != null) _traitBrn.text = $"BRN  {gotchi.numericTraits[3]}";
        }

        if (_playButton != null) _playButton.style.display = DisplayStyle.Flex;

        SetGotchiActive(true);
        aavegotchiBase?.UpdateForData(data);
    }

    private void OnPlayClicked()
    {
        if (_selectedIndex < 0 || _selectedIndex >= _gotchis.Count) return;
        GotchiSelection.Selected = _gotchis[_selectedIndex];
        SceneManager.LoadScene("Game");
    }

    private void SetGotchiActive(bool active)
    {
        var target = aavegotchiPivot != null ? aavegotchiPivot : aavegotchiBase?.gameObject;
        target?.SetActive(active);
    }

    private enum State { Hidden, Loading, Viewing, Empty }
    private enum SortMode { Name, Brs }

    private void SetState(State state)
    {
        if (_loadingPanel != null) _loadingPanel.style.display = state == State.Loading  ? DisplayStyle.Flex : DisplayStyle.None;
        if (_emptyPanel   != null) _emptyPanel.style.display   = state == State.Empty    ? DisplayStyle.Flex : DisplayStyle.None;
        if (_viewerPanel  != null) _viewerPanel.style.display  = state == State.Viewing  ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
