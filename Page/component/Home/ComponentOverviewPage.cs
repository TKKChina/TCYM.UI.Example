using TCYM.UI.Binding;
using TCYM.UI.Core;
using TCYM.UI.Core.Routing;
using TCYM.UI.Elements;
using TCYM.UI.Elements.Input;
using TCYM.UI.Helpers;

namespace TCYM.UI.Example.Page.component.Home
{
    internal sealed class ComponentOverviewPage : UIScrollView
    {
        private const string HiddenClass = "overview-hidden";
        private const string ActiveClass = "overview-filter-active";

        private readonly List<Section> _sections = [];
        private readonly List<UIButton> _filters = [];
        private readonly UIView _emptyState;
        private int _selectedGroup = -1;
        private string _searchQuery = string.Empty;

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                if (_searchQuery == value)
                    return;

                _searchQuery = value;
                ApplyFilters();
            }
        }

        internal ComponentOverviewPage()
        {
            UISystem.LoadStyleFile("res://TCYM.UI.Example/Page.component.Home.style.css");
            Id = "component-overview";
            ClassName = "overview-page";

            var groups = ComponentOverviewCatalog.Groups;
            int total = groups.Sum(group => group.Entries.Count);
            var search = new UIInput
            {
                Id = "component-overview-search",
                ClassName = "overview-search",
                Placeholder = "搜索组件名称，如 按钮 或 Button",
                PlaceholderColor = ColorHelper.ParseColor("#66758c"),
                AllowClear = true,
                Prefix = OverviewArtwork.Search(),
                Binding =
                [
                    new BindingSpec
                    {
                        TargetProperty = UIInput.ValueProperty,
                        Source = this,
                        SourceProperty = (ComponentOverviewPage page) => page.SearchQuery,
                        Mode = BindingMode.TwoWay,
                        UpdateSourceTrigger = BindingUpdateSourceTrigger.Changed
                    }
                ]
            };

            var filterRow = new UIView { ClassName = "overview-filter-row" };
            AddFilter(filterRow, "全部", -1);
            for (int index = 0; index < groups.Count; index++)
            {
                var group = groups[index];
                AddFilter(filterRow, group.Name, index);
                _sections.Add(CreateSection(group));
            }

            _emptyState = new UIView
            {
                ClassName = ["overview-empty", HiddenClass],
                Children =
                [
                    Label("没有匹配的组件", "overview-empty-title"),
                    Label("换个关键词，或切换到全部分类。", "overview-description")
                ]
            };

            var body = new UIView
            {
                ClassName = "overview-body",
                Children =
                [
                    CreateHero(total, groups.Count),
                    new UIView
                    {
                        ClassName = "overview-toolbar",
                        Children = [search, filterRow]
                    },
                    _emptyState
                ]
            };
            foreach (var section in _sections)
                body.Children.Add(section.View);

            Children = [body];
        }

        private static UIView CreateHero(int total, int groupCount) => new()
        {
            ClassName = "overview-hero",
            Children =
            [
                new UIView
                {
                    ClassName = "overview-hero-copy",
                    Children =
                    [
                        Label("TCYM.UI 示例库", "overview-brand"),
                        Label("组件总览", "overview-title"),
                        Label("浏览桌面 UI 组件，点击卡片打开交互示例。", "overview-description"),
                        Label($"{total} 个示例  ·  {groupCount} 个分类", "overview-summary")
                    ]
                },
                OverviewArtwork.Hero()
            ]
        };

        private void AddFilter(UIView row, string name, int groupIndex)
        {
            var button = new UIButton
            {
                Id = groupIndex < 0 ? "component-overview-all" : $"component-overview-group-{groupIndex}",
                ClassName = "overview-filter",
                Text = name,
                Events = new UIEventBindings { Click = _ => SelectGroup(groupIndex) }
            };
            if (groupIndex == _selectedGroup)
                button.AddClass(ActiveClass);

            _filters.Add(button);
            row.Children.Add(button);
        }

        private static Section CreateSection(ComponentOverviewGroup group)
        {
            var count = Label($"{group.Entries.Count} 项", "overview-section-count");
            var grid = new UIView { ClassName = "overview-grid" };
            Card[] cards = new Card[group.Entries.Count];
            for (int index = 0; index < group.Entries.Count; index++)
            {
                var entry = group.Entries[index];
                var card = CreateCard(entry);
                cards[index] = new Card(card, $"{entry.Name} {entry.Title} {entry.Key}");
                grid.Children.Add(card);
            }

            var section = new UIView
            {
                ClassName = "overview-section",
                Children =
                [
                    new UIView
                    {
                        ClassName = "overview-section-heading",
                        Children = [Label(group.Name, "overview-section-title"), count]
                    },
                    grid
                ]
            };
            return new Section(section, count, cards);
        }

        private static UIView CreateCard(ComponentOverviewEntry entry) => new()
        {
            Id = $"component-overview-card-{entry.Key}",
            ClassName = "overview-card",
            Events = new UIEventBindings { Click = _ => UIRouterNavigator.Navigate(entry.Path) },
            Children =
            [
                new UIView
                {
                    ClassName = "overview-stage",
                    Children = [OverviewArtwork.Preview(entry.Key)]
                },
                new UIView
                {
                    ClassName = "overview-card-caption",
                    Children =
                    [
                        new UIView
                        {
                            ClassName = "overview-card-names",
                            Children =
                            [
                                Label(entry.Name, "overview-card-name"),
                                Label(entry.Title, "overview-card-title")
                            ]
                        },
                        OverviewArtwork.Arrow()
                    ]
                }
            ]
        };

        private void SelectGroup(int index)
        {
            if (_selectedGroup == index)
                return;

            _filters[_selectedGroup + 1].RemoveClass(ActiveClass);
            _selectedGroup = index;
            _filters[_selectedGroup + 1].AddClass(ActiveClass);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string query = _searchQuery.Trim();
            int total = 0;
            for (int index = 0; index < _sections.Count; index++)
            {
                var section = _sections[index];
                bool groupMatches = _selectedGroup < 0 || _selectedGroup == index;
                int matches = 0;
                foreach (var card in section.Cards)
                {
                    bool visible = groupMatches && card.SearchText.Contains(query, StringComparison.OrdinalIgnoreCase);
                    SetVisible(card.View, visible);
                    if (visible)
                        matches++;
                }

                SetVisible(section.View, matches > 0);
                if (matches > 0)
                    section.Count.Text = $"{matches} 项";
                total += matches;
            }

            SetVisible(_emptyState, total == 0);
        }

        private static void SetVisible(UIView view, bool visible)
        {
            if (visible)
                view.RemoveClass(HiddenClass);
            else
                view.AddClass(HiddenClass);
        }

        private static UILabel Label(string text, string className) => new() { Text = text, ClassName = className };

        private sealed record Section(UIView View, UILabel Count, Card[] Cards);

        private sealed record Card(UIView View, string SearchText);
    }
}
