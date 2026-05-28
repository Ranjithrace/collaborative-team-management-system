(function () {
    const storageKey = "csms-theme-id";
    const customStorageKey = "csms-custom-theme-vars";

    const standardThemes = [
        { id: "default", name: "Default Blue", description: "Clean CSMS blue workspace style.", colors: ["#4f46e5", "#ffffff", "#0b1730"] },
        { id: "light", name: "Light Mode", description: "Bright, simple and readable.", colors: ["#2563eb", "#ffffff", "#f8fafc"] },
        { id: "discord", name: "Discord Dark", description: "Dark chat style close to Discord.", colors: ["#5865f2", "#313338", "#1e1f22"] },
        { id: "midnight", name: "Midnight", description: "Deep navy with soft blue accents.", colors: ["#38bdf8", "#0f172a", "#020617"] },
        { id: "beige", name: "Beige", description: "Warm and calm workspace colors.", colors: ["#d97706", "#f8f1e5", "#4a3428"] },
        { id: "rose", name: "Rose", description: "Soft rose and pink workspace theme.", colors: ["#e11d48", "#fff1f2", "#4a1020"] },
        { id: "emerald", name: "Emerald", description: "Green professional dashboard look.", colors: ["#059669", "#ecfdf5", "#052e2b"] },
        { id: "ocean", name: "Ocean", description: "Blue-green relaxed collaboration style.", colors: ["#0891b2", "#ecfeff", "#083344"] },
        { id: "cyberpunk", name: "Cyberpunk", description: "Neon purple and hot pink dark UI.", colors: ["#d946ef", "#111827", "#050014"] },
        { id: "lavender", name: "Lavender", description: "Soft purple and calm light surfaces.", colors: ["#8b5cf6", "#f5f3ff", "#2e1065"] },
        { id: "graphite", name: "Graphite", description: "Neutral dark gray professional theme.", colors: ["#94a3b8", "#1f2937", "#111827"] },
        { id: "forest", name: "Forest", description: "Dark green workspace with natural accents.", colors: ["#22c55e", "#102a1d", "#052e16"] },
        { id: "sunset", name: "Sunset", description: "Warm orange and coral light theme.", colors: ["#f97316", "#fff7ed", "#431407"] },
        { id: "coffee", name: "Coffee", description: "Dark espresso and cream workspace style.", colors: ["#a16207", "#2a1b13", "#120a06"] },
        { id: "nord", name: "Nord", description: "Cool blue-gray developer theme.", colors: ["#88c0d0", "#2e3440", "#1f2430"] },
        { id: "terminal", name: "Terminal", description: "Black and green hacker-style theme.", colors: ["#22c55e", "#020617", "#000000"] }
    ];

    const animatedThemes = [
        {
            id: "animated-singularity",
            name: "Singularity",
            label: "Black hole",
            description: "Deep-space theme with a glowing black-hole style animated background.",
            colors: ["#020617", "#a855f7", "#22d3ee"],
            previewClass: "csms-animated-preview-singularity"
        },
        {
            id: "animated-razer",
            name: "Razer Chroma",
            label: "RGB pulse",
            description: "Gaming-style dark theme with green/cyan animated grid energy.",
            colors: ["#020617", "#22c55e", "#06b6d4"],
            previewClass: "csms-animated-preview-razer"
        },
        {
            id: "animated-neon-rain",
            name: "Neon Rain",
            label: "Neon rain",
            description: "Cyberpunk dark theme with animated pink and cyan rain streaks.",
            colors: ["#030712", "#ec4899", "#38bdf8"],
            previewClass: "csms-animated-preview-neon-rain"
        },
        {
            id: "animated-aurora",
            name: "Aurora Dream",
            label: "Aurora",
            description: "Soft northern-light theme with slow teal, violet, and pink motion.",
            colors: ["#08111f", "#2dd4bf", "#f0abfc"],
            previewClass: "csms-animated-preview-aurora"
        },
        {
            id: "animated-solar",
            name: "Solar Storm",
            label: "Solar flare",
            description: "Warm animated theme with glowing orange/yellow solar motion.",
            colors: ["#170601", "#ff7a18", "#ffe066"],
            previewClass: "csms-animated-preview-solar"
        }
    ];

    const customDefaults = {
        "--csms-theme-bg": "#0f172a",
        "--csms-theme-topbar": "#111827",
        "--csms-theme-sidebar": "#020617",
        "--csms-theme-sidebar-soft": "#1e293b",
        "--csms-theme-card": "#1e293b",
        "--csms-theme-soft": "#334155",
        "--csms-theme-soft-2": "#475569",
        "--csms-theme-text": "#f8fafc",
        "--csms-theme-muted": "#cbd5e1",
        "--csms-theme-border": "#475569",
        "--csms-theme-accent": "#8b5cf6",
        "--csms-theme-accent-2": "#22d3ee",
        "--csms-theme-accent-soft": "#312e81",
        "--csms-theme-accent-text": "#ffffff",
        "--csms-theme-sidebar-text": "#dbeafe",
        "--csms-theme-sidebar-muted": "#93c5fd"
    };

    const customFields = [
        ["--csms-theme-bg", "Page background"],
        ["--csms-theme-topbar", "Top bar"],
        ["--csms-theme-sidebar", "Sidebar"],
        ["--csms-theme-sidebar-soft", "Sidebar controls"],
        ["--csms-theme-card", "Cards / panels"],
        ["--csms-theme-soft", "Soft surfaces"],
        ["--csms-theme-soft-2", "Secondary surfaces"],
        ["--csms-theme-text", "Main text"],
        ["--csms-theme-muted", "Muted text"],
        ["--csms-theme-border", "Borders"],
        ["--csms-theme-accent", "Primary accent"],
        ["--csms-theme-accent-2", "Second accent"],
        ["--csms-theme-accent-soft", "Accent soft background"],
        ["--csms-theme-accent-text", "Accent button text"],
        ["--csms-theme-sidebar-text", "Sidebar text"],
        ["--csms-theme-sidebar-muted", "Sidebar muted text"]
    ];

    function allThemeIds() {
        return [
            ...standardThemes.map(theme => theme.id),
            "custom",
            ...animatedThemes.map(theme => theme.id)
        ];
    }

    function getThemeId() {
        try {
            return sessionStorage.getItem(storageKey) || "default";
        } catch {
            return "default";
        }
    }

    function getCustomVars() {
        try {
            const raw = sessionStorage.getItem(customStorageKey);
            return raw ? { ...customDefaults, ...JSON.parse(raw) } : { ...customDefaults };
        } catch {
            return { ...customDefaults };
        }
    }

    function saveCustomVars(vars) {
        try {
            sessionStorage.setItem(customStorageKey, JSON.stringify(vars));
        } catch {
        }
    }

    function clearCustomInlineVars() {
        customFields.forEach(([key]) => {
            document.documentElement.style.removeProperty(key);
        });
    }

    function applyCustomInlineVars(vars) {
        customFields.forEach(([key]) => {
            document.documentElement.style.setProperty(key, vars[key] || customDefaults[key]);
        });
    }

    function setThemeId(themeId) {
        const validTheme = allThemeIds().includes(themeId) ? themeId : "default";

        document.documentElement.setAttribute("data-csms-theme", validTheme);

        if (validTheme === "custom") {
            applyCustomInlineVars(getCustomVars());
        } else {
            clearCustomInlineVars();
        }

        try {
            sessionStorage.setItem(storageKey, validTheme);
        } catch {
        }

        updateSelectedTheme(validTheme);
    }

    function updateSelectedTheme(themeId) {
        document.querySelectorAll("[data-csms-theme-option]").forEach(button => {
            const isSelected = button.dataset.csmsThemeOption === themeId;
            button.classList.toggle("csms-theme-option-selected", isSelected);
            button.setAttribute("aria-pressed", isSelected ? "true" : "false");
        });

        document.querySelectorAll("[data-csms-custom-theme-editor]").forEach(editor => {
            editor.classList.toggle("csms-custom-theme-selected", themeId === "custom");
        });
    }

    function createSwatches(colors) {
        const swatches = document.createElement("div");
        swatches.className = "csms-theme-swatches";

        colors.forEach(color => {
            const swatch = document.createElement("span");
            swatch.style.backgroundColor = color;
            swatches.appendChild(swatch);
        });

        return swatches;
    }

    function createThemeOption(theme, extraClass) {
        const button = document.createElement("button");
        button.type = "button";
        button.className = extraClass
            ? `csms-theme-option ${extraClass}`
            : "csms-theme-option";

        button.dataset.csmsThemeOption = theme.id;
        button.setAttribute("aria-pressed", "false");

        if (theme.previewClass) {
            const preview = document.createElement("div");
            preview.className = `csms-animated-theme-preview ${theme.previewClass}`;
            button.appendChild(preview);
        }

        button.appendChild(createSwatches(theme.colors));

        if (theme.label) {
            const label = document.createElement("span");
            label.className = "csms-animated-theme-label";
            label.textContent = theme.label;
            button.appendChild(label);
        }

        const name = document.createElement("strong");
        name.textContent = theme.name;

        const description = document.createElement("small");
        description.textContent = theme.description;

        button.appendChild(name);
        button.appendChild(description);

        button.addEventListener("click", function () {
            setThemeId(theme.id);
        });

        return button;
    }

    function readCustomEditor(editor) {
        const vars = {};

        customFields.forEach(([key]) => {
            const input = editor.querySelector(`[data-csms-custom-var="${key}"]`);
            vars[key] = input ? input.value : customDefaults[key];
        });

        return vars;
    }

    function updateCustomPreview(editor) {
        const preview = editor.querySelector("[data-csms-custom-preview]");

        if (!preview) {
            return;
        }

        const vars = readCustomEditor(editor);

        Object.keys(vars).forEach(key => {
            preview.style.setProperty(key, vars[key]);
        });
    }

    function setCustomEditorValues(editor, vars) {
        customFields.forEach(([key]) => {
            const input = editor.querySelector(`[data-csms-custom-var="${key}"]`);

            if (input) {
                input.value = vars[key] || customDefaults[key];
            }
        });

        updateCustomPreview(editor);
    }

    function createCustomEditor() {
        const editor = document.createElement("section");
        editor.className = "csms-custom-theme-editor";
        editor.setAttribute("data-csms-custom-theme-editor", "true");

        const header = document.createElement("div");
        header.className = "csms-custom-theme-header";

        const titleBlock = document.createElement("div");

        const title = document.createElement("h3");
        title.textContent = "Custom theme";

        const subtitle = document.createElement("p");
        subtitle.textContent = "Choose your own colors for this browser session. Nothing is saved to the database.";

        titleBlock.appendChild(title);
        titleBlock.appendChild(subtitle);

        const badge = document.createElement("span");
        badge.className = "csms-custom-theme-badge";
        badge.textContent = "17th style";

        header.appendChild(titleBlock);
        header.appendChild(badge);

        const body = document.createElement("div");
        body.className = "csms-custom-theme-body";

        const preview = document.createElement("div");
        preview.className = "csms-custom-theme-preview";
        preview.setAttribute("data-csms-custom-preview", "true");

        preview.innerHTML = `
            <div class="csms-custom-preview-topbar"></div>
            <div class="csms-custom-preview-shell">
                <div class="csms-custom-preview-sidebar">
                    <span></span>
                    <span></span>
                    <span></span>
                </div>
                <div class="csms-custom-preview-main">
                    <div class="csms-custom-preview-card">
                        <strong>Workspace preview</strong>
                        <p>Message preview with your custom colors.</p>
                        <button type="button">Action</button>
                    </div>
                </div>
            </div>
        `;

        const fields = document.createElement("div");
        fields.className = "csms-custom-theme-fields";

        customFields.forEach(([key, labelText]) => {
            const label = document.createElement("label");
            label.className = "csms-custom-color-field";

            const text = document.createElement("span");
            text.textContent = labelText;

            const input = document.createElement("input");
            input.type = "color";
            input.dataset.csmsCustomVar = key;
            input.value = getCustomVars()[key] || customDefaults[key];

            input.addEventListener("input", function () {
                updateCustomPreview(editor);
            });

            label.appendChild(text);
            label.appendChild(input);
            fields.appendChild(label);
        });

        body.appendChild(preview);
        body.appendChild(fields);

        const actions = document.createElement("div");
        actions.className = "csms-custom-theme-actions";

        const applyButton = document.createElement("button");
        applyButton.type = "button";
        applyButton.className = "csms-custom-theme-apply";
        applyButton.textContent = "Apply custom theme";
        applyButton.addEventListener("click", function () {
            const vars = readCustomEditor(editor);
            saveCustomVars(vars);
            setThemeId("custom");
        });

        const resetButton = document.createElement("button");
        resetButton.type = "button";
        resetButton.className = "csms-custom-theme-reset";
        resetButton.textContent = "Reset custom colors";
        resetButton.addEventListener("click", function () {
            const vars = { ...customDefaults };
            saveCustomVars(vars);
            setCustomEditorValues(editor, vars);
            setThemeId("custom");
        });

        actions.appendChild(applyButton);
        actions.appendChild(resetButton);

        editor.appendChild(header);
        editor.appendChild(body);
        editor.appendChild(actions);

        setCustomEditorValues(editor, getCustomVars());

        return editor;
    }

    function buildThemeModal() {
        const overlay = document.createElement("div");
        overlay.className = "csms-theme-modal-overlay";
        overlay.hidden = true;
        overlay.setAttribute("data-csms-theme-modal", "true");

        const modal = document.createElement("section");
        modal.className = "csms-theme-modal csms-enhanced-theme-modal";
        modal.setAttribute("role", "dialog");
        modal.setAttribute("aria-modal", "true");
        modal.setAttribute("aria-label", "Choose theme");

        const header = document.createElement("div");
        header.className = "csms-theme-modal-header";

        const titleBlock = document.createElement("div");

        const title = document.createElement("h2");
        title.textContent = "Choose theme";

        const subtitle = document.createElement("p");
        subtitle.textContent = "Theme is saved only in this browser session.";

        titleBlock.appendChild(title);
        titleBlock.appendChild(subtitle);

        const closeButton = document.createElement("button");
        closeButton.type = "button";
        closeButton.className = "csms-theme-modal-close";
        closeButton.setAttribute("aria-label", "Close theme picker");
        closeButton.textContent = "×";
        closeButton.addEventListener("click", closeThemeModal);

        header.appendChild(titleBlock);
        header.appendChild(closeButton);

        const normalTitle = document.createElement("h3");
        normalTitle.className = "csms-theme-section-title";
        normalTitle.textContent = "Themes";

        const normalGrid = document.createElement("div");
        normalGrid.className = "csms-theme-grid";
        standardThemes.forEach(theme => normalGrid.appendChild(createThemeOption(theme)));

        const animatedHeader = document.createElement("div");
        animatedHeader.className = "csms-animated-theme-header";

        const animatedTitle = document.createElement("h3");
        animatedTitle.textContent = "Animated themes";

        const animatedSubtitle = document.createElement("p");
        animatedSubtitle.textContent = "Animated backgrounds are visual only and do not change project data.";

        animatedHeader.appendChild(animatedTitle);
        animatedHeader.appendChild(animatedSubtitle);

        const animatedGrid = document.createElement("div");
        animatedGrid.className = "csms-animated-theme-grid";
        animatedThemes.forEach(theme => {
            animatedGrid.appendChild(createThemeOption(theme, "csms-animated-theme-option"));
        });

        const footer = document.createElement("div");
        footer.className = "csms-theme-modal-footer";

        const resetButton = document.createElement("button");
        resetButton.type = "button";
        resetButton.className = "csms-theme-reset-button";
        resetButton.textContent = "Reset default";
        resetButton.addEventListener("click", function () {
            setThemeId("default");
        });

        const doneButton = document.createElement("button");
        doneButton.type = "button";
        doneButton.className = "csms-theme-done-button";
        doneButton.textContent = "Done";
        doneButton.addEventListener("click", closeThemeModal);

        footer.appendChild(resetButton);
        footer.appendChild(doneButton);

        modal.appendChild(header);
        modal.appendChild(normalTitle);
        modal.appendChild(normalGrid);
        modal.appendChild(createCustomEditor());
        modal.appendChild(animatedHeader);
        modal.appendChild(animatedGrid);
        modal.appendChild(footer);

        overlay.appendChild(modal);

        overlay.addEventListener("click", function (event) {
            if (event.target === overlay) {
                closeThemeModal();
            }
        });

        return overlay;
    }

    function getOrCreateModal() {
        let modal = document.querySelector("[data-csms-theme-modal]");

        if (!modal) {
            modal = buildThemeModal();
            document.body.appendChild(modal);
        }

        return modal;
    }

    function openThemeModal() {
        const modal = getOrCreateModal();
        updateSelectedTheme(getThemeId());

        const editor = modal.querySelector("[data-csms-custom-theme-editor]");
        if (editor) {
            setCustomEditorValues(editor, getCustomVars());
        }

        modal.hidden = false;

        const selected = modal.querySelector(".csms-theme-option-selected");
        const first = modal.querySelector(".csms-theme-option");

        (selected || first)?.focus();
    }

    function closeThemeModal() {
        const modal = document.querySelector("[data-csms-theme-modal]");

        if (modal) {
            modal.hidden = true;
        }
    }

    function bindThemeButtons() {
        document.querySelectorAll("[data-csms-theme-open]").forEach(button => {
            if (button.dataset.csmsThemeBound === "true") {
                return;
            }

            button.dataset.csmsThemeBound = "true";

            button.addEventListener("click", function (event) {
                event.preventDefault();
                openThemeModal();
            });
        });
    }

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            closeThemeModal();
        }
    });

    setThemeId(getThemeId());

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", function () {
            setThemeId(getThemeId());
            bindThemeButtons();
        });
    } else {
        setThemeId(getThemeId());
        bindThemeButtons();
    }
})();
