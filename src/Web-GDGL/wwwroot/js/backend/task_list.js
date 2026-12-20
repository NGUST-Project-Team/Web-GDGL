"use strict";

document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById("create-task-form");
  const alertEl = document.getElementById("create-task-alert");
  const submitBtn = document.getElementById("create-task-submit");

  if (!form) return;

  form.addEventListener("submit", async (e) => {
    e.preventDefault();
    window.gdgl.showAlert(alertEl, "");

    const title = document.getElementById("task-title").value.trim();
    const description = document.getElementById("task-description").value;

    submitBtn.disabled = true;
    try {
      const res = await window.gdgl.apiFetch("/api/v1/task", {
        method: "POST",
        body: { title, description },
      });

      if (res.ok) {
        window.location.reload();
        return;
      }

      window.gdgl.showAlert(alertEl, res.message || "建立任務失敗", "error");
    } finally {
      submitBtn.disabled = false;
    }
  });
});
