$(document).ready(function () {
    console.log("Contact.js loaded");

    // Load table on page start
    refreshTable();

    // SAVE button
    $("#btnSave").click(function () {
        saveContact();
    });

    // CLEAR button
    $("#btnClear").click(function () {
        clearForm();
    });

    // DELETE inside modal
    $("#btnModalDelete").click(function () {
        var id = $("#ContactID").val();
        var last = $("#LastUpdated").val();
        if (id && last) {
            deleteContact(id, last);
        }
        $("#editModal").modal("hide");
    });

    // EDIT inside modal (just closes modal, data already filled)
    $("#btnEdit").click(function () {
        $("#editModal").modal("hide");
    });
});


// ======================= URL Helper =======================
function getUrl(id) {
    return $("#" + id).val();
}


// ======================= Validation =======================
function validateForm() {
    var ok = true;

    $("#errName").text("");
    $("#errMobile").text("");
    $("#errCountry").text("");
    $("#errEmail").text("");

    var name = $("#Name").val().trim();
    var mobile = $("#Mobile").val().trim();
    var country = $("#CountryID").val();
    var email = $("#Email").val().trim();

    if (!name) {
        $("#errName").text("Name is required");
        ok = false;
    } else if (name.length > 100) {
        $("#errName").text("Name must be < 100 characters");
        ok = false;
    }

    if (!mobile) {
        $("#errMobile").text("Mobile number is required");
        ok = false;
    }

    if (!country) {
        $("#errCountry").text("Please select a country");
        ok = false;
    }

    if (email) {
        var emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!emailPattern.test(email)) {
            $("#errEmail").text("Invalid email format");
            ok = false;
        }
    }

    if (!ok) {
        showMessage("Please correct the highlighted fields.");
    }

    return ok;
}


// ======================= Clear Form =======================
function clearForm() {
    $("#ContactID").val("");
    $("#LastUpdated").val("");

    $("#Name").val("");
    $("#Address").val("");
    $("#Tel").val("");
    $("#Mobile").val("");
    $("#Email").val("");
    $("#CountryID").val("");
    $("#Status").val("Active");

    $("#errName").text("");
    $("#errMobile").text("");
    $("#errCountry").text("");
    $("#errEmail").text("");
}


// ======================= Double-click → Modal =======================
function openModal(id) {
    $.ajax({
        url: getUrl("urlGetContact"),
        type: "GET",
        data: { id: id },
        success: function (c) {
            $("#modalText").text("What do you want to do with: " + c.Name);
            fillForm(c);
            $("#editModal").modal("show");
        },
        error: function (xhr) {
            console.error("GetContact failed:", xhr.status, xhr.statusText);
        }
    });
}


// ======================= Fill Form =======================
function fillForm(c) {
    $("#ContactID").val(c.ContactID);
    $("#LastUpdated").val(c.LastUpdated);

    $("#Name").val(c.Name);
    $("#Address").val(c.Address);
    $("#Tel").val(c.Tel);
    $("#Mobile").val(c.Mobile);
    $("#Email").val(c.Email);
    $("#CountryID").val(c.CountryID);
    $("#Status").val(c.Status);
}


// ======================= Save Contact =======================
function saveContact() {

    if (!validateForm()) return;

    var formData = {
        ContactID: $("#ContactID").val(),
        Name: $("#Name").val(),
        Address: $("#Address").val(),
        Tel: $("#Tel").val(),
        Mobile: $("#Mobile").val(),
        Email: $("#Email").val(),
        CountryID: $("#CountryID").val(),
        Status: $("#Status").val(),
        LastUpdated: $("#LastUpdated").val()
    };

    $.ajax({
        url: getUrl("urlSave"),
        type: "POST",
        data: formData,
        success: function (res) {

            if (res.duplicate) {
                showMessage("A contact with this name already exists.");
                return;
            }

            if (res.conflict) {
                showMessage("Record modified in another tab.");
                refreshTable();
                clearForm();
                return;
            }

            if (res.success) {
                showMessage("Saved successfully.");
                refreshTable();   // instantly update table
                clearForm();
            }
        },
        error: function (xhr) {
            console.error("SaveContact failed:", xhr.status, xhr.statusText);
        }
    });
}


// ======================= Delete Contact =======================
function deleteContact(id, lastUpdated) {

    $.ajax({
        url: getUrl("urlDelete"),
        type: "POST",
        data: { id: id, lastUpdated: lastUpdated },
        success: function (res) {

            if (res.conflict) {
                showMessage("Record changed in another tab.");
                refreshTable();
                return;
            }

            if (res.success) {
                showMessage("Deleted successfully.");
                refreshTable();
                clearForm();
            }
        },
        error: function (xhr) {
            console.error("DeleteContact failed:", xhr.status, xhr.statusText);
        }
    });
}


// ======================= Refresh Table =======================
function refreshTable() {

    let url = getUrl("urlLoadContacts");
    console.log("Calling LoadContacts → " + url);

    $.ajax({
        url: url,
        type: "GET",
        success: function (list) {

            let tbody = $("#contactTable tbody");
            tbody.empty();

            $.each(list, function (i, c) {
                let row =
                    `<tr ondblclick="openModal(${c.ContactID})">
                        <td>${c.Name}</td>
                        <td>${c.Mobile}</td>
                        <td>${c.Email}</td>
                        <td>${c.CountryName}</td>
                        <td>${c.Status}</td>
                    </tr>`;

                tbody.append(row);
            });
        },
        error: function (xhr) {
            console.error("LoadContacts FAILED: " + xhr.status + " → " + xhr.responseText);
            alert("LoadContacts failed. Check console for details.");
        }
    });
}



// ======================= Message Bar =======================
function showMessage(text) {
    $("#messageArea").text(text).fadeIn();
    setTimeout(function () {
        $("#messageArea").fadeOut();
    }, 2000);
}
