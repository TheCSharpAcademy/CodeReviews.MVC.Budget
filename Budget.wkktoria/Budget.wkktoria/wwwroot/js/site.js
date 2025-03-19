$(function () {
    function bindModalShow(buttonSelector, placeholderId, modalId) {
        $(document).on('click', buttonSelector, function () {
            const url = $(this).data('url');
            $.get(url, function (data) {
                $(placeholderId).html(data);
                $(modalId).modal('show');
            })
        })
    }

    function bindModalSave(elements) {
        const {placeholderId, dataSaveSelector, modalId, containerElementId} = elements;

        $(placeholderId).on('click', dataSaveSelector, function (event) {
            event.preventDefault();

            const form = $(this).closest('.modal').find('form');
            const actionUrl = form.attr('action');
            const dataToSend = form.serialize();

            $.post(actionUrl, dataToSend).done(function (data) {
                const newBody = $(`${modalId}Body`, data);
                $(placeholderId).find(`${modalId}Body`).replaceWith(newBody);

                const isValid = newBody.find('[name="isValid"]').val() === 'True';
                if (isValid) {
                    const containerElement = $(containerElementId);
                    const containerUrl = containerElement.data('url');

                    $.get(containerUrl, function (newContainer) {
                        containerElement.replaceWith(newContainer);
                    })

                    $(modalId).modal('hide');
                }
            })
        })
    }

    bindModalShow('button[data-toggle="transaction-create-modal"]',
        '#transactionCreateModalPlaceholder', '#transactionCreateModal');
    bindModalShow('button[data-toggle="transaction-details-modal"]',
        '#transactionDetailsModalPlaceholder', '#transactionDetailsModal');
    bindModalShow('button[data-toggle="transaction-edit-modal"]',
        '#transactionEditModalPlaceholder', '#transactionEditModal');
    bindModalShow('button[data-toggle="transaction-delete-modal"]',
        '#transactionDeleteModalPlaceholder', '#transactionDeleteModal');

    bindModalShow('button[data-toggle="category-create-modal"]',
        '#categoryCreateModalPlaceholder', '#categoryCreateModal');
    bindModalShow('button[data-toggle="category-edit-modal"]',
        '#categoryEditModalPlaceholder', '#categoryEditModal');
    bindModalShow('button[data-toggle="category-delete-modal"]',
        '#categoryDeleteModalPlaceholder', '#categoryDeleteModal');

    bindModalSave({
        placeholderId: '#transactionCreateModalPlaceholder',
        dataSaveSelector: '[data-save="transaction-create-modal"]',
        modalId: '#transactionCreateModal',
        containerElementId: '#transactionsContainer',
    });
    bindModalSave({
        placeholderId: '#transactionEditModalPlaceholder',
        dataSaveSelector: '[data-save="transaction-edit-modal"]',
        modalId: '#transactionEditModal',
        containerElementId: '#transactionsContainer',
    });

    bindModalSave({
        placeholderId: '#categoryCreateModalPlaceholder',
        dataSaveSelector: '[data-save="category-create-modal"]',
        modalId: '#categoryCreateModal',
        containerElementId: '#categoriesTable',
    });
    bindModalSave({
        placeholderId: '#categoryEditModalPlaceholder',
        dataSaveSelector: '[data-save="category-edit-modal"]',
        modalId: '#categoryEditModal',
        containerElementId: '#categoriesTable',
    });
});