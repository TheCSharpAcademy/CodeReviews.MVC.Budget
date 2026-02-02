// Category Modal Functions using Fetch API

let categoryModal;
let modalContent;

document.addEventListener('DOMContentLoaded', function() {
    // Initialize modal elements after DOM is ready
    categoryModal = new bootstrap.Modal(document.getElementById('categoryModal'));
    modalContent = document.getElementById('categoryModalContent');
    
    // Attach button click handler
    const btnAddCategory = document.getElementById('btnAddCategory');
    if (btnAddCategory) {
        btnAddCategory.addEventListener('click', openCreateCategoryModal);
    }
});

// Helper function to get anti-forgery token
function getAntiForgeryToken() {
    return document.querySelector('input[name="__RequestVerificationToken"]').value;
}

// Open Create Category Modal
async function openCreateCategoryModal() {
    try {
        const response = await fetch('/Category/GetCreateForm');
        if (!response.ok) throw new Error('Failed to load form');

        const html = await response.text();
        modalContent.innerHTML = html;
        categoryModal.show();

        // Attach form submit handler
        document.getElementById('categoryCreateForm').addEventListener('submit', handleCreateCategory);
    } catch (error) {
        console.error('Error:', error);
        alert('Failed to open create form');
    }
}

// Handle Create Category Submission
async function handleCreateCategory(event) {
    event.preventDefault();

    const form = event.target;
    const formData = new FormData(form);

    try {
        const response = await fetch('/Category/CreateModal', {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: formData
        });

        const result = await response.json();

        if (result.success) {
            categoryModal.hide();
            showSuccessMessage(result.message);
            // Reload the page to show updated categories
            setTimeout(() => window.location.reload(), 1000);
        } else {
            showErrors(result.errors || [result.message], 'createErrorMessage');
        }
    } catch (error) {
        console.error('Error:', error);
        showErrors(['An error occurred while creating the category'], 'createErrorMessage');
    }
}

// Open Edit Category Modal
async function openEditCategoryModal(id) {
    try {
        const response = await fetch(`/Category/GetEditForm/${id}`);
        if (!response.ok) throw new Error('Failed to load form');

        const html = await response.text();
        modalContent.innerHTML = html;
        categoryModal.show();

        // Attach form submit handler
        document.getElementById('categoryEditForm').addEventListener('submit', (e) => handleEditCategory(e, id));
    } catch (error) {
        console.error('Error:', error);
        alert('Failed to open edit form');
    }
}

// Handle Edit Category Submission
async function handleEditCategory(event, id) {
    event.preventDefault();

    const form = event.target;
    const formData = new FormData(form);

    try {
        const response = await fetch(`/Category/EditModal/${id}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: formData
        });

        const result = await response.json();

        if (result.success) {
            categoryModal.hide();
            showSuccessMessage(result.message);
            setTimeout(() => window.location.reload(), 1000);
        } else {
            showErrors(result.errors || [result.message], 'editErrorMessage');
        }
    } catch (error) {
        console.error('Error:', error);
        showErrors(['An error occurred while updating the category'], 'editErrorMessage');
    }
}

// Open Delete Category Modal
async function openDeleteCategoryModal(id) {
    try {
        const response = await fetch(`/Category/GetDeleteConfirmation/${id}`);
        if (!response.ok) throw new Error('Failed to load confirmation');

        const html = await response.text();
        modalContent.innerHTML = html;
        categoryModal.show();

        // Attach form submit handler
        document.getElementById('categoryDeleteForm').addEventListener('submit', (e) => handleDeleteCategory(e, id));
    } catch (error) {
        console.error('Error:', error);
        alert('Failed to open delete confirmation');
    }
}

// Handle Delete Category Submission
async function handleDeleteCategory(event, id) {
    event.preventDefault();

    const form = event.target;
    const formData = new FormData(form);

    try {
        const response = await fetch(`/Category/DeleteModal/${id}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: formData
        });

        const result = await response.json();

        if (result.success) {
            categoryModal.hide();
            showSuccessMessage(result.message);
            setTimeout(() => window.location.reload(), 1000);
        } else {
            showErrors([result.message], 'deleteErrorMessage');
        }
    } catch (error) {
        console.error('Error:', error);
        showErrors(['An error occurred while deleting the category'], 'deleteErrorMessage');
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
