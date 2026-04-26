// Base URL of the Messages API (same project)
const apiBaseUrl = "/api/messages";

// Reset Button Click Event Handler
function OnResetButtonClick() {
    // Clear chosen username label
    document.getElementById("username-choice").textContent = "";
    // Clear username input
    $("#username").val("");

    // Toggle views
    $("#reset-data").hide();
    $("#choose-data").show();
    $("#message-input").hide();
}

// Choose Button Click Event Handler
function OnChooseButtonClick() {
    const username = $("#username").val().trim();

    // Micro-validation: username must not be empty
    if (!username) {
        alert("Username cannot be empty.");
        return;
    }

    // Set chosen username label
    document.getElementById("username-choice").textContent = username;

    // Toggle views
    $("#reset-data").show();
    $("#choose-data").hide();
    $("#message-input").show();
}

// Send Button Click Event Handler
function OnSendButtonClick() {
    const username = $("#username-choice").text().trim();
    const message = $("#message").val().trim();

    // Micro-validation: must choose username first
    if (!username) {
        alert("You must choose a username before sending messages.");
        return;
    }

    // Micro-validation: message cannot be empty
    if (!message) {
        alert("Message cannot be empty.");
        return;
    }

    $.ajax({
        url: apiBaseUrl + "/create",
        method: "POST",
        contentType: "application/json",
        data: JSON.stringify({
            content: message,
            user: username
        }),
        success: function (createdMessage) {
            // Clear the input box
            $("#message").val("");

            // Reload messages so the new one appears
            loadMessages();
        },
        error: function (error) {
            console.log("Error sending message:", error);
        }
    });
}

// Render messages in the #messages div
function displayMessages(messages) {
    const $messagesContainer = $("#messages");
    $messagesContainer.empty();

    messages.forEach(function (m) {
        const $div = $('<div class="message d-flex justify-content-start"></div>');
        $div.html("<strong>" + m.user + "</strong>: " + m.content);
        $messagesContainer.append($div);
    });

    // Scroll to bottom so latest message is visible
    $messagesContainer.scrollTop($messagesContainer.prop("scrollHeight"));
}

// Load messages from the API
function loadMessages() {
    $.ajax({
        url: apiBaseUrl + "/all",
        method: "GET",
        success: function (data) {
            displayMessages(data);
        },
        error: function (error) {
            console.log("Error loading messages:", error);
        }
    });
}

// Periodically refresh messages every 2 seconds
setInterval(function () {
    loadMessages();
}, 2000); // 2000 milliseconds = 2 seconds

// When Document is Loaded
$(document).ready(function () {
    // Initial UI state
    $("#reset-data").hide();
    $("#message-input").hide();
    $("#choose-data").show();

    // Initial load of existing messages
    loadMessages();
});
