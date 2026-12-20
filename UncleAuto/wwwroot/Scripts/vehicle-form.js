// Behaviour for the add / edit vehicle form (Views/Admin/_VehicleForm.cshtml).
$(function () {
    const allowedTypes = ["image/jpeg", "image/png"];
    const $alert = $("#formAlert");

    function showError(message) {
        $alert.text(message).removeClass("d-none");
        $("html, body").animate({ scrollTop: $alert.offset().top - 100 }, 200);
    }

    // ---------- Car / Motorcycle switch (add page only) ----------
    $("input[name='addType']").on("change", function () {
        const isCar = this.value === "car";
        $("#carForm").toggleClass("d-none", !isCar);
        $("#motorcycleForm").toggleClass("d-none", isCar);
        $alert.addClass("d-none");
    });

    // ---------- Make / model dropdowns ----------
    function addOption($select, value) {
        $select.append($("<option>", { value: value, text: value }));
    }

    $(".vehicle-form").each(function () {
        const $make = $(this).find(".make-select");
        const $model = $(this).find(".model-select");

        function loadModels(makeName, selected) {
            $model.empty().append($("<option>", { value: "", text: makeName ? "Choose model" : "Choose make first" })).prop("disabled", true);
            if (!makeName) return;
            $.getJSON($model.data("source"), { makeName: makeName }, function (models) {
                models.forEach(m => addOption($model, m.ModelName));
                if (selected) {
                    if (!models.some(m => m.ModelName === selected)) addOption($model, selected);
                    $model.val(selected);
                }
                $model.prop("disabled", false);
            });
        }

        $.getJSON($make.data("source"), function (makes) {
            makes.forEach(m => addOption($make, m.MakeName));
            const selectedMake = $make.data("selected");
            if (selectedMake) {
                if (!makes.some(m => m.MakeName === selectedMake)) addOption($make, selectedMake);
                $make.val(selectedMake);
                loadModels(selectedMake, $model.data("selected"));
            }
        });

        $make.on("change", function () { loadModels(this.value, null); });
        this.resetModels = () => loadModels("", null);
    });

    // ---------- Photo picker (existing photos + new files, drag & drop, choose cover) ----------
    // Each item is { name: "existing.jpg" } or { file: File }.
    $(".photo-picker").each(function () {
        const picker = this;
        const $grid = $(picker).find(".photo-grid");
        const $zone = $(picker).find(".dropzone");
        const input = $(picker).find("input[type=file]")[0];
        const photoPath = $(picker).data("photo-path") || "/";
        const initial = ($(picker).data("existing") || []).map(name => ({ name: name }));
        picker.items = initial.slice();

        function render() {
            $grid.empty();
            picker.items.forEach(function (item, i) {
                const url = item.file ? URL.createObjectURL(item.file) : photoPath + encodeURIComponent(item.name);
                const $item = $(`
                    <div class="photo-item ${i === 0 ? "is-cover" : ""}">
                        <img src="${url}" alt="">
                        ${i === 0 ? '<span class="cover-badge"><i class="bi bi-star-fill me-1"></i>Cover</span>' : ""}
                        ${item.file ? '<span class="new-badge">New</span>' : ""}
                        <div class="photo-actions">
                            ${i === 0 ? "" : '<button type="button" class="make-cover" title="Make cover photo"><i class="bi bi-star"></i></button>'}
                            <button type="button" class="remove" title="Remove"><i class="bi bi-x-lg"></i></button>
                        </div>
                    </div>`);
                if (item.file) $item.find("img").on("load", () => URL.revokeObjectURL(url));
                $item.find(".remove").on("click", () => { picker.items.splice(i, 1); render(); });
                $item.find(".make-cover").on("click", () => { picker.items.unshift(picker.items.splice(i, 1)[0]); render(); });
                $grid.append($item);
            });
            $zone.toggleClass("compact", picker.items.length > 0);
        }

        function addFiles(list) {
            const rejected = [];
            Array.from(list).forEach(f => allowedTypes.includes(f.type) ? picker.items.push({ file: f }) : rejected.push(f.name));
            if (rejected.length) showError("Only JPG and PNG photos are allowed. Skipped: " + rejected.join(", "));
            render();
        }

        input.addEventListener("change", function () { addFiles(this.files); this.value = ""; });
        $zone.on("dragover dragenter", e => { e.preventDefault(); $zone.addClass("dragging"); });
        $zone.on("dragleave dragend drop", () => $zone.removeClass("dragging"));
        $zone.on("drop", e => { e.preventDefault(); addFiles(e.originalEvent.dataTransfer.files); });

        picker.reset = function () { picker.items = initial.slice(); render(); };
        render();
    });

    // ---------- Save ----------
    $(".vehicle-form").on("submit", function (e) {
        e.preventDefault();
        const form = this;
        const isEdit = $(form).data("mode") === "edit";
        const kind = $(form).data("kind");
        const items = $(form).find(".photo-picker")[0].items;
        $alert.addClass("d-none");

        if (!form.checkValidity()) {
            form.classList.add("was-validated");
            showError("Please fill in all required fields (marked with *).");
            return;
        }
        if (items.length === 0) {
            showError("Please add at least one photo.");
            return;
        }

        const data = new FormData(form);
        items.forEach(function (item, i) {
            if (item.name) {
                data.append("KeptPhotos", item.name);
                if (i === 0) data.append("CoverPhoto", item.name);
            } else {
                data.append(i === 0 ? "MainPhotoFile" : "AdditionalPhotoFiles", item.file);
            }
        });

        const $btn = $(form).find("button[type=submit]").prop("disabled", true);
        $btn.find(".spinner-border").removeClass("d-none");

        $.ajax({ url: $(form).data("url"), type: "POST", data: data, processData: false, contentType: false })
            .done(function (response) {
                if (!response.success) { showError(response.message || "Could not save the vehicle."); return; }
                const noun = kind === "car" ? "Car" : "Motorcycle";
                $("#successTitle").text(isEdit ? "Changes saved!" : noun + " published!");
                $("#successText").text(isEdit ? "The vehicle page is up to date." : "It is now visible on the website.");
                $("#successView").attr("href", response.vehicleId
                    ? (kind === "car" ? "/Vehicle/CarDetails" : "/Vehicle/MotorcycleDetails") + "?VehicleId=" + response.vehicleId
                    : "/");
                $("#successAddAnother").toggleClass("d-none", isEdit).data("form", form.id);
                $("#successKeepEditing").toggleClass("d-none", !isEdit);
                bootstrap.Modal.getOrCreateInstance(document.getElementById("successModal")).show();
            })
            .fail(function () { showError("Server error. Please try again."); })
            .always(function () {
                $btn.prop("disabled", false);
                $btn.find(".spinner-border").addClass("d-none");
            });
    });

    // Add page: "Clear form"
    $(".vehicle-form").on("reset", function () {
        const form = this;
        form.classList.remove("was-validated");
        $alert.addClass("d-none");
        $(form).find(".photo-picker")[0].reset();
        setTimeout(() => form.resetModels(), 0);
    });

    // Edit page: "Discard changes" reloads the saved version
    $(".vehicle-form .discard-btn").on("click", function () {
        if (confirm("Discard your changes?")) window.location.reload();
    });

    $("#successAddAnother").on("click", function () {
        document.getElementById($(this).data("form")).reset();
        bootstrap.Modal.getInstance(document.getElementById("successModal")).hide();
        window.scrollTo({ top: 0, behavior: "smooth" });
    });

    // Edit page: after saving, reload so the photos show their saved state
    $("#successKeepEditing").on("click", () => window.location.reload());

    $(".vehicle-form input[name=VinCode]").on("input", function () { this.value = this.value.toUpperCase(); });
});
