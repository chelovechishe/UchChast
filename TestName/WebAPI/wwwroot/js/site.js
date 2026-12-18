function openEditModal(btn, modalId, fieldsMap) {
    const modal = document.getElementById(modalId);
    if (!modal) return;
    for (const [fieldId, dataKey] of Object.entries(fieldsMap)) {
        const input = document.getElementById(fieldId);
        if (input) input.value = btn.dataset[dataKey] ?? '';
    }
    new bootstrap.Modal(modal).show();
}