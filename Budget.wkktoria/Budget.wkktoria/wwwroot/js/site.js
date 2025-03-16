$(function () {
    const transactionCreatePlaceholderElement = $('#transactionCreateModalPlaceholder');
    $('button[data-toggle="transaction-create-modal"]').click(function () {
        let url = $(this).data('url');
        $.get(url, function (data) {
            transactionCreatePlaceholderElement.html(data);
            transactionCreatePlaceholderElement.find('.modal').modal('show');
        })
    })

    transactionCreatePlaceholderElement.on('click', '[data-save="transaction-create-modal"]', function (event) {
        event.preventDefault();

        const form = $(this).parents('.modal').find('form');
        const actionUrl = form.attr('action');
        const dataToSend = form.serialize();

        $.post(actionUrl, dataToSend).done(function (data) {
            const newBody = $('#transactionCreateModalBody', data)
            transactionCreatePlaceholderElement.find('#transactionCreateModalBody').replaceWith(newBody);

            const isValid = newBody.find('[name="isValid"]').val() === 'True';
            if (isValid) {
                const transactionsTableElement = $('#transactionsTable');
                const transactionsTableUrl = transactionsTableElement.data('url')

                $.get(transactionsTableUrl, function (table) {
                    transactionsTableElement.replaceWith(table)
                    attachEventHandlers();
                })

                transactionCreatePlaceholderElement.find('.modal').modal('hide');
            }
        })
    })
})

$(function () {
    const categoryCreatePlaceholderElement = $('#categoryCreateModalPlaceholder');
    $('button[data-toggle="category-create-modal"]').click(function () {
        let url = $(this).data('url');
        $.get(url, function (data) {
            categoryCreatePlaceholderElement.html(data);
            categoryCreatePlaceholderElement.find('.modal').modal('show');
        })
    })

    categoryCreatePlaceholderElement.on('click', '[data-save="category-create-modal"]', function (event) {
        event.preventDefault();

        const form = $(this).parents('.modal').find('form');
        const actionUrl = form.attr('action');
        const dataToSend = form.serialize();

        $.post(actionUrl, dataToSend).done(function (data) {
            const newBody = $('#categoryCreateModalBody', data)
            categoryCreatePlaceholderElement.find('#categoryCreateModalBody').replaceWith(newBody);

            const isValid = newBody.find('[name="isValid"]').val() === 'True';
            if (isValid) {
                const categoriesTableElement = $('#categoriesTable');
                const categoriesTableUrl = categoriesTableElement.data('url')

                $.get(categoriesTableUrl, function (table) {
                    categoriesTableElement.replaceWith(table)
                    attachEventHandlers();
                })

                categoryCreatePlaceholderElement.find('.modal').modal('hide');
            }
        })
    })
})

function attachEventHandlers() {
    $('button[data-toggle="transaction-details-modal"]').click(function () {
        let url = $(this).data('url');
        $.get(url, function (data) {
            const transactionDetailsPlaceholderElement = $('#transactionDetailsModalPlaceholder');
            transactionDetailsPlaceholderElement.html(data);
            transactionDetailsPlaceholderElement.find('.modal').modal('show');
        })
    })

    $('button[data-toggle="transaction-delete-modal"]').click(function () {
        const url = $(this).data('url')
        $.get(url, function (data) {
            const transactionDeletePlaceholderElement = $('#transactionDeleteModalPlaceholder');
            transactionDeletePlaceholderElement.html(data);
            transactionDeletePlaceholderElement.find('.modal').modal('show');
        })
    })

    $('button[data-toggle="category-delete-modal"]').click(function () {
        const url = $(this).data('url');
        $.get(url, function (data) {
            const categoryDeletePlaceholderElement = $('#categoryDeleteModalPlaceholder');
            categoryDeletePlaceholderElement.html(data);
            categoryDeletePlaceholderElement.find('.modal').modal('show');
        })
    })
}

attachEventHandlers();