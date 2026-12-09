using Main.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Interfaces
{
    public interface IRuleContext
    {
        RowState State { get; set; }
    }
    public class RuleContext<TModel, TEntity> : IRuleContext
    where TModel : class
    where TEntity : class
    {
        private List<TEntity> _entities = new();
        public List<TEntity> Entities
        {
            get => _entities;
            set
            {
                _entities = value ?? new();
                EntityToDictionary();
            }
        }
        public List<TModel> Request { get; set; } = new();
        public RowState State { get; set; }
        public Dictionary<string, TEntity> EntityDict { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// EntityDict và Entities cùng trỏ cùng trỏ về một vùng nhớ. lên khi sửa EntityDict => Entities cũng thay đổi.
        /// Cái này bắt buộc để cập nhật Update
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        private void EntityToDictionary()
        {
            if (_entities.Count == 0) return;

            var prKeyAccessor = AccessorCache.CreatePrimaryKey<TEntity>();
            if (prKeyAccessor == null)
                throw new InvalidOperationException($"Entity '{typeof(TEntity).Name}' chưa được cấu hình: [Key]. Vui lòng mapping khóa chính!"); 

            EntityDict = _entities
            .Where(e => e != null && prKeyAccessor.Get(e) != null)
            .GroupBy(e => prKeyAccessor.Get(e)!.ToString()!) // Ép thẳng toàn bộ sang string
            .ToDictionary(g => g.Key, g => g.First());
        }
    }
}
