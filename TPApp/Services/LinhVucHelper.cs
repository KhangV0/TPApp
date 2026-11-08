namespace TPApp.Services
{
    public static class LinhVucHelper
    {
        /// <summary>
        /// Chuyển chuỗi ID lĩnh vực (vd "3;7;12") thành danh sách tên, phân cách "; ".
        /// ID không tìm thấy trong danh mục sẽ bị bỏ qua.
        /// </summary>
        public static string? ToNames(string? ids, IReadOnlyDictionary<int, string> lookup)
        {
            if (string.IsNullOrWhiteSpace(ids)) return null;

            var names = ids.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var id) && lookup.TryGetValue(id, out var name) ? name : null)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct()
                .ToList();

            return names.Count > 0 ? string.Join("; ", names) : null;
        }
    }
}
