document.querySelectorAll("[data-edit-dialog]").forEach(dialog => {
    const form = dialog.querySelector("form");

    const ouvrir = row => {
        form.querySelectorAll("[data-edit-field]").forEach(field => {
            const key = field.dataset.editField;
            field.value = row.dataset[key] ?? "";
        });
        dialog.showModal();
    };

    document.querySelectorAll("[data-edit-row]").forEach(row => {
        row.addEventListener("click", event => {
            if (event.target.closest("[data-edit-trigger]") || !event.target.closest("button")) {
                ouvrir(row);
            }
        });
    });

    dialog.querySelectorAll("[data-close-dialog]").forEach(button => {
        button.addEventListener("click", () => dialog.close());
    });

    if (dialog.dataset.openOnLoad === "true") {
        dialog.showModal();
    }
});
