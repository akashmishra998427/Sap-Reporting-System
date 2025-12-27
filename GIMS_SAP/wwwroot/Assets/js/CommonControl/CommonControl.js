
function SignOut() {
    localStorage.removeItem('authToken');
    sessionStorage.removeItem('UserName');
    sessionStorage.removeItem('UserRole');
    window.location.href="/Admin/Login"
}
function AlertSwal(res, icons) {
    Swal.fire({
        icon: icons,
        title: res,
    });
}
function GetCurrentMonthFirstdateAndLastdate(fromdate,todate) {
	var now = new Date();
	var year = now.getFullYear();
	var month = now.getMonth();
	var firstDay = new Date(year, month, 1);
	var lastDay = new Date(year, month + 1, 0);
	function formatDate(date) {
		var y = date.getFullYear();
		var m = (date.getMonth() + 1).toString().padStart(2, '0');
		var d = date.getDate().toString().padStart(2, '0');
		return `${y}-${m}-${d}`;
	}
	$('#' + fromdate).val(formatDate(firstDay));
	$('#' + todate).val(formatDate(lastDay));
}

function fetchAndRenderTable(apiUrl, payload, sectionId) {
    $.ajax({
        url: apiUrl,
        method: "POST",
        contentType: "application/json",
        data: JSON.stringify(payload),
        success: function (response) {
            $('#' + sectionId).empty();

            if (!Array.isArray(response) || response.length === 0) {
                $('#' + sectionId).html('<p>No data found.</p>');
                return;
            }

            var tableId = sectionId + "_table";
            var tableHtml = '<table id="' + tableId + '" class="display"><thead><tr>';

            var headers = Object.keys(response[0]);
            headers.forEach(function (header) {
                tableHtml += '<th>' + header + '</th>';
            });
            tableHtml += '</tr></thead><tbody>';

            response.forEach(function (row) {
                tableHtml += '<tr>';
                headers.forEach(function (header) {
                    tableHtml += '<td>' + (row[header] ?? '') + '</td>';
                });
                tableHtml += '</tr>';
            });

            tableHtml += '</tbody></table>';

            $('#' + sectionId).html(tableHtml);
            $('#' + tableId).DataTable();
        },
        error: function (xhr, status, error) {
            console.error("Error fetching data:", error);
            $('#' + sectionId).html('<p style="color:red;">Error loading data</p>');
        }
    });
}
