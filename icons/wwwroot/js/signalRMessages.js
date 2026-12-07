document.addEventListener("DOMContentLoaded", () => {
    const messagesContainer = document.querySelector(".messages-messages");
    const form = document.querySelector(".messages-form");

    if (!messagesContainer || !form) return;

    const currentUserId = messagesContainer.dataset.currentUserId;
    const receiverId = messagesContainer.dataset.receiverId;
    const contentInput = form.querySelector('input[name="Content"]');

    messagesContainer.scrollTop = messagesContainer.scrollHeight;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveMessage", (msg) => {
        const isCurrentChat =
            (msg.senderId === currentUserId && msg.receiverId === receiverId) ||
            (msg.senderId === receiverId && msg.receiverId === currentUserId);

        if (!isCurrentChat) return;

        const isSender = msg.senderId === currentUserId;

        const rowDiv = document.createElement("div");
        rowDiv.className = "message-container row";

        const picColDiv = document.createElement("div");
        picColDiv.className = "col-1 p-0 me-3 ms-3 d-flex justify-content-center align-items-center";

        const img = document.createElement("img");
        img.src = msg.profilePic || "";
        img.className = "img-fluid message-user-pic rounded-circle";
        picColDiv.appendChild(img);

        const textColDiv = document.createElement("div");
        textColDiv.className = isSender ? "message-sender col-9" : "message-receiver col-9";

        const p = document.createElement("p");
        p.className = "py-1 mb-0";
        p.textContent = msg.content;
        textColDiv.appendChild(p);

        rowDiv.appendChild(picColDiv);
        rowDiv.appendChild(textColDiv);

        messagesContainer.appendChild(rowDiv);
        messagesContainer.scrollTop = messagesContainer.scrollHeight;
    });

    connection.start().catch(err => console.error("SignalR грешка:", err));

    form.addEventListener("submit", async (e) => {
        e.preventDefault();

        if (window.jQuery && !$(form).valid()) {
            return;
        }

        const content = contentInput.value.trim();
        if (!content) return;

        try {
            await connection.invoke("SendMessage", receiverId, content);
            contentInput.value = "";
        } catch (err) {
            console.error("Грешка при изпращане на съобщението:", err);
        }
    });
});