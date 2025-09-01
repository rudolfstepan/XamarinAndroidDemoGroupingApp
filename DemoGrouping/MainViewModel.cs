using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

using DemoGrouping.Data;
using DemoGrouping.Models;

using Xamarin.Forms;

namespace DemoGrouping.ViewModels
{
    public class MainViewModel : BindableObject, IDisposable
    {
        // Logische Liste (Quelle der Wahrheit)
        public ObservableCollection<ListEntry> LogicalList { get; } = new ObservableCollection<ListEntry>();

        // Flache Sicht fürs UI (Gruppe + ggf. sichtbare Kinder)
        public ObservableCollection<ListEntry> FlatView { get; } = new ObservableCollection<ListEntry>();

        private readonly IItemRepository _repo;

        public ICommand GroupSelectedCommand { get; }
        public ICommand ToggleExpandCommand { get; }
        public ICommand DissolveGroupCommand { get; }

        public MainViewModel(IItemRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));

            GroupSelectedCommand = new Command(GroupSelected);
            ToggleExpandCommand = new Command<string>(ToggleExpand);
            DissolveGroupCommand = new Command<string>(DissolveGroup);

            _ = LoadAsync();

            // Optional: Repo-Events – hier nur verkabelt, aber in der Demo nicht gebraucht
            _repo.Changed += OnRepoChanged;
        }

        private async Task LoadAsync()
        {
            var snap = await _repo.LoadAllAsync().ConfigureAwait(false);
            Device.BeginInvokeOnMainThread(() =>
            {
                LogicalList.Clear();
                foreach (var e in snap) LogicalList.Add(e);
                RebuildFlat();
            });
        }

        // --- Commands ---

        // markierte LeafItems zu einer Gruppe zusammenfassen
        private void GroupSelected()
        {
            var selected = LogicalList.OfType<LeafItem>().Where(x => x.IsSelected).ToList();
            if (selected.Count == 0) return;

            var group = new GroupItem
            {
                Id = "G" + Guid.NewGuid().ToString("N"),
                Title = "Gruppe (" + selected.Count + ")",
                IsExpanded = true
            };

            int firstPos = LogicalList.IndexOf(selected.First());

            foreach (var s in selected)
            {
                s.IsSelected = false;
                LogicalList.Remove(s);
                group.Children.Add(s);
            }

            if (firstPos < 0 || firstPos > LogicalList.Count) firstPos = LogicalList.Count;
            LogicalList.Insert(firstPos, group);
            RebuildFlat();
        }

        private void ToggleExpand(string groupId)
        {
            var g = LogicalList.OfType<GroupItem>().FirstOrDefault(x => x.Id == groupId);
            if (g == null) return;
            g.IsExpanded = !g.IsExpanded;
            RebuildFlat();
        }

        // Gruppe auflösen → Header weg, Kinder an dessen Stelle in die Hauptliste
        private void DissolveGroup(string groupId)
        {
            var g = LogicalList.OfType<GroupItem>().FirstOrDefault(x => x.Id == groupId);
            if (g == null) return;

            int at = LogicalList.IndexOf(g);
            LogicalList.RemoveAt(at);

            for (int i = 0; i < g.Children.Count; i++)
                LogicalList.Insert(at + i, g.Children[i]);

            RebuildFlat();
        }

        // --- Projection (einfach & ausreichend für Demo) ---
        private void RebuildFlat()
        {
            FlatView.Clear();
            foreach (var e in LogicalList)
            {
                FlatView.Add(e);
                var g = e as GroupItem;
                if (g != null && g.IsExpanded)
                {
                    foreach (var c in g.Children)
                        FlatView.Add(c);
                }
            }
        }

        // --- Optional: Repo-Änderungen verarbeiten ---
        private void OnRepoChanged(object sender, Change e)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                switch (e.Kind)
                {
                    case ChangeKind.Add:
                        LogicalList.Add(e.Item);
                        break;
                    case ChangeKind.Update:
                        {
                            var idx = IndexOfById(e.Item.Id);
                            if (idx >= 0) LogicalList[idx] = e.Item;
                        }
                        break;
                    case ChangeKind.Remove:
                        {
                            var idx = IndexOfById(e.Item.Id);
                            if (idx >= 0) LogicalList.RemoveAt(idx);
                        }
                        break;
                }
                RebuildFlat();
            });
        }

        private int IndexOfById(string id)
        {
            for (int i = 0; i < LogicalList.Count; i++)
                if (LogicalList[i].Id == id) return i;
            return -1;
        }

        public void Dispose()
        {
            _repo.Changed -= OnRepoChanged;
        }
    }
}
