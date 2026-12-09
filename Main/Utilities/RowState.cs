using Mapster;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Main.Utilities
{
    public enum RowState { Unchanged, Added, Modified, Deleted }
    public sealed record CompositeKey(object?[] Values)
    {
        public bool Equals(CompositeKey? other)
        {
            if (other is null || Values.Length != other.Values.Length)
                return false;

            for (int i = 0; i < Values.Length; i++)
            {
                if (!Equals(Values[i], other.Values[i]))
                    return false;
            }
            return true;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            for (int i = 0; i < Values.Length; i++)
            {
                hash.Add(Values[i]);
            }
            return hash.ToHashCode();
        }
    }

    public sealed class RowEntry<T> where T : class
    {
        private readonly RowModel<T> _owner;

        internal RowEntry(RowModel<T> owner, T item, RowState state, CompositeKey? currentKey)
        {
            _owner = owner;
            Item = item;
            State = state;
            CurrentKey = currentKey;
        }

        public T Item { get; internal set; }
        public RowState State { get; internal set; }
        public CompositeKey? CurrentKey { get; internal set; }

        public void SetAdded() => _owner.SyncEntry(this, RowState.Added);
        public void SetModified() => _owner.SyncEntry(this, RowState.Modified);
        public void SetUnchanged() => _owner.SyncEntry(this, RowState.Unchanged);
        public void SetDeleted() => _owner.RemoveEntry(this);
        public void Deleted() => _owner.RemoveEntry(this);
        public RowEntry<T> Set(string fieldName, object? value)
        {
            _owner.SetField(this, fieldName, value);
            return this;
        }
    }
    public sealed class RowModel<T> where T : class
    {
        private readonly ConcurrentDictionary<CompositeKey, RowEntry<T>> _map = new();
        private readonly List<RowEntry<T>> _unkeyedEntries = [];
        private readonly ConcurrentBag<RowEntry<T>> _deleted = [];
        private readonly Func<T, CompositeKey>? _keySelector;
        private readonly Lock _syncLock = new();
        /// <summary>
        /// Tên index được tạo ra tự động cuối cùng
        /// </summary>
        private string? _lastAutoIndexName;
        /// <summary>
        /// Đánh Index hỗ trợ tìm kiếm nhanh
        /// </summary>
        private readonly Dictionary<string, (Func<T, CompositeKey> Selector, Dictionary<CompositeKey, List<RowEntry<T>>> Map)> _indexes = [];

        public bool HasPrimaryKey => _keySelector is not null;

        public RowModel(string[]? primaryKey = null, IEnumerable<T>? source = null, RowState initialState = RowState.Unchanged)
        {
            if (primaryKey is { Length: > 0 })
            {
                var getters = primaryKey.Select(AccessorCache.GetGetter<T>).ToArray();
                _keySelector = BuildKeySelectorFromGetters(getters);
            }
            else
            {
                TryBuildKeySelectorFromAttributes(out _keySelector);
            }

            if (source is null) return;

            foreach (var item in source)
            {
                RegisterItem(item, initialState);
            }
        }

        private static bool TryBuildKeySelectorFromAttributes(out Func<T, CompositeKey>? selector)
        {
            try
            {
                var fields = AccessorCache.CreatePrimaryKeys<T>();
                if (fields.Count > 0)
                {
                    var getters = fields.Select(f => f.Get).ToArray();
                    selector = BuildKeySelectorFromGetters(getters);
                    return true;
                }
            }
            catch (InvalidOperationException)
            {
                // Model không khai báo [Key] -> chạy chế độ không khóa chính
            }

            selector = null;
            return false;
        }

        private static Func<T, CompositeKey> BuildKeySelectorFromGetters(Func<T, object>[] getters) =>
            item =>
            {
                var vals = new object?[getters.Length];
                for (int i = 0; i < getters.Length; i++)
                    vals[i] = NormalizeKeyValue(getters[i](item));
                return new CompositeKey(vals);
            };

        public int Count
        {
            get
            {
                if (HasPrimaryKey) return _map.Count;
                lock (_syncLock) return _unkeyedEntries.Count;
            }
        }

        public int DeletedCount => _deleted.Count;

        #region Hàm làm việc với index tìm kiếm
        public string AddIndex(params string[] fields)
        {
            if (fields is not { Length: > 0 })
                throw new ArgumentException("Index phải có ít nhất 1 cột.", nameof(fields));

            var baseName = string.Join("_", fields);
            lock (_syncLock)
            {
                var indexName = baseName;
                int suffix = 2;
                while (_indexes.ContainsKey(indexName))
                {
                    indexName = $"{baseName}_{suffix++}";
                }

                AddIndex(indexName, fields);
                _lastAutoIndexName = indexName;
                return indexName;
            }
        }
        public void AddIndex(string indexName, params string[] fields)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(indexName);
            if (fields is not { Length: > 0 })
                throw new ArgumentException("Index phải có ít nhất 1 cột.", nameof(fields));

            var getters = fields.Select(AccessorCache.GetGetter<T>).ToArray();
            var selector = BuildKeySelectorFromGetters(getters);

            lock (_syncLock)
            {
                Dictionary<CompositeKey, List<RowEntry<T>>> map = [];
                foreach (var entry in AllEntries())
                {
                    AddEntryToIndexMap(map, selector(entry.Item), entry);
                }
                _indexes[indexName] = (selector, map);
            }
        }
        private Dictionary<CompositeKey, List<RowEntry<T>>> GetSingleIndexMap()
        {
            lock (_syncLock)
            {
                if (_lastAutoIndexName is not null && _indexes.TryGetValue(_lastAutoIndexName, out var autoIdx))
                    return autoIdx.Map;

                return _indexes.Count switch
                {
                    1 => _indexes.Values.First().Map,
                    0 => throw new InvalidOperationException($"RowModel<{typeof(T).Name}> chưa có index nào."),
                    _ => throw new InvalidOperationException(
                        $"RowModel<{typeof(T).Name}> có nhiều index [{string.Join(", ", _indexes.Keys)}], vui lòng truyền indexName.")
                };
            }
        }
        public List<RowEntry<T>> FindEntriesByIndex(params object?[] keyValues)
        {
            var map = GetSingleIndexMap();
            lock (_syncLock)
            {
                return map.TryGetValue(BuildKeyFromValues(keyValues), out var list)
                    ? [.. list]
                    : [];
            }
        }

        public List<RowEntry<T>> FindEntriesByIndex(string indexName, params object?[] keyValues)
        {
            var map = RequireIndexMap(indexName);
            lock (_syncLock)
            {
                return map.TryGetValue(BuildKeyFromValues(keyValues), out var list)
                    ? [.. list]
                    : [];
            }
        }
        public List<T> FindByIndex(params object?[] keyValues)
        {
            var map = GetSingleIndexMap();
            lock (_syncLock)
            {
                return map.TryGetValue(BuildKeyFromValues(keyValues), out var list)
                    ? [.. list.Select(e => e.Item)]
                    : [];
            }
        }

        public List<T> FindByIndex(string indexName, params object?[] keyValues)
        {
            var map = RequireIndexMap(indexName);
            lock (_syncLock)
            {
                return map.TryGetValue(BuildKeyFromValues(keyValues), out var list)
                    ? [.. list.Select(e => e.Item)]
                    : [];
            }
        }

        private Dictionary<CompositeKey, List<RowEntry<T>>> RequireIndexMap(string indexName) =>
            _indexes.TryGetValue(indexName, out var idx)
                ? idx.Map
                : throw new KeyNotFoundException($"Index '{indexName}' chưa tồn tại trên RowModel<{typeof(T).Name}>.");

        private static void AddEntryToIndexMap(Dictionary<CompositeKey, List<RowEntry<T>>> map, CompositeKey key, RowEntry<T> entry)
        {
            if (!map.TryGetValue(key, out var list))
            {
                list = [];
                map[key] = list;
            }
            if (!list.Contains(entry))
                list.Add(entry);
        }

        private static void RemoveEntryFromIndexMap(Dictionary<CompositeKey, List<RowEntry<T>>> map, CompositeKey key, RowEntry<T> entry)
        {
            if (!map.TryGetValue(key, out var list)) return;
            list.Remove(entry);
            if (list.Count == 0)
                map.Remove(key);
        }

        private void AddToIndexes(RowEntry<T> entry)
        {
            foreach (var (selector, map) in _indexes.Values)
                AddEntryToIndexMap(map, selector(entry.Item), entry);
        }

        private void RemoveFromIndexes(RowEntry<T> entry)
        {
            foreach (var (selector, map) in _indexes.Values)
                RemoveEntryFromIndexMap(map, selector(entry.Item), entry);
        }

        private void SyncIndexes(RowEntry<T> entry)
        {
            foreach (var (selector, map) in _indexes.Values)
            {
                var newKey = selector(entry.Item);

                // Gỡ entry khỏi bucket cũ nếu cột index của dòng này đã bị đổi giá trị
                foreach (var pair in map.ToArray())
                {
                    if (!pair.Key.Equals(newKey) && pair.Value.Remove(entry) && pair.Value.Count == 0)
                    {
                        map.Remove(pair.Key);
                    }
                }

                AddEntryToIndexMap(map, newKey, entry);
            }
        }
        #endregion

        private RowEntry<T> RegisterItem(T item, RowState state)
        {
            var key = _keySelector?.Invoke(item);
            var entry = new RowEntry<T>(this, item, state, key);
            if (key is not null)
                _map[key] = entry;
            else
                _unkeyedEntries.Add(entry);

            AddToIndexes(entry);
            return entry;
        }

        private Func<T, CompositeKey> RequireKeySelector() =>
            _keySelector ?? throw new InvalidOperationException(
                $"RowModel<{typeof(T).Name}> chưa khai báo primaryKey.");

        public CompositeKey GetKey(T item) => RequireKeySelector()(item);

        private static CompositeKey BuildKeyFromValues(params object?[] values)
        {
            var normalized = new object?[values.Length];
            for (int i = 0; i < values.Length; i++)
                normalized[i] = NormalizeKeyValue(values[i]);
            return new CompositeKey(normalized);
        }

        private static object? NormalizeKeyValue(object? val) => val switch
        {
            null => null,
            string s => s.Trim(),
            DateTime dt => dt.Date,
            DateTimeOffset dto => dto.Date,
            _ => val
        };
        internal void SyncEntry(RowEntry<T> entry, RowState targetState)
        {
            lock (_syncLock)
            {
                var nextState = targetState == RowState.Modified && entry.State is RowState.Added or RowState.Deleted
                    ? entry.State
                    : targetState;

                if (_keySelector is not null)
                {
                    var newKey = _keySelector(entry.Item);
                    if (entry.CurrentKey is not null && !entry.CurrentKey.Equals(newKey))
                    {
                        _map.TryRemove(entry.CurrentKey, out _);
                    }

                    entry.CurrentKey = newKey;
                    entry.State = nextState;
                    _map[newKey] = entry;
                    SyncIndexes(entry);
                    return;
                }

                entry.State = nextState;
                SyncIndexes(entry);
            }
        }
        internal void SetField(RowEntry<T> entry, string fieldName, object? value)
        {
            var setter = AccessorCache.GetSetter<T>(fieldName);
            lock (_syncLock)
            {
                setter(entry.Item, value!);
                SyncEntry(entry, RowState.Modified);
            }
        }
        internal void RemoveEntry(RowEntry<T> entry)
        {
            lock (_syncLock)
            {
                if (_keySelector is not null)
                {
                    var keyToRemove = entry.CurrentKey ?? _keySelector(entry.Item);
                    if (_map.TryGetValue(keyToRemove, out var current) && ReferenceEquals(current, entry))
                    {
                        _map.TryRemove(keyToRemove, out _);
                    }
                }
                else
                {
                    _unkeyedEntries.Remove(entry);
                }
                
                RemoveFromIndexes(entry);

                if (entry.State == RowState.Added)
                    return;

                entry.State = RowState.Deleted;
                _deleted.Add(entry);
            }
        }

        // --- Tra cứu O(1) ---
        public bool TryGetEntry(out RowEntry<T>? entry, params object?[] keyValues)
        {
            RequireKeySelector();
            return _map.TryGetValue(BuildKeyFromValues(keyValues), out entry);
        }

        public RowEntry<T>? FindEntry(params object?[] keyValues)
        {
            RequireKeySelector();
            return _map.TryGetValue(BuildKeyFromValues(keyValues), out var entry) ? entry : null;
        }

        public bool TryGet(out T? item, params object?[] keyValues)
        {
            RequireKeySelector();
            if (_map.TryGetValue(BuildKeyFromValues(keyValues), out var entry))
            {
                item = entry.Item;
                return true;
            }
            item = default;
            return false;
        }

        public T? Find(params object?[] keyValues)
        {
            RequireKeySelector();
            return _map.TryGetValue(BuildKeyFromValues(keyValues), out var entry) ? entry.Item : default;
        }

        public RowState? GetState(params object?[] keyValues)
        {
            RequireKeySelector();
            return _map.TryGetValue(BuildKeyFromValues(keyValues), out var entry) ? entry.State : null;
        }

        public bool ContainsKey(params object?[] keyValues)
        {
            RequireKeySelector();
            return _map.ContainsKey(BuildKeyFromValues(keyValues));
        }

        // --- Thêm mới ---
        public RowEntry<T> Add(T item)
        {
            lock (_syncLock)
            {
                return RegisterItem(item, RowState.Added);
            }
        }

        public void AddRange(IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);
            lock (_syncLock)
            {
                foreach (var item in items)
                    RegisterItem(item, RowState.Added);
            }
        }

        // --- Thêm hoặc Sửa theo khóa ---
        public RowEntry<T> Upsert(T item)
        {
            var selector = RequireKeySelector();
            var newKey = selector(item);

            lock (_syncLock)
            {
                if (_map.TryGetValue(newKey, out var existing))
                {
                    existing.Item = item;
                    SyncEntry(existing, RowState.Modified);
                    return existing;
                }

                var created = new RowEntry<T>(this, item, RowState.Added, newKey);
                _map[newKey] = created;
                AddToIndexes(created);
                return created;
            }
        }

        public void UpsertRange(IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);
            RequireKeySelector();

            foreach (var item in items)
                Upsert(item);
        }

        public int UpdateMany(IEnumerable<object?[]> keyValueSets, Action<T> mutator)
        {
            ArgumentNullException.ThrowIfNull(keyValueSets);
            ArgumentNullException.ThrowIfNull(mutator);
            RequireKeySelector();

            int count = 0;
            lock (_syncLock)
            {
                foreach (var keyValues in keyValueSets)
                {
                    if (!_map.TryGetValue(BuildKeyFromValues(keyValues), out var entry))
                        continue;

                    mutator(entry.Item);
                    SyncEntry(entry, RowState.Modified);
                    count++;
                }
            }
            return count;
        }

        // --- Xóa ---
        public bool Remove(params object?[] keyValues)
        {
            RequireKeySelector();
            var key = BuildKeyFromValues(keyValues);
            lock (_syncLock)
            {
                if (!_map.TryGetValue(key, out var entry))
                    return false;

                RemoveEntry(entry);
                return true;
            }
        }

        public bool Remove(T item)
        {
            if (item is null) return false;
            lock (_syncLock)
            {
                if (_keySelector is not null)
                {
                    var entry = _map.Values.FirstOrDefault(e => ReferenceEquals(e.Item, item))
                        ?? (_map.TryGetValue(_keySelector(item), out var byKey) ? byKey : null);

                    if (entry is null) return false;
                    RemoveEntry(entry);
                    return true;
                }

                int idx = _unkeyedEntries.FindIndex(x => ReferenceEquals(x.Item, item) || Equals(x.Item, item));
                if (idx < 0) return false;

                var removedUnkeyed = _unkeyedEntries[idx];
                RemoveEntry(removedUnkeyed);
                return true;
            }
        }

        // --- Duyệt & truy xuất ---
        private IEnumerable<RowEntry<T>> AllEntries() =>
            HasPrimaryKey ? _map.Values : _unkeyedEntries;

        public List<RowEntry<T>> ToEntries()
        {
            lock (_syncLock)
                return [.. AllEntries()];
        }

        public void ForEach(Action<T> action)
        {
            ArgumentNullException.ThrowIfNull(action);

            T[] snapshot;
            lock (_syncLock)
            {
                snapshot = [.. AllEntries().Select(x => x.Item)];
            }

            foreach (var item in snapshot)
                action(item);
        }

        /// <summary>
        /// Lấy ra 1 List cùng tham chiếu với model và rowEntry
        /// </summary>
        /// <returns></returns>
        public List<T> GetList()
        {
            lock (_syncLock)
                return [..AllEntries().Select(x => x.Item)];
        }
        /// <summary>
        /// Lấy ra 1 bản sao mới khác tham chiếu, chứa tất cả dữ liệu
        /// </summary>
        /// <returns></returns>
        public List<T> ToList()
        {
            lock (_syncLock)
                return AllEntries().Select(x => x.Item).ToList().Adapt<List<T>>();
        }
        /// <summary>
        /// Lấy ra 1 list State cùng tham chiếu với model và rowEntry
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public List<T> GetByState(RowState state)
        {
            lock (_syncLock)
                return [.. AllEntries().Where(x => x.State == state).Select(x => x.Item)];
        }

        /// <summary>
        /// Tạo ra 1 bản sao dựa vào list State khác tham chiếu với model và rowEntry
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public List<T> ToByState(RowState state)
        {
            lock (_syncLock)
                return AllEntries().Where(x => x.State == state).Select(x => x.Item).ToList().Adapt<List<T>>();
        }
        /// <summary>
        /// Lấy ra List: Added + Modified, cùng tham chiếu với model và rowEntry
        /// </summary>
        /// <returns></returns>
        public List<T> GetUpserted()
        {
            lock (_syncLock)
            {
                var result = new List<T>();
                foreach (var entry in AllEntries())
                {
                    if (entry.State is RowState.Added or RowState.Modified)
                    {
                        result.Add(entry.Item);
                    }
                }
                return result;
            }
        }
        /// <summary>
        /// Lấy ra bản sao gồm: Added + Modified, cùng tham chiếu với model và rowEntry
        /// </summary>
        /// <returns></returns>
        public List<T> ToUpserted()
        {
            lock (_syncLock)
            {
                var result = new List<T>();
                foreach (var entry in AllEntries())
                {
                    if (entry.State is RowState.Added or RowState.Modified)
                    {
                        result.Add(entry.Item);
                    }
                }
                return result.Adapt<List<T>>();
            }
        }
        /// <summary>
        /// Lấy ra List: Deleted, cùng tham chiếu với model và rowEntry
        /// </summary>
        /// <returns></returns>
        public List<T> GetDeteted()
        {
            lock (_syncLock)
            {
                var result = new List<T>(_deleted.Count);
                foreach (var entry in _deleted)
                {
                    result.Add(entry.Item);
                }

                return result;
            }
        }
        /// <summary>
        /// Lấy ra bản sao: Deleted, khác tham chiếu với model và rowEntry
        /// </summary>
        /// <returns></returns>
        public List<T> ToDeteted()
        {
            lock (_syncLock)
            {
                var result = new List<T>(_deleted.Count);
                foreach (var entry in _deleted)
                {
                    result.Add(entry.Item);
                }

                return result.Adapt<List<T>>();
            }
        }

        //public T[] GetDeletedSnapshot() => [.. _deleted.Select(x => x.Item)];

        public void ClearDeleted() => _deleted.Clear();

        public void AcceptChanges()
        {
            lock (_syncLock)
            {
                foreach (var entry in AllEntries())
                {
                    entry.State = RowState.Unchanged;
                    if (_keySelector is not null)
                        entry.CurrentKey = _keySelector(entry.Item);
                }
                _deleted.Clear();
            }
        }
    }
}
