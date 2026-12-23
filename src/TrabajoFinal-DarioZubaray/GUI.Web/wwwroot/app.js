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
