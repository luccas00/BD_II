// Fecha automaticamente alertas de sucesso depois de alguns segundos.
window.setTimeout(() => {
    document.querySelectorAll('.alert-success').forEach(element => {
        const alert = bootstrap.Alert.getOrCreateInstance(element);
        alert.close();
    });
}, 4500);
