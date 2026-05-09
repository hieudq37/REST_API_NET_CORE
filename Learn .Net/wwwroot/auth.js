const publicPages = ["/Auth", "/Auth/Login", "/Auth/Register"];

// chặn trang
(() => {
    const path = location.pathname;
    if (!localStorage.getItem("refreshToken") && !publicPages.includes(path)) {
        location.href = "/Auth";
    }
})();

// check hết hạn
const isExpired = token => {
    if (!token) return true;
    try {
        const payload = JSON.parse(atob(token.split(".")[1]));
        const exp = payload.exp;
        return exp * 1000 - Date.now() < 10000;
    } catch {
        return true;
    }
};

// refresh token
let refreshing = null;

async function refreshToken() {
    if (refreshing) return refreshing;

    const refresh = localStorage.getItem("refreshToken");
    // k có refresh thì logout
    if (!refresh) return logout();

    refreshing = $.ajax({
        url: "/api/auth/refresh-token",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify({ refreshToken: refresh })
    }).then(res => {
        localStorage.setItem("accessToken", res.accessToken);
        localStorage.setItem("refreshToken", res.refreshToken);
        refreshing = null;
        return res.accessToken;
    }).catch(() => {
        logout();
    });

    return refreshing;
}

// logout
function logout() {
    localStorage.clear();
    location.href = "/Auth";
}

// api chính
async function apiAjax(options) {
    try {
        let token = localStorage.getItem("accessToken");

        if (isExpired(token)) {
            token = await refreshToken();
        }

        return $.ajax({
            ...options,
            headers: {
                ...(options.headers || {}),
                Authorization: "Bearer " + token
            }
        }).catch(async xhr => {
            if (xhr.status === 401) {
                token = await refreshToken();
                return $.ajax({
                    ...options,
                    headers: { Authorization: "Bearer " + token }
                });
            }
            throw xhr;
        });

    } catch (err) {
        options.error && options.error(err);
    }
}