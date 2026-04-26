let currentUser = null;

// UI elements
const currentUserDiv = document.getElementById("current-user");
const btnLogout = document.getElementById("btn-logout");
const messagesList = document.getElementById("messages-list");

// ---------------------- REGISTER ----------------------
document.getElementById("btn-register").addEventListener("click", async () => {
    const userName = document.getElementById("reg-username").value.trim();
    const password = document.getElementById("reg-password").value.trim();
    const picture = document.getElementById("reg-picture").value.trim();

    if (!userName || !password) {
        alert("Username and password are required.");
        return;
    }

    const response = await fetch("/api/users/register", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ userName, password, profilePictureUrl: picture })
    });

    if (!response.ok) {
        const error = await response.text();
        alert("Register failed: " + error);
        return;
    }

    const user = await response.json();
    setCurrentUser(user);
});

// ---------------------- LOGIN ----------------------
document.getElementById("btn-login").addEventListener("click", async () => {
    const userName = document.getElementById("login-username").value.trim();
    const password = document.getElementById("login-password").value.trim();

    if (!userName || !password) {
        alert("Username and password are required.");
        return;
    }

    const response = await fetch("/api/users/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ userName, password })
    });

    if (!response.ok) {
        const error = await response.text();
        alert("Login failed: " + error);
        return;
    }

    const user = await response.json();
    setCurrentUser(user);
});

// ---------------------- LOGOUT ----------------------
btnLogout.addEventListener("click", () => {
    currentUser = null;
    currentUserDiv.style.display = "none";
    currentUserDiv.innerHTML = "";
    btnLogout.style.display = "none";
});

// ---------------------- SEND MESSAGE ----------------------
document.getElementById("btn-send").addEventListener("click", async () => {
    const contentEl = document.getElementById("message-content");
    const content = contentEl.value.trim();

    if (!currentUser) {
        alert("You must log in / register a user first.");
        return;
    }

    if (!content) {
        alert("Message cannot be empty.");
        return;
    }

    const response = await fetch("/api/messages/create", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ content, userId: currentUser.id })
    });

    if (!response.ok) {
        const error = await response.text();
        alert("Send failed: " + error);
        return;
    }

    contentEl.value = "";
    await loadMessages();
});

// ---------------------- SET CURRENT USER ----------------------
function setCurrentUser(user) {
    currentUser = user;

    const initials = user.userName
        .split(" ")
        .map(x => x[0])
        .join("")
        .toUpperCase()
        .slice(0, 2);

    currentUserDiv.style.display = "flex";
    currentUserDiv.innerHTML = `
        <div class="current-user-info">
            <div class="current-user-avatar">
                ${user.profilePictureUrl
            ? `<img src="${user.profilePictureUrl}" alt="${user.userName}">`
            : initials}
            </div>
            <p><strong>${user.userName}</strong></p>
        </div>
    `;

    btnLogout.style.display = "inline-block";
}

// ---------------------- LOAD MESSAGES ----------------------
async function loadMessages() {
    const response = await fetch("/api/messages/all");
    if (!response.ok) {
        console.error("Failed to load messages.");
        return;
    }

    const messages = await response.json();
    messagesList.innerHTML = "";

    messages.forEach(m => {
        const li = document.createElement("li");
        li.classList.add("message-item");

        const initials = (m.userName || "?")
            .split(" ")
            .map(x => x[0])
            .join("")
            .toUpperCase()
            .slice(0, 2);

        li.innerHTML = `
            <div class="message-avatar">
                ${m.userProfilePictureUrl
                ? `<img src="${m.userProfilePictureUrl}" alt="${m.userName}">`
                : initials}
            </div>

            <div class="message-bubble">
                <div class="message-header">
                    <span class="message-username">${m.userName}</span>
                    <span class="message-time">${new Date(m.createdOn).toLocaleTimeString()}</span>
                </div>
                <div class="message-content">${m.content}</div>
            </div>
        `;

        messagesList.appendChild(li);
    });

    // Auto-scroll to bottom
    const scrollBox = messagesList.parentElement;
    scrollBox.scrollTop = scrollBox.scrollHeight;
}

// ---------------------- INITIAL LOAD ----------------------
loadMessages();
setInterval(loadMessages, 3000);
