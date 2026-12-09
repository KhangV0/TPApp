/*
 * Cấu hình dùng chung cho mọi CKEditor 5 trên site.
 * Nạp NGAY SAU script CKEditor (bản UMD 43.x hoặc super-build 41.x).
 *
 * Bọc ClassicEditor.create() để bổ sung những gì cần khi dán từ Word/Excel/web:
 * giữ khung viền, màu nền, độ rộng cột, canh lề, cỡ chữ, gạch chân, hình ảnh...
 * CKEditor xoá mọi định dạng không có plugin tương ứng, nên thiếu plugin là chỉ còn chữ.
 */
(function () {
    'use strict';
    var CK = window.CKEDITOR;
    if (!CK || !CK.ClassicEditor || CK.ClassicEditor.__richEditor) return;

    var ClassicEditor = CK.ClassicEditor;
    var originalCreate = ClassicEditor.create;
    ClassicEditor.__richEditor = true;

    // Chỉ dùng cho bản UMD; super-build đã có sẵn các plugin này.
    var EXTRA_PLUGINS = [
        'PasteFromOffice', 'GeneralHtmlSupport',
        'Table', 'TableToolbar', 'TableProperties', 'TableCellProperties', 'TableColumnResize',
        'Underline', 'Strikethrough', 'Subscript', 'Superscript',
        'Image', 'ImageToolbar', 'ImageStyle', 'ImageResize', 'ImageUpload', 'SimpleUploadAdapter',
        'ListProperties', 'Indent', 'IndentBlock', 'HorizontalLine', 'Font', 'Alignment'
    ];

    // Không mở rộng thành "cho phép tất cả": nội dung được hiển thị bằng Html.Raw.
    var HTML_ALLOW = [
        { name: 'tr', styles: { height: true, 'background-color': true } },
        { name: /^(p|h[1-6]|li)$/, styles: { 'line-height': true, 'text-indent': true } },
        // Class cỡ chữ của bài viết cũ (fontSize trước đây dùng preset có tên)
        { name: 'span', classes: ['text-tiny', 'text-small', 'text-big', 'text-huge'] }
    ];

    var TABLE_TOOLBAR = ['tableColumn', 'tableRow', 'mergeTableCells', 'tableProperties', 'tableCellProperties'];

    function withDefaults(config) {
        var cfg = Object.assign({}, config);

        if (cfg.plugins) {
            var plugins = cfg.plugins.slice();
            EXTRA_PLUGINS.forEach(function (name) {
                var plugin = CK[name];
                if (plugin && plugins.indexOf(plugin) === -1) plugins.push(plugin);
            });
            cfg.plugins = plugins;
        }

        cfg.table = Object.assign({}, cfg.table, { contentToolbar: TABLE_TOOLBAR });
        cfg.fontSize = Object.assign({
            options: [10, 12, 14, 'default', 18, 20, 24, 28],
            supportAllValues: true
        }, cfg.fontSize);
        cfg.htmlSupport = cfg.htmlSupport || { allow: HTML_ALLOW };
        cfg.simpleUpload = cfg.simpleUpload || { uploadUrl: '/cms/Upload/Upload', withCredentials: true };
        cfg.image = Object.assign({
            toolbar: ['imageStyle:inline', 'imageStyle:block', 'imageStyle:side']
        }, cfg.image);

        return cfg;
    }

    ClassicEditor.create = function (element, config) {
        return originalCreate.call(this, element, withDefaults(config));
    };
})();
