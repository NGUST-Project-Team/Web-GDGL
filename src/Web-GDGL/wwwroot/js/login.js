"use strict";

document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById("login-form");
  const alertEl = document.getElementById("login-alert");
  const submitBtn = document.getElementById("login-submit");

  if (!form) return;

  form.addEventListener("submit", async (e) => {
    e.preventDefault();
    window.gdgl.showAlert(alertEl, "");

    const userName = document.getElementById("login-username").value.trim();
    const password = document.getElementById("login-password").value;

    submitBtn.disabled = true;
    try {
      const res = await window.gdgl.apiFetch("/api/v1/login", {
        method: "POST",
        body: { userName, password },
      });

      if (res.ok) {
        window.location.href = "/backend/task_list";
        return;
      }

      window.gdgl.showAlert(alertEl, res.message || "登入失敗", "error");
    } finally {
      submitBtn.disabled = false;
    }
  });
});
