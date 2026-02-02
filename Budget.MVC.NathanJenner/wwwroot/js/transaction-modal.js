// Transaction Modal Functions using Fetch API

let transactionModal = new bootstrap.Modal(document.getElementById('transactionModal'));
let modalContent = document.getElementById('transactionModalContent');

document.addEventListener('DOMContentLoaded', function () {
    // Initialize modal elements after DOM is ready
    transactionModal = new bootstrap.Modal(document.getElementById('transactionModal'));
    modalContent = document.getElementById('transactionModalContent');

    // Attach button click handler
    const btnAddTransaction = document.getElementById('btnAddTransaction');
    if (btnAddTransaction) {
        btnAddTransaction.addEventListener('click', openCreateTransactionModal);
    }
});

// Helper function to get anti-forgery token
function getAntiForgeryToken() {
    return document.querySelector('input[name="__RequestVerificationToken"]').value;
}

// Open Create Transaction Modal
async function openCreateTransactionModal() {
    try {
        const response = await fetch('/Transaction/GetCreateForm');
        if (!response.ok) throw new Error('Failed to load form');

        const html = await response.text();
        modalContent.innerHTML = html;
        transactionModal.show();

        // Attach form submit handler
        document.getElementById('transactionCreateForm').addEventListener('submit', handleCreateTransaction);
    } catch (error) {
        console.error('Error:', error);
        alert('Failed to open create form');
    }
}

// Handle Create Transaction Submission
async function handleCreateTransaction(event) {
    event.preventDefault();

    const form = event.target;
    const formData = new FormData(form);

    try {
        const response = await fetch('/Transaction/CreateModal', {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: formData
        });

        const result = await response.json();

        if (result.success) {
            transactionModal.hide();
            showSuccessMessage(result.message);
            // Reload the page to show updated transactions
            setTimeout(() => window.location.reload(), 1000);
        } else {
            showErrors(result.errors || [result.message], 'createErrorMessage');
        }
    } catch (error) {
        console.error('Error:', error);
        showErrors(['An error occurred while creating the transaction'], 'createErrorMessage');
    }
}

// Open Edit Transaction Modal
async function openEditTransactionModal(id) {
    try {
        const response = await fetch(`/Transaction/GetEditForm/${id}`);
        if (!response.ok) throw new Error('Failed to load form');

        const html = await response.text();
        modalContent.innerHTML = html;
        transactionModal.show();

        // Attach form submit handler
        document.getElementById('transactionEditForm').addEventListener('submit', (e) => handleEditTransaction(e, id));
    } catch (error) {
        console.error('Error:', error);
        alert('Failed to open edit form');
    }
}

// Handle Edit Transaction Submission
async function handleEditTransaction(event, id) {
    event.preventDefault();

    const form = event.target;
    const formData = new FormData(form);

    try {
        const response = await fetch(`/Transaction/EditModal/${id}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: formData
        });

        const result = await response.json();

        if (result.success) {
            transactionModal.hide();
            showSuccessMessage(result.message);
            setTimeout(() => window.location.reload(), 1000);
        } else {
            showErrors(result.errors || [result.message], 'editErrorMessage');
        }
    } catch (error) {
        console.error('Error:', error);
        showErrors(['An error occurred while updating the transaction'], 'editErrorMessage');
    }
}

// Open Delete Transaction Modal
async function openDeleteTransactionModal(id) {
    try {
        const response = await fetch(`/Transaction/GetDeleteConfirmation/${id}`);
        if (!response.ok) throw new Error('Failed to load confirmation');

        const html = await response.text();
        modalContent.innerHTML = html;
        transactionModal.show();

        // Attach form submit handler
        document.getElementById('transactionDeleteForm').addEventListener('submit', (e) => handleDeleteTransaction(e, id));
    } catch (error) {
        console.error('Error:', error);
        alert('Failed to open delete confirmation');
    }
}

// Handle Delete Transaction Submission
async function handleDeleteTransaction(event, id) {
    event.preventDefault();

    const form = event.target;
    const formData = new FormData(form);

    try {
        const response = await fetch(`/Transaction/DeleteModal/${id}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: formData
        });

        const result = await response.json();

        if (result.success) {
            transactionModal.hide();
            showSuccessMessage(result.message);
            setTimeout(() => window.location.reload(), 1000);
        } else {
            showErrors([result.message], 'deleteErrorMessage');
        }
    } catch (error) {
        console.error('Error:', error);
        showErrors(['An error occurred while deleting the transaction'], 'deleteErrorMessage');
    }
}

// Helper function to show success message
function showSuccessMessage(message) {
    const alertDiv = document.createElement('div');
    alertDiv.className = 'alert alert-success alert-dismissible fade show position-fixed top-0 start-50 translate-middle-x mt-3';
    alertDiv.style.zIndex = '9999';
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    document.body.appendChild(alertDiv);

    setTimeout(() => alertDiv.remove(), 3000);
}

// Helper function to show errors
function showErrors(errors, elementId) {
    const errorDiv = document.getElementById(elementId);
    if (errorDiv) {
        errorDiv.innerHTML = errors.join('<br>');
        errorDiv.classList.remove('d-none');
    }
}
