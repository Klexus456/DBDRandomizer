window.localStorageService = {
    save: function (key, value) {
        localStorage.setItem(key, value);
    },

    load: function (key) {
        return localStorage.getItem(key);
    },

    remove: function (key) {
        localStorage.removeItem(key);
    }
};

// Descarga un texto como archivo (se usa en Exportar).
window.fileDownload = {
    json: function (fileName, content) {
        const url = URL.createObjectURL(
            new Blob([content], { type: "application/json" }));
        const link = document.createElement("a");
        link.href = url;
        link.download = fileName;
        link.click();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }
};
