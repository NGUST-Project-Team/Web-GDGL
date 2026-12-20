"use strict";

/**
 * 取得頁面中的 Antiforgery token
 */
function getCsrfToken() {
  const meta = document.querySelector('meta[name="csrf-token"]');
  return meta ? meta.getAttribute("content") : "";
}

/**
 * 呼叫同站 API 自動帶入 Cookie 與 Antiforgery token
 */
async function apiFetch(url, options = {}) {
  const method = (options.method || "GET").toUpperCase();
  const headers = new Headers(options.headers || {});

  if (method !== "GET" && method !== "HEAD") {
    const token = getCsrfToken();
    if (token) {
      headers.set("X-CSRF-TOKEN", token);
    }
  }

  let body = options.body;
  if (body !== undefined && body !== null && !(body instanceof FormData) && typeof body !== "string") {
    headers.set("Content-Type", "application/json");
    body = JSON.stringify(body);
  }

  const response = await fetch(url, {
    ...options,
    method,
    headers,
    body,
    credentials: "same-origin",
  });

  let data = null;
  const contentType = response.headers.get("content-type") || "";
  if (contentType.includes("application/json")) {
    try {
      data = await response.json();
    } catch {
      data = null;
    }
  }

  if (!response.ok) {
    let message = (data && data.message) || "";
    if (!message && data && data.errors) {
      message = Object.values(data.errors).flat().join(" ");
    }
    if (!message) {
      message = `請求失敗 (${response.status})`;
    }
    return { ok: false, status: response.status, data, message };
  }

  return { ok: true, status: response.status, data, message: (data && data.message) || "" };
}

/**
 * 在指定元素顯示提示訊息
 */
function showAlert(el, message, type = "error") {
  if (!el) return;
  el.textContent = message || "";
  el.classList.remove("alert-error", "alert-success");
  if (message) {
    el.classList.add(type === "success" ? "alert-success" : "alert-error");
  }
}

window.gdgl = {
  apiFetch,
  showAlert,
};

document.addEventListener("DOMContentLoaded", () => {
  const logoutBtn = document.getElementById("logout-btn");
  if (logoutBtn) {
    logoutBtn.addEventListener("click", async () => {
      logoutBtn.disabled = true;
      const res = await apiFetch("/api/v1/logout", { method: "POST" });
      if (res.ok || res.status === 401) {
        window.location.href = "/login";
        return;
      }
      logoutBtn.disabled = false;
      alert(res.message || "登出失敗");
    });
  }
});
