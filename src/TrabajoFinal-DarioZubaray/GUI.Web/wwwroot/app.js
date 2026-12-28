window.appTheme = {
    apply: function (theme) {
        var resolved = theme;
        if (theme === "System") {
            resolved = window.matchMedia("(prefers-color-scheme: dark)").matches ? "Dark" : "Light";
        }
        document.documentElement.dataset.theme = resolved;

        if (!window.__appThemeListener) {
            window.__appThemeListener = true;
            window.matchMedia("(prefers-color-scheme: dark)").addEventListener("change", function () {
                var pref = document.documentElement.dataset.themePref || "System";
                if (pref === "System") {
                    window.appTheme.apply("System");
                }
            });
        }

        document.documentElement.dataset.themePref = theme;
    }
};

window.appDownload = {
    text: function (filename, content) {
        var blob = new Blob(["\uFEFF" + content], { type: "text/csv;charset=utf-8;" });
        var url = URL.createObjectURL(blob);
        var link = document.createElement("a");
        link.href = url;
        link.download = filename;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        URL.revokeObjectURL(url);
    }
};
