function PrintReport(Title,ControleID,) {
    if ($(`#${ControleID}`).html().trim() === '' || $(`#${ControleID}`).html().indexOf('Report will show here') > -1) {
        alert('Please generate the report first by clicking the "View" button.');
        return;
    }

    var printContents = $(`#${ControleID}`).html();
    var printWindow = window.open('', '_blank', 'width=1500,height=1000');

    printWindow.document.write(`
            <!DOCTYPE html>
            <html>
            <head>
                <title>${Title}</title>
                <style>
                    body {
                        font-family: Arial, sans-serif;
                        margin: 20px;
                    }
                    table {
                        width: 100%;
                        border-collapse: collapse;
                        border: 2px solid black;
                        text-align: center;
                    }
                    th, td {
                        border: 1px solid black !important;
                        padding: 5px;
                        print-color-adjust: exact;
                    }

                    @@media print {
                        body { margin: 0; }
                        table, th, td {
                            border: 1px solid black !important;
                            print-color-adjust: exact;
                        }
                    }
                </style>
            </head>
            <body>
                ${printContents}
            </body>
            </html>
        `);

    printWindow.document.close();
    printWindow.onload = function () {
        printWindow.focus();
        printWindow.print();
        printWindow.close();
    };
}
 
function BindDropdowen(url, method, dropdownID, textField, valueField, placeholder) {
    const dropdown = $(`#${dropdownID}`);

    dropdown.empty();  

    if (placeholder) {
        dropdown.append(`<option value="">${placeholder}</option>`);
    }

    fetch(url, {
        method: method || "GET",
        headers: { "Content-Type": "application/json" }
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Network response was not ok");
            }
            return response.json();
        })
        .then(data => {
            let options = ``;

            data.forEach(item => {
                options += `<option value="${item[valueField]||''}">${item[textField]||''}</option>`;
            });

            dropdown.append(options);
            dropdown.select2();
        })
        .catch(error => {
            console.error("Error loading dropdown:", error);
        });
}

