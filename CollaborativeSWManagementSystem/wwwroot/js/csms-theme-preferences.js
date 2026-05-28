(function () {
    if (window.__csmsThemePreferencesLoaded) {
        return;
    }

    window.__csmsThemePreferencesLoaded = true;

    const storageKey = "csms-theme-id";
    const customStorageKey = "csms-custom-theme-vars";

    const allowedThemeIds = new Set([
        "default",
        "light",
        "discord",
        "midnight",
        "beige",
        "rose",
        "emerald",
        "ocean",
        "cyberpunk",
        "lavender",
        "graphite",
        "forest",
        "sunset",
        "coffee",
        "nord",
        "terminal",
        "custom",
        "animated-singularity",
        "animated-razer",
        "animated-neon-rain",
        "animated-aurora",
        "animated-solar"
    ]);

    const customThemeVariables = [
        "--csms-theme-bg",
        "--csms-theme-topbar",
        "--csms-theme-sidebar",
        "--csms-theme-sidebar-soft",
        "--csms-theme-card",
        "--csms-theme-soft",
        "--csms-theme-soft-2",
        "--csms-theme-text",
        "--csms-theme-muted",
        "--csms-theme-border",
        "--csms-theme-accent",
        "--csms-theme-accent-2",
        "--csms-theme-accent-soft",
        "--csms-theme-accent-text",
        "--csms-theme-sidebar-text",
        "--csms-theme-sidebar-muted"
    ];

    let isLoadingFromServer = false;
    let saveTimer = null;
    let lastSavedPayload = "";

    function normalizeThemeId(themeId) {
        const normalized = (themeId || "").trim();

        return allowedThemeIds.has(normalized)
            ? normalized
            : "default";
    }

    function isCustomTheme(themeId) {
        return normalizeThemeId(themeId) === "custom";
    }

    function getAntiForgeryToken() {
        const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');

        return tokenInput ? tokenInput.value : "";
    }

    function getCurrentThemeId() {
        return normalizeThemeId(
            document.documentElement.getAttribute("data-csms-theme") ||
            sessionStorage.getItem(storageKey) ||
            "default"
        );
    }

    function getCustomThemeJson() {
        const themeId = getCurrentThemeId();

        if (!isCustomTheme(themeId)) {
            return "";
        }

        try {
            const raw = sessionStorage.getItem(customStorageKey);

            if (raw) {
                const parsed = JSON.parse(raw);
                const normalized = {};

                customThemeVariables.forEach(variableName => {
                    const value = parsed[variableName];

                    if (typeof value === "string" && /^#[0-9a-fA-F]{6}$/.test(value.trim())) {
                        normalized[variableName] = value.trim();
                    }
                });

                return Object.keys(normalized).length > 0
                    ? JSON.stringify(normalized)
                    : "";
            }
        } catch {
        }

        const inlineStyle = document.documentElement.style;
        const normalized = {};

        customThemeVariables.forEach(variableName => {
            const value = inlineStyle.getPropertyValue(variableName).trim();

            if (/^#[0-9a-fA-F]{6}$/.test(value)) {
                normalized[variableName] = value;
            }
        });

        return Object.keys(normalized).length > 0
            ? JSON.stringify(normalized)
            : "";
    }

    function applyCustomThemeJson(customThemeJson) {
        if (!customThemeJson) {
            return;
        }

        try {
            const parsed = JSON.parse(customThemeJson);
            const normalized = {};

            customThemeVariables.forEach(variableName => {
                const value = parsed[variableName];

                if (typeof value === "string" && /^#[0-9a-fA-F]{6}$/.test(value.trim())) {
                    const colorValue = value.trim();
                    normalized[variableName] = colorValue;
                    document.documentElement.style.setProperty(variableName, colorValue);
                }
            });

            if (Object.keys(normalized).length > 0) {
                sessionStorage.setItem(customStorageKey, JSON.stringify(normalized));
            }
        } catch {
        }
    }

    function clearCustomInlineVariables() {
        customThemeVariables.forEach(variableName => {
            document.documentElement.style.removeProperty(variableName);
        });
    }

    async function loadThemePreferenceFromServer() {
        try {
            isLoadingFromServer = true;

            const response = await fetch("/Home/GetThemePreference", {
                method: "GET",
                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                }
            });

            if (!response.ok) {
                return;
            }

            const data = await response.json();

            if (!data || !data.isAuthenticated) {
                return;
            }

            const themePreference = normalizeThemeId(data.themePreference || "default");
            const customThemeJson = data.themeCustomColorsJson || "";

            sessionStorage.setItem(storageKey, themePreference);

            if (isCustomTheme(themePreference) && customThemeJson) {
                applyCustomThemeJson(customThemeJson);
            } else {
                clearCustomInlineVariables();
                sessionStorage.removeItem(customStorageKey);
            }

            document.documentElement.setAttribute("data-csms-theme", themePreference);
        } catch {
        } finally {
            window.setTimeout(() => {
                isLoadingFromServer = false;
            }, 450);
        }
    }

    async function saveThemePreferenceToServer() {
        if (isLoadingFromServer) {
            return;
        }

        const token = getAntiForgeryToken();

        if (!token) {
            return;
        }

        const themePreference = getCurrentThemeId();
        const themeCustomColorsJson = isCustomTheme(themePreference)
            ? getCustomThemeJson()
            : "";

        const payloadKey = `${themePreference}|${themeCustomColorsJson}`;

        if (payloadKey === lastSavedPayload) {
            return;
        }

        lastSavedPayload = payloadKey;

        try {
            const body = new URLSearchParams();
            body.set("__RequestVerificationToken", token);
            body.set("ThemePreference", themePreference);
            body.set("ThemeCustomColorsJson", themeCustomColorsJson);

            await fetch("/Home/SaveThemePreference", {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
                    "X-Requested-With": "XMLHttpRequest",
                    "RequestVerificationToken": token
                },
                body: body.toString()
            });
        } catch {
            lastSavedPayload = "";
        }
    }

    function scheduleThemeSave(delayMs) {
        if (isLoadingFromServer) {
            return;
        }

        window.clearTimeout(saveTimer);
        saveTimer = window.setTimeout(saveThemePreferenceToServer, delayMs || 650);
    }

    function bindThemePreferencePersistence() {
        loadThemePreferenceFromServer();

        const observer = new MutationObserver(mutations => {
            const shouldSave = mutations.some(mutation =>
                mutation.type === "attributes" &&
                (
                    mutation.attributeName === "data-csms-theme" ||
                    mutation.attributeName === "style"
                )
            );

            if (shouldSave) {
                scheduleThemeSave(850);
            }
        });

        observer.observe(document.documentElement, {
            attributes: true,
            attributeFilter: ["data-csms-theme", "style"]
        });

        document.addEventListener("click", event => {
            const themeControl = event.target.closest(
                "[data-csms-theme-option], .csms-custom-theme-apply, .csms-custom-theme-reset, .csms-theme-reset-button, .csms-theme-done-button"
            );

            if (themeControl) {
                window.setTimeout(() => scheduleThemeSave(500), 500);
            }
        });

        document.addEventListener("input", event => {
            const colorInput = event.target.closest("[data-csms-custom-var], .csms-custom-color-field input[type='color']");

            if (colorInput) {
                window.setTimeout(() => scheduleThemeSave(900), 800);
            }
        });

        document.addEventListener("change", event => {
            const colorInput = event.target.closest("[data-csms-custom-var], .csms-custom-color-field input[type='color']");

            if (colorInput) {
                window.setTimeout(() => scheduleThemeSave(700), 500);
            }
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", bindThemePreferencePersistence);
    } else {
        bindThemePreferencePersistence();
    }
})();
