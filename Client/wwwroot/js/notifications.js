window.showBootstrapToast = (elementId, mensagem) => {
    const toastElement = document.getElementById(elementId);
    if (toastElement) {
        const toastBody = toastElement.querySelector('.toast-body');
        if (toastBody && mensagem) {
            toastBody.textContent = mensagem; // Define o texto da mensagem
        }

        const toast = new bootstrap.Toast(toastElement);
        toast.show();
    }
};