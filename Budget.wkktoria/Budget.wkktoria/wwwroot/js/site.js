$(function () {
    $(document).on('click', 'button[data-toggle="transaction-create-modal"]', function () {
        const url = $(this).data('url');
        $.get(url, function (data) {
            $('#transactionCreateModalPlaceholder').html(data);
            $('#transactionCreateModal').modal('show');
        });
    });

    $(document).on('click', 'button[data-toggle="transaction-details-modal"]', function () {
        const url = $(this).data('url');
        $.get(url, function (data) {
            $('#transactionDetailsModalPlaceholder').html(data);
            $('#transactionDetailsModal').modal('show');
        });
    });

    $(document).on('click', 'button[data-toggle="transaction-edit-modal"]', function () {
        const url = $(this).data('url');
        $.get(url, function (data) {
            $('#transactionEditModalPlaceholder').html(data);
            $('#transactionEditModal').modal('show');
        });
    });

    $(document).on('click', 'button[data-toggle="transaction-delete-modal"]', function () {
        const url = $(this).data('url');
        $.get(url, function (data) {
            $('#transactionDeleteModalPlaceholder').html(data);
            $('#transactionDeleteModal').modal('show');
        });
    });

    $(document).on('click', 'button[data-toggle="category-create-modal"]', function () {
        const url = $(this).data('url');
        $.get(url, function (data) {
            $('#categoryCreateModalPlaceholder').html(data);
            $('#categoryCreateModal').modal('show');
        });
    });

    $(document).on('click', 'button[data-toggle="category-edit-modal"]', function () {
        const url = $(this).data('url');
        $.get(url, function (data) {
            $('#categoryEditModalPlaceholder').html(data);
            $('#categoryEditModal').modal('show');
        });
    });

    $(document).on('click', 'button[data-toggle="category-delete-modal"]', function () {
        const url = $(this).data('url');
        $.get(url, function (data) {
            $('#categoryDeleteModalPlaceholder').html(data);
            $('#categoryDeleteModal').modal('show');
        });
    });

    $('#transactionCreateModalPlaceholder').on('click', '[data-save="transaction-create-modal"]', function (event) {
        event.preventDefault();

        const form = $(this).closest('.modal').find('form');
        const actionUrl = form.attr('action');
        const dataToSend = form.serialize();

        $.post(actionUrl, dataToSend).done(function (data) {
            const newBody = $('#transactionCreateModalBody', data);
            $('#transactionCreateModalPlaceholder').find('#transactionCreateModalBody').replaceWith(newBody);

            const isValid = newBody.find('[name="isValid"]').val() === 'True';
            if (isValid) {
                const transactionsContainerElement = $('#transactionsContainer');
                const transactionsContainerUrl = transactionsContainerElement.data('url');

                $.get(transactionsContainerUrl, function (table) {
                    transactionsContainerElement.replaceWith(table);
                });

                $('#transactionCreateModal').modal('hide');
            }
        });
    });

    $('#transactionEditModalPlaceholder').on('click', '[data-save="transaction-edit-modal"]', function (event) {
        event.preventDefault();

        const form = $(this).closest('.modal').find('form');
        const actionUrl = form.attr('action');
        const dataToSend = form.serialize();

        $.post(actionUrl, dataToSend).done(function (data) {
            const newBody = $('#transactionEditModalBody', data);
            $('#transactionEditModalPlaceholder').find('#transactionEditModalBody').replaceWith(newBody);

            const isValid = newBody.find('[name="isValid"]').val() === 'True';
            if (isValid) {
                const transactionsTableElement = $('#transactionsTable');
                const transactionsTableUrl = transactionsTableElement.data('url');

                $.get(transactionsTableUrl, function (table) {
                    transactionsTableElement.replaceWith(table);
                });

                $('#transactionEditModal').modal('hide');
            }
        });
    });

    $('#categoryCreateModalPlaceholder').on('click', '[data-save="category-create-modal"]', function (event) {
        event.preventDefault();

        const form = $(this).closest('.modal').find('form');
        const actionUrl = form.attr('action');
        const dataToSend = form.serialize();

        $.post(actionUrl, dataToSend).done(function (data) {
            const newBody = $('#categoryCreateModalBody', data);
            $('#categoryCreateModalPlaceholder').find('#categoryCreateModalBody').replaceWith(newBody);

            const isValid = newBody.find('[name="isValid"]').val() === 'True';
            if (isValid) {
                const categoriesTableElement = $('#categoriesTable');
                const categoriesTableUrl = categoriesTableElement.data('url');

                $.get(categoriesTableUrl, function (table) {
                    categoriesTableElement.replaceWith(table);
                });

                $('#categoryCreateModal').modal('hide');
            }
        });
    });

    $('#categoryEditModalPlaceholder').on('click', '[data-save="category-edit-modal"]', function (event) {
        event.preventDefault();

        const form = $(this).closest('.modal').find('form');
        const actionUrl = form.attr('action');
        const dataToSend = form.serialize();

        $.post(actionUrl, dataToSend).done(function (data) {
            const newBody = $('#categoryEditModalBody', data);
            $('#categoryEditModalPlaceholder').find('#categoryEditModalBody').replaceWith(newBody);

            const isValid = newBody.find('[name="isValid"]').val() === 'True';
            if (isValid) {
                const categoriesTableElement = $('#categoriesTable');
                const categoriesTableUrl = categoriesTableElement.data('url');

                $.get(categoriesTableUrl, function (table) {
                    categoriesTableElement.replaceWith(table);
                });

                $('#categoryEditModal').modal('hide');
            }
        });
    });
});