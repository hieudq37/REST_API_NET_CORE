const accessToken = localStorage.getItem("accessToken");

if (accessToken) {

    // tạo vùng chứa notification
    let toastContainer = document.getElementById("toastContainer");

    if (!toastContainer) {

        toastContainer = document.createElement("div");

        toastContainer.id = "toastContainer";

        toastContainer.className =
            "toast-container position-fixed top-0 end-0 p-3";

        toastContainer.style.zIndex = "9999";

        document.body.appendChild(toastContainer);
    }

    // kết nối signalR
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/taskNotificationHub", {
            accessTokenFactory: () => localStorage.getItem("accessToken")
        })
        .withAutomaticReconnect()
        .build();

    // nhận notification
    connection.on("ReceiveDeadline", function (task) {

        const toastHtml = `
            <div class="toast border-0 shadow-lg mb-3"
                 role="alert"
                 style="
                    width:380px;
                    border-radius:16px;
                    overflow:hidden;
                    background:#ffffff;
                 ">

                <div style="
                        height:6px;
                        background:linear-gradient(90deg,#ff9800,#ff5722);
                    ">
                </div>

                <div class="d-flex">

                    <div class="toast-body p-4">

                        <div class="d-flex align-items-center mb-2">

                            <div style="
                                width:42px;
                                height:42px;
                                border-radius:50%;
                                background:#fff3e0;
                                display:flex;
                                align-items:center;
                                justify-content:center;
                                font-size:20px;
                                margin-right:12px;
                            ">
                                ⏰
                            </div>

                            <div>
                                <div style="
                                    font-weight:700;
                                    font-size:16px;
                                    color:#222;
                                ">
                                    Task sắp đến hạn
                                </div>

                                <div style="
                                    font-size:13px;
                                    color:#888;
                                ">
                                    Deadline Notification
                                </div>
                            </div>

                        </div>

                        <div style="
                            font-size:15px;
                            font-weight:600;
                            color:#333;
                            margin-bottom:8px;
                        ">
                            ${task.title}
                        </div>

                        <div style="
                            font-size:13px;
                            color:#777;
                        ">
                            ${new Date(task.dueDate).toLocaleString()}
                        </div>

                    </div>

                    <button type="button"
                            class="btn-close me-3 mt-3"
                            data-bs-dismiss="toast">
                    </button>

                </div>
            </div>
        `;

        const wrapper = document.createElement("div");

        wrapper.innerHTML = toastHtml;

        const toastElement = wrapper.firstElementChild;

        toastContainer.appendChild(toastElement);

        const toast = new bootstrap.Toast(toastElement, {
            autohide: false
        });

        toast.show();

        toastElement.addEventListener("hidden.bs.toast", () => {
            toastElement.remove();
        });
    });

    // start signalR
    connection.start()
        .then(() => console.log("SignalR connected"))
        .catch(err => console.error("SignalR error:", err));
}