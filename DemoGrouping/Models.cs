using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DemoGrouping.Models
{
    public interface IHasKey { string Id { get; } }

    public abstract class ListEntry : IHasKey
    {
        public string Id { get; set; }
    }

    public sealed class LeafItem : ListEntry, INotifyPropertyChanged
    {
        private string _title;
        private bool _isSelected;

        public string Title
        {
            get => _title;
            set { if (_title != value) { _title = value; OnPropertyChanged(); } }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set { if (_isSelected != value) { _isSelected = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public sealed class GroupItem : ListEntry, INotifyPropertyChanged
    {
        public string Title { get; set; }
        public ObservableCollection<LeafItem> Children { get; } = new ObservableCollection<LeafItem>();

        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set { if (_isExpanded != value) { _isExpanded = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
