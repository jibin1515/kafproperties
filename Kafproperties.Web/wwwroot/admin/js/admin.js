// Rule 1: Drag & Drop Reordering (2-Item Swap) using SortableJS
function initSwapSortableTable(tbodySelector, postUrl) {
    const tbody = document.querySelector(tbodySelector);
    if (!tbody || typeof Sortable === "undefined") {
        return;
    }

    let initialRows = [];

    new Sortable(tbody, {
        handle: ".drag-handle-cell",
        filter: ".row-pinned",
        preventOnFilter: true,
        animation: 150,
        onMove: function (evt) {
            if (tbody.dataset.dragDisabled === "true") {
                return false;
            }
            if (evt.related && evt.related.classList.contains("row-pinned")) {
                return false;
            }
            return true;
        },
        onStart: function (evt) {
            if (tbody.dataset.dragDisabled === "true" || (evt.item && evt.item.classList.contains("row-pinned"))) {
                initialRows = [];
                return;
            }
            initialRows = Array.from(tbody.querySelectorAll("tr[data-id]"));
        },
        onEnd: function (evt) {
            if (tbody.dataset.dragDisabled === "true" || evt.oldIndex === evt.newIndex || !initialRows.length) {
                return;
            }

            const oldRow = initialRows[evt.oldIndex];
            const newRow = initialRows[evt.newIndex];
            if (!oldRow || !newRow || oldRow.classList.contains("row-pinned") || newRow.classList.contains("row-pinned")) {
                return;
            }

            const swappedRows = [...initialRows];
            swappedRows[evt.oldIndex] = newRow;
            swappedRows[evt.newIndex] = oldRow;

            tbody.innerHTML = "";
            swappedRows.forEach(function (row, idx) {
                tbody.appendChild(row);
                const badge = row.querySelector(".order-badge");
                if (badge) {
                    badge.textContent = String(idx + 1);
                }
            });

            oldRow.classList.remove("row-swapped");
            newRow.classList.remove("row-swapped");
            void oldRow.offsetWidth;
            oldRow.classList.add("row-swapped");
            newRow.classList.add("row-swapped");

            const orderedIds = swappedRows.map(function (row) {
                return parseInt(row.getAttribute("data-id"), 10);
            });

            const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
            const headers = { "Content-Type": "application/json" };
            if (tokenInput) {
                headers["RequestVerificationToken"] = tokenInput.value;
            }

            fetch(postUrl, {
                method: "POST",
                headers: headers,
                body: JSON.stringify(orderedIds)
            }).then(function (res) {
                if (!res.ok) {
                    console.error("Order update failed:", res.status);
                }
            }).catch(function (err) {
                console.error("Order update error:", err);
            });
        }
    });
}

// Rule 5: Single-image field remove handler (standard IDs for Create/Edit pages)
function removeSelectedImage() {
    removeFieldImage("", "imageFile", "imagePreviewContainer", "imagePreview", "removeImage");
}

function previewFieldImage(input, previewContainerId, previewImgId, hiddenRemoveId) {
    const container = document.getElementById(previewContainerId);
    const preview = document.getElementById(previewImgId);
    const removeInput = hiddenRemoveId ? document.getElementById(hiddenRemoveId) : null;

    if (!input.files || !input.files[0]) {
        return;
    }

    const file = input.files[0];
    if (removeInput) {
        removeInput.value = "false";
    }

    if (file.type.startsWith("video/")) {
        if (preview) {
            preview.style.display = "none";
        }
        const videoEl = container ? container.querySelector("video") : null;
        if (videoEl) {
            videoEl.src = URL.createObjectURL(file);
            videoEl.style.display = "block";
        }
        if (container) {
            container.style.display = "inline-block";
        }
        return;
    }

    const reader = new FileReader();
    reader.onload = function (e) {
        if (preview) {
            preview.src = e.target.result;
            preview.style.display = "block";
        }
        const videoEl = container ? container.querySelector("video") : null;
        if (videoEl) {
            videoEl.style.display = "none";
        }
        if (container) {
            container.style.display = "inline-block";
        }
    };
    reader.readAsDataURL(file);
}

function removeFieldImage(hasExistingAttr, fileInputId, previewContainerId, previewImgId, hiddenRemoveId) {
    const fileInput = document.getElementById(fileInputId);
    const container = document.getElementById(previewContainerId);
    const preview = document.getElementById(previewImgId);
    const removeInput = hiddenRemoveId ? document.getElementById(hiddenRemoveId) : null;

    const isExisting = container && container.getAttribute("data-has-existing") === "true";
    if (isExisting) {
        if (!confirm("Remove this image? The removal will take effect when you save.")) {
            return;
        }
        if (removeInput) {
            removeInput.value = "true";
        }
    } else if (removeInput) {
        removeInput.value = "false";
    }

    if (fileInput) {
        fileInput.value = "";
    }
    if (preview) {
        preview.removeAttribute("src");
        preview.style.display = "none";
    }
    const videoEl = container ? container.querySelector("video") : null;
    if (videoEl) {
        videoEl.removeAttribute("src");
        videoEl.style.display = "none";
    }
    if (container) {
        container.style.display = "none";
    }
}

// Section Active/Inactive toggle on unified Admin Homepage page
function bindSectionToggles(toggleUrl) {
    document.querySelectorAll(".section-toggle").forEach(function (checkbox) {
        checkbox.addEventListener("change", function () {
            const sectionKey = this.getAttribute("data-section-key");
            const isActive = this.checked;
            const pill = document.getElementById("status-pill-" + sectionKey);
            const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
            const headers = { "Content-Type": "application/json" };
            if (tokenInput) {
                headers["RequestVerificationToken"] = tokenInput.value;
            }

            fetch(toggleUrl, {
                method: "POST",
                headers: headers,
                body: JSON.stringify({ sectionKey: sectionKey, isActive: isActive })
            }).then(function (res) {
                if (!res.ok) {
                    throw new Error("Toggle failed");
                }
                if (pill) {
                    pill.textContent = isActive ? "Active" : "Inactive";
                    pill.classList.toggle("active", isActive);
                    pill.classList.toggle("inactive", !isActive);
                }
                const card = checkbox.closest(".admin-card");
                const hiddenActive = card ? card.querySelector('input[type="hidden"][name="IsActive"]') : null;
                if (hiddenActive) {
                    hiddenActive.value = isActive ? "true" : "false";
                }
            }).catch(function () {
                checkbox.checked = !isActive;
                alert("Failed to update section status. Please try again.");
            });
        });
    });
}

// Clean Rich Text Editor without any font-family or font-size controls
function initCleanRichTextEditors() {
    if (typeof Quill === "undefined") {
        return;
    }

    document.querySelectorAll("textarea[data-clean-rte]").forEach(function (textarea) {
        if (textarea.dataset.rteInitialized === "true") {
            return;
        }
        textarea.dataset.rteInitialized = "true";

        const isRtl = textarea.classList.contains("dir-rtl") || textarea.dataset.rteDir === "rtl";
        const wrapper = document.createElement("div");
        wrapper.className = "clean-rte-wrap" + (isRtl ? " clean-rte-rtl" : "");

        const editorHost = document.createElement("div");
        wrapper.appendChild(editorHost);
        textarea.parentNode.insertBefore(wrapper, textarea);
        textarea.style.display = "none";

        const quill = new Quill(editorHost, {
            theme: "snow",
            modules: {
                toolbar: [
                    ["bold", "italic", "underline"],
                    [{ list: "ordered" }, { list: "bullet" }],
                    ["link"],
                    ["clean"]
                ]
            },
            formats: ["bold", "italic", "underline", "list", "link"]
        });

        if (textarea.value && textarea.value.trim().length > 0) {
            quill.clipboard.dangerouslyPasteHTML(textarea.value);
        }

        function syncTextarea() {
            const plainText = quill.getText().trim();
            if (plainText.length === 0) {
                textarea.value = "";
                return;
            }
            const html = typeof quill.getSemanticHTML === "function"
                ? quill.getSemanticHTML()
                : quill.root.innerHTML;
            textarea.value = html.replace(/&nbsp;|&#160;|&#xA0;|\u00A0/gi, " ");
        }

        quill.on("text-change", syncTextarea);

        const form = textarea.closest("form");
        if (form) {
            form.addEventListener("submit", syncTextarea);
        }
    });
}

// Live URL Slug Preview (Rule 8)
function initSlugPreview(titleSelector, slugSelector, previewSelector, categorySelector, categoryPreviewSelector) {
    const titleInput = document.querySelector(titleSelector);
    const slugInput = document.querySelector(slugSelector);
    const previews = document.querySelectorAll(previewSelector);
    const categorySelect = categorySelector ? document.querySelector(categorySelector) : null;
    const categoryPreviews = categoryPreviewSelector ? document.querySelectorAll(categoryPreviewSelector) : [];

    function slugify(value) {
        return (value || "")
            .toLowerCase()
            .trim()
            .replace(/^\/+|\/+$/g, "")
            .replace(/[^a-z0-9\s-]/g, "")
            .replace(/[\s_-]+/g, "-")
            .replace(/^-+|-+$/g, "");
    }

    function updateCategoryPreview() {
        if (!categorySelect || !categoryPreviews.length) {
            return;
        }
        const selectedOption = categorySelect.options[categorySelect.selectedIndex];
        const catSlug = selectedOption ? (selectedOption.getAttribute("data-slug") || "").trim() : "";
        const displaySlug = catSlug || "category-slug";
        categoryPreviews.forEach(function (el) {
            el.textContent = displaySlug;
        });
    }

    updateCategoryPreview();
    if (categorySelect) {
        categorySelect.addEventListener("change", updateCategoryPreview);
    }

    if (!slugInput) {
        return;
    }

    function updatePreview(rawValue) {
        const cleaned = slugify(rawValue);
        const placeholder = slugInput.getAttribute("placeholder") || "your-slug";
        const text = cleaned || placeholder;
        previews.forEach(function (el) {
            el.textContent = text;
        });
    }

    let manuallyEdited = slugInput.value.trim().length > 0;
    updatePreview(slugInput.value);

    if (titleInput) {
        titleInput.addEventListener("input", function () {
            if (!manuallyEdited) {
                const generated = slugify(titleInput.value);
                slugInput.value = generated;
                updatePreview(generated);
            }
        });
    }

    slugInput.addEventListener("input", function () {
        manuallyEdited = slugInput.value.trim().length > 0;
        updatePreview(slugInput.value);
    });

    slugInput.addEventListener("blur", function () {
        const cleaned = slugify(slugInput.value);
        if (cleaned) {
            slugInput.value = cleaned;
        }
        updatePreview(slugInput.value);
    });
}

// Page Settings (Slug route preview & Load SEO Defaults)
function initPageSettingsHelpers() {
    const container = document.getElementById("pageSettingsFormFields");
    if (!container) {
        return;
    }

    const nameInput = document.getElementById("PageName");
    const slugInput = document.getElementById("PageSlug");
    const routePreview = document.getElementById("pagePublicRoutePreview");
    const metaTitle = document.getElementById("MetaTitle");
    const metaTitleAr = document.getElementById("MetaTitleAr");
    const metaDesc = document.getElementById("MetaDescription");
    const metaDescAr = document.getElementById("MetaDescriptionAr");
    const loadBtn = document.getElementById("loadSeoDefaultsBtn");

    function normalizeSlug(raw) {
        return (raw || "").trim().replace(/^\/+|\/+$/g, "").toLowerCase();
    }

    if (slugInput && !slugInput.readOnly && routePreview) {
        const syncRoutePreview = function () {
            const cleaned = normalizeSlug(slugInput.value);
            routePreview.textContent = cleaned === "index" || cleaned === "" ? "/" : "/" + cleaned;
        };
        slugInput.addEventListener("input", syncRoutePreview);
        syncRoutePreview();
    }

    if (slugInput && !slugInput.readOnly && nameInput) {
        let manuallyEdited = slugInput.value.trim().length > 0;
        nameInput.addEventListener("input", function () {
            if (!manuallyEdited) {
                const generated = (nameInput.value || "")
                    .toLowerCase()
                    .trim()
                    .replace(/[^a-z0-9\s-]/g, "")
                    .replace(/[\s_-]+/g, "-")
                    .replace(/^-+|-+$/g, "");
                slugInput.value = generated;
                if (routePreview) {
                    routePreview.textContent = "/" + generated;
                }
            }
        });
        slugInput.addEventListener("input", function () {
            manuallyEdited = slugInput.value.trim().length > 0;
        });
    }

    if (loadBtn) {
        let defaultsMap = {};
        try {
            defaultsMap = JSON.parse(container.getAttribute("data-seo-defaults") || "{}");
        } catch {
            defaultsMap = {};
        }

        loadBtn.addEventListener("click", function () {
            const slug = normalizeSlug(slugInput ? slugInput.value : "");
            const match = defaultsMap[slug];
            const pageName = (nameInput ? nameInput.value : "").trim() || "Page";

            if (match) {
                if (metaTitle) metaTitle.value = match.metaTitle || "";
                if (metaTitleAr) metaTitleAr.value = match.metaTitleAr || "";
                if (metaDesc) metaDesc.value = match.metaDescription || "";
                if (metaDescAr) metaDescAr.value = match.metaDescriptionAr || "";
                return;
            }

            if (metaTitle) {
                metaTitle.value = pageName + " | KAF Properties";
            }
            if (metaTitleAr) {
                metaTitleAr.value = pageName + " | كاف العقارية";
            }
            if (metaDesc) {
                metaDesc.value = "Learn more about " + pageName + " at KAF Properties — delivering excellence in real estate development, investment, and property management.";
            }
            if (metaDescAr) {
                metaDescAr.value = "تعرّف على المزيد حول " + pageName + " لدى كاف العقارية — التميز في التطوير العقاري والاستثمار وإدارة العقارات.";
            }
        });
    }
}

document.addEventListener("DOMContentLoaded", function () {
    initCleanRichTextEditors();
    initPageSettingsHelpers();
});
