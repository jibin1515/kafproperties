(function () {
    "use strict";

    var root = document.getElementById("social");
    if (!root) return;

    var host = root.dataset.host || "";
    var fallbackImage = root.dataset.fallbackImage || "/en/assets/images/kaf-logo.png";
    var token = (root.querySelector('input[name="__RequestVerificationToken"]') || {}).value || "";

    var RATIO = 1200 / 630, TOLERANCE = 0.05, MIN_W = 600, GOOD_W = 1200, WARN_BYTES = 600 * 1024, MAX_BYTES = 5 * 1024 * 1024;
    var TITLE_MAX = 60, DESC_MAX = 155;
    var FIELDS = ["t", "d", "u"];

    function clean(s) { return (s || "").replace(/\s+/g, " ").trim(); }

    function post(url, body, isForm) {
        var headers = { "RequestVerificationToken": token };
        if (!isForm) headers["Content-Type"] = "application/json";
        return fetch(url, {
            method: "POST",
            credentials: "same-origin",
            headers: headers,
            body: isForm ? body : JSON.stringify(body)
        }).then(function (r) {
            return r.json().catch(function () { return {}; }).then(function (data) {
                data.__ok = r.ok;
                data.__status = r.status;
                return data;
            });
        });
    }

    function list(ul, items) {
        if (!ul) return;
        ul.textContent = "";
        (items || []).forEach(function (t) {
            var li = document.createElement("li");
            li.textContent = t;
            ul.appendChild(li);
        });
    }

    function Upload(el) {
        var self = this;
        this.el = el;
        this.path = el.dataset.path;
        this.file = el.querySelector('[data-role="file"]');
        this.thumb = el.querySelector('[data-role="thumb"]');
        this.removeBtn = el.querySelector('[data-role="remove"]');
        this.choose = el.querySelector('[data-role="choose"]');
        this.info = el.querySelector('[data-role="info"]');
        this.errors = el.querySelector('[data-role="errors"]');
        this.warnings = el.querySelector('[data-role="warnings"]');
        this.onChange = function () { };

        if (this.file) {
            this.file.addEventListener("change", function () {
                if (self.file.files.length) self.pick(self.file.files[0]);
            });
        }
        if (this.removeBtn) {
            this.removeBtn.addEventListener("click", function (e) {
                e.preventDefault();
                e.stopPropagation();
                self.remove();
            });
        }
    }

    Upload.prototype.imageUrl = function () {
        var img = this.thumb.querySelector("img");
        return img ? img.getAttribute("src") : "";
    };

    Upload.prototype.show = function (errors, warnings) {
        list(this.errors, errors);
        list(this.warnings, warnings);
    };

    Upload.prototype.pick = function (file) {
        var self = this;
        this.show([], []);
        var errors = [];
        var warnings = [];

        if (!/^image\/(jpeg|png)$/i.test(file.type)) {
            errors.push("This file is not a JPG or PNG image.");
        }
        if (file.size > MAX_BYTES) {
            errors.push("The file is " + (file.size / 1048576).toFixed(1) + " MB. The limit is 5 MB.");
        } else if (file.size > WARN_BYTES) {
            warnings.push("The file is " + Math.round(file.size / 1024) + " KB. WhatsApp may skip preview images over ~600 KB; compress it if possible.");
        }

        var url = URL.createObjectURL(file);
        var probe = new Image();
        probe.onload = function () {
            URL.revokeObjectURL(url);
            var w = probe.naturalWidth, h = probe.naturalHeight, ratio = w / h;
            if (Math.abs(ratio - RATIO) / RATIO > TOLERANCE) {
                errors.push("The image is " + w + " × " + h + " px (ratio " + ratio.toFixed(2) + " : 1). It must be 1.91 : 1, for example 1200 × 630 px.");
            } else if (w < MIN_W) {
                errors.push("The image is only " + w + " px wide. Minimum is " + MIN_W + " px (recommended 1200 × 630 px).");
            } else if (w < GOOD_W) {
                warnings.push("The image is " + w + " × " + h + " px. 1200 × 630 px looks sharper on large displays.");
            }

            if (errors.length) {
                self.show(errors, warnings);
                self.file.value = "";
                return;
            }
            self.send(file, warnings);
        };
        probe.onerror = function () {
            URL.revokeObjectURL(url);
            errors.push("This file is not a readable image.");
            self.show(errors, warnings);
            self.file.value = "";
        };
        probe.src = url;
    };

    Upload.prototype.send = function (file, warnings) {
        var self = this;
        if (this.info) this.info.textContent = "Uploading...";
        var form = new FormData();
        form.append("path", this.path);
        form.append("file", file);

        post("/admin/social/image", form, true).then(function (res) {
            self.file.value = "";
            if (!res.__ok) {
                if (self.info) self.info.textContent = "";
                self.show(res.errors || [res.error || "Upload failed."], res.warnings || warnings);
                return;
            }
            self.setImage(res.url, res.width, res.height);
            self.show([], res.warnings || warnings);
            self.onChange();
        }).catch(function () {
            if (self.info) self.info.textContent = "";
            self.show(["Upload failed. Check your network connection and try again."], []);
        });
    };

    Upload.prototype.setImage = function (url, w, h) {
        this.thumb.className = "soc-thumb";
        this.thumb.textContent = "";
        var img = document.createElement("img");
        img.src = url;
        img.alt = "Social preview";
        this.thumb.appendChild(img);
        if (this.info) this.info.textContent = w && h ? w + " × " + h + " px" : "";
        if (this.choose) this.choose.textContent = "Replace image";
        if (this.removeBtn) this.removeBtn.style.display = "inline-flex";
    };

    Upload.prototype.remove = function () {
        var self = this;
        if (!confirm("Remove this image? The removal will take effect immediately.")) return;
        post("/admin/social/image/remove", { path: this.path }).then(function (res) {
            if (!res.__ok) {
                self.show([res.error || "Could not remove the image."], []);
                return;
            }
            self.thumb.className = "soc-thumb is-empty";
            self.thumb.innerHTML = '<span>1200 &times; 630</span>';
            if (self.info) self.info.textContent = "";
            if (self.choose) self.choose.textContent = "Choose image";
            if (self.removeBtn) self.removeBtn.style.display = "none";
            self.show([], []);
            self.onChange();
        });
    };

    function Item(el) {
        var self = this;
        this.el = el;
        this.path = el.dataset.path;
        this.inputs = {};
        this.initial = {};

        FIELDS.forEach(function (f) {
            var input = el.querySelector('[data-f="' + f + '"]');
            if (input) {
                self.inputs[f] = input;
                self.initial[f] = input.value;
                input.addEventListener("input", function () { self.refresh(); });
            }
        });

        var uploadEl = el.querySelector(".soc-upload");
        if (uploadEl) {
            this.upload = new Upload(uploadEl);
            this.upload.onChange = function () {
                self.markCustom(true);
                self.refresh();
            };
        }

        this.saveBtn = el.querySelector('[data-act="save"]');
        this.resetBtn = el.querySelector('[data-act="reset"]');
        this.msg = el.querySelector('[data-role="msg"]');

        if (this.saveBtn) this.saveBtn.addEventListener("click", function () { self.save(); });
        if (this.resetBtn) this.resetBtn.addEventListener("click", function () { self.reset(); });

        var copyBtn = el.querySelector('[data-act="copy"]');
        if (copyBtn) copyBtn.addEventListener("click", function () { self.copy(); });

        var fb = el.querySelector('[data-act="facebook"]');
        if (fb) fb.addEventListener("click", function () { self.facebook(); });

        this.refresh();
    }

    Item.prototype.fallback = function (f) { return this.el.dataset["d" + f] || ""; };
    Item.prototype.effective = function (f) { return clean(this.inputs[f] ? this.inputs[f].value : "") || clean(this.fallback(f)); };
    Item.prototype.dirty = function () {
        var s = this;
        return FIELDS.some(function (f) { return s.inputs[f] && s.inputs[f].value !== s.initial[f]; });
    };
    Item.prototype.imageUrl = function () {
        var own = this.upload && this.upload.imageUrl();
        return own ? own : fallbackImage;
    };

    Item.prototype.refresh = function () {
        var self = this;
        FIELDS.forEach(function (f) {
            if (!self.inputs[f]) return;
            if (f === "u") {
                var shown = clean(self.inputs[f].value) || self.inputs[f].placeholder || "";
                var domain = shown.replace(/^https?:\/\//i, "").split("/")[0] || (host || "").replace(/^https?:\/\//i, "");
                var uEl = self.el.querySelector('[data-s="u"]');
                if (uEl) uEl.textContent = domain;
                return;
            }

            var own = clean(self.inputs[f].value);
            var text = self.effective(f);
            var max = f === "t" ? TITLE_MAX : DESC_MAX;

            var n = self.el.querySelector('[data-n="' + f + '"]');
            if (n) {
                n.textContent = (own ? "" : "page text, ") + text.length + " / " + max;
                n.className = "seo-n " + (text.length > 0 && text.length <= max ? "ok" : "off") + (own ? "" : " using");
            }
            var sEl = self.el.querySelector('[data-s="' + f + '"]');
            if (sEl) sEl.textContent = text;
        });

        var cardImg = self.el.querySelector('[data-role="cardimg"]');
        if (cardImg) cardImg.style.backgroundImage = "url('" + self.imageUrl().replace(/'/g, "%27") + "')";

        var isDirty = this.dirty();
        if (this.saveBtn) this.saveBtn.disabled = !isDirty;
        this.el.classList.toggle("is-dirty", isDirty);
        if (isDirty) this.say("Not saved yet.", "");
    };

    Item.prototype.say = function (text, kind) {
        if (!this.msg) return;
        this.msg.textContent = text;
        this.msg.className = "seo-msg" + (kind ? " " + kind : "");
    };

    Item.prototype.markCustom = function (on) {
        this.el.dataset.custom = on ? "1" : "0";
        var tag = this.el.querySelector('[data-role="state"]');
        if (tag) {
            tag.textContent = on ? "Custom" : "Automatic";
            tag.className = "an-tag " + (on ? "seo-good" : "seo-off");
        }
        if (this.resetBtn) this.resetBtn.hidden = !on;
    };

    Item.prototype.save = function () {
        var self = this;
        if (this.saveBtn) this.saveBtn.disabled = true;
        this.say("Saving...", "");

        post("/admin/social/save", {
            path: this.path,
            title: this.inputs.t ? this.inputs.t.value : "",
            description: this.inputs.d ? this.inputs.d.value : "",
            url: this.inputs.u ? this.inputs.u.value : ""
        }).then(function (res) {
            if (!res.__ok) throw new Error(res.error || "Could not save.");
            FIELDS.forEach(function (f) {
                if (self.inputs[f]) self.initial[f] = self.inputs[f].value;
            });
            var anyCustom = FIELDS.some(function (f) {
                return self.inputs[f] && clean(self.inputs[f].value);
            }) || (self.upload && self.upload.imageUrl());

            self.markCustom(!!anyCustom);
            self.el.classList.remove("is-dirty");
            self.say("Saved. Social platforms will show this preview.", "ok");
        }).catch(function (e) {
            if (self.saveBtn) self.saveBtn.disabled = false;
            self.say(e.message, "err");
        });
    };

    Item.prototype.reset = function () {
        var self = this;
        if (!confirm("Revert this page's preview and remove custom image?")) return;
        post("/admin/social/reset", { path: this.path }).then(function (res) {
            if (!res.__ok) {
                self.say(res.error || "Could not reset.", "err");
                return;
            }
            FIELDS.forEach(function (f) {
                if (self.inputs[f]) {
                    self.inputs[f].value = "";
                    self.initial[f] = "";
                }
            });
            if (self.upload) {
                self.upload.thumb.className = "soc-thumb is-empty";
                self.upload.thumb.innerHTML = '<span>1200 &times; 630</span>';
                if (self.upload.info) self.upload.info.textContent = "";
                if (self.upload.choose) self.upload.choose.textContent = "Choose image";
                if (self.upload.removeBtn) self.upload.removeBtn.style.display = "none";
                self.upload.show([], []);
            }
            self.markCustom(false);
            self.refresh();
            self.say("Reverted to automatic page preview.", "ok");
        });
    };

    Item.prototype.copy = function () {
        var self = this;
        var stamp = Math.floor((Date.now() - 1767225600000) / 1000).toString(36);
        var path = this.path.charAt(0) === "/" ? this.path : "/" + this.path;
        var url = host.replace(/\/+$/, "") + path + "?v=" + stamp;

        var done = function () { self.say("Copied fresh preview link to clipboard.", "ok"); };
        if (navigator.clipboard && navigator.clipboard.writeText) {
            navigator.clipboard.writeText(url).then(done, function () { window.prompt("Copy fresh preview link:", url); });
        } else {
            window.prompt("Copy fresh preview link:", url);
        }
    };

    Item.prototype.facebook = function () {
        var self = this;
        this.say("Asking Facebook to refresh cache...", "");
        post("/admin/social/refresh", { path: this.path }).then(function (res) {
            self.say(res.message || "Facebook refreshed.", "ok");
        }).catch(function () {
            self.say("Could not reach the server.", "err");
        });
    };

    var items = Array.prototype.map.call(root.querySelectorAll(".soc-item"), function (el) { return new Item(el); });
    if (!items.length) {
        Array.prototype.forEach.call(root.querySelectorAll(".soc-upload"), function (u) { new Upload(u); });
    }

    var search = document.getElementById("socSearch");
    var onlyCustom = document.getElementById("socOnlyCustom");
    var none = document.getElementById("socNone");

    function applyFilters() {
        var q = clean(search ? search.value : "").toLowerCase();
        var customOnly = onlyCustom && onlyCustom.checked;
        var shown = 0;

        items.forEach(function (it) {
            var matchSearch = !q || it.el.dataset.search.indexOf(q) !== -1;
            var matchCustom = !customOnly || it.el.dataset.custom === "1";
            var ok = matchSearch && matchCustom;
            it.el.classList.toggle("is-hidden", !ok);
            if (ok) shown++;
        });

        if (none) none.hidden = shown !== 0 || !items.length;
    }

    if (search) search.addEventListener("input", applyFilters);
    if (onlyCustom) onlyCustom.addEventListener("change", applyFilters);

    window.addEventListener("beforeunload", function (e) {
        if (items.some(function (it) { return it.dirty(); })) {
            e.preventDefault();
            e.returnValue = "";
        }
    });
})();
