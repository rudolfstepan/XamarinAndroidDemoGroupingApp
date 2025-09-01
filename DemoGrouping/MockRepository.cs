using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using DemoGrouping.Models;

namespace DemoGrouping.Data
{
    public enum ChangeKind { Add, Update, Remove }

    public sealed class Change
    {
        public ListEntry Item { get; set; }
        public ChangeKind Kind { get; set; }
    }

    public interface IItemRepository
    {
        Task<IReadOnlyList<ListEntry>> LoadAllAsync();

        // Optional: Event für Live-Änderungen (hier für die Demo nicht zwingend genutzt)
        event EventHandler<Change> Changed;
    }

    public sealed class MockRepository : IItemRepository
    {
        private readonly List<ListEntry> _state = new List<ListEntry>();

        public MockRepository()
        {
            for (int i = 1; i <= 100; i++)
            {
                _state.Add(new LeafItem { Id = "L" + i, Title = "Item " + i });
            }
        }

        public Task<IReadOnlyList<ListEntry>> LoadAllAsync()
        {
            // einfache Kopie zurückgeben
            return Task.FromResult((IReadOnlyList<ListEntry>)_state.AsReadOnly());
        }

        public event EventHandler<Change> Changed;

        // Falls du Live-Events simulieren willst:
        public void Raise(Change c) => Changed?.Invoke(this, c);
    }
}
