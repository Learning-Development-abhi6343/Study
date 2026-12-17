const productDataTable = new DataTable('#tblData', {
    ajax: '/admin/product/getall',
    columns: [
        // { data: 'title', 'width': '15%' }, 
        { data: 'title', 'width': '25%' },
        { data: 'isbn', 'width': '15%' },
        {
            data: 'price', 'width': '5%',
            'render': function (data) {
                return '$' + data.toFixed(2);
            }
        },
        { data: 'author', 'width': '15%' },
        {
            data: 'category.name', 'width': '10%',
            'render': function (data) {
                return '<span class="badge bg-secondary">' + data + '</span>';
            }
        },
        {
            data: 'id', 'width': '25%',
            'render': function (data) {
                return `<div class="d-flex gap-2 justify-content-end">
                            <a href="/admin/product/upsert?id=${data}" class="btn btn-sm btn-outline-success">
                                <i class="bi bi-pencil-square"></i> Edit
                            </a>
                            <a onclick="Delete('/admin/product/delete/${data}')" class="btn btn-sm btn-outline-danger">
                                <i class="bi bi-trash"></i> Delete
                            </a>
                        </div > `;
            }
        },
        { defaultContent: '' },
    ]
});

function Delete(url) {
    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            const token = $('input[name="__RequestVerificationToken"]').val();

            $.ajax({
                url: url,
                type: 'DELETE',
                headers: {
                    RequestVerificationToken: token
                },
                success: function (response) {
                    if (!response.success) {
                        Swal.fire({
                            title: "Could not delete",
                            text: response.message,
                            icon: "error"
                        });
                        return;
                    }

                    Swal.fire({
                        title: "Deleted!",
                        text: response.message,
                        icon: "success"
                    });
                    productDataTable.ajax.reload(); // Reload the DataTable without resetting the pagination
                    // $('#tblData').DataTable().ajax.reload(null, false);
                },
                error: function (xhr) {
                    Swal.fire({
                        title: "Delete failed",
                        text: xhr.status === 400
                            ? "The request verification token was missing or invalid. Refresh the page and try again."
                            : "The server could not delete this product.",
                        icon: "error"
                    });
                }
            });
        }
    });
}
