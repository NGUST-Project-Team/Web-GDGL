"use strict";

document.addEventListener("DOMContentLoaded", () => {
  const alertEl = document.getElementById("manage-alert");

  // 建立帳號
  const createForm = document.getElementById("create-user-form");
  if (createForm) {
    const submitBtn = document.getElementById("create-user-submit");
    createForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      window.gdgl.showAlert(alertEl, "");

      const userName = document.getElementById("new-username").value.trim();
      const password = document.getElementById("new-password").value;
      const role = document.getElementById("new-role").value;

      submitBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/manage/user", {
          method: "POST",
          body: { userName, password, role },
        });
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(alertEl, res.message || "建立帳號失敗", "error");
      } finally {
        submitBtn.disabled = false;
      }
    });
  }

  // 各成員操作
  document.querySelectorAll(".member-row").forEach((row) => {
    const userId = row.dataset.userId;
    const userName = row.dataset.username;

    // 變更權限
    const roleBtn = row.querySelector(".role-save-btn");
    const roleSelect = row.querySelector(".role-select");
    if (roleBtn && roleSelect) {
      roleBtn.addEventListener("click", async () => {
        window.gdgl.showAlert(alertEl, "");
        roleBtn.disabled = true;
        try {
          const res = await window.gdgl.apiFetch("/api/v1/manage/user/role", {
            method: "POST",
            body: { id: userId, role: roleSelect.value },
          });
          if (res.ok) {
            window.location.reload();
            return;
          }
          window.gdgl.showAlert(alertEl, res.message || "修改權限失敗", "error");
        } finally {
          roleBtn.disabled = false;
        }
      });
    }

    // 封禁或解封
    const lockBtn = row.querySelector(".lock-toggle-btn");
    if (lockBtn) {
      lockBtn.addEventListener("click", async () => {
        const isLocked = lockBtn.dataset.locked === "true";
        const actionText = isLocked ? "解封" : "封禁";
        if (!window.confirm(`確定要${actionText}「${userName}」嗎？`)) {
          return;
        }
        window.gdgl.showAlert(alertEl, "");
        lockBtn.disabled = true;
        try {
          const res = await window.gdgl.apiFetch("/api/v1/manage/user/lock", {
            method: "POST",
            body: { id: userId, locked: !isLocked },
          });
          if (res.ok) {
            window.location.reload();
            return;
          }
          window.gdgl.showAlert(alertEl, res.message || `${actionText}失敗`, "error");
        } finally {
          lockBtn.disabled = false;
        }
      });
    }

    // 刪除使用者
    const deleteBtn = row.querySelector(".delete-user-btn");
    if (deleteBtn) {
      deleteBtn.addEventListener("click", async () => {
        if (!window.confirm(`確定要刪除使用者「${userName}」嗎？此操作無法復原。`)) {
          return;
        }
        window.gdgl.showAlert(alertEl, "");
        deleteBtn.disabled = true;
        try {
          const res = await window.gdgl.apiFetch(
            `/api/v1/manage/user?id=${encodeURIComponent(userId)}`,
            { method: "DELETE" }
          );
          if (res.ok) {
            window.location.reload();
            return;
          }
          window.gdgl.showAlert(alertEl, res.message || "刪除使用者失敗", "error");
        } finally {
          deleteBtn.disabled = false;
        }
      });
    }

    // 修改指定使用者密碼
    const pwForm = row.querySelector(".reset-password-form");
    const pwInput = row.querySelector(".reset-password-input");
    const pwBtn = row.querySelector(".reset-password-submit");
    if (pwForm && pwInput && pwBtn) {
      pwForm.addEventListener("submit", async (e) => {
        e.preventDefault();
        window.gdgl.showAlert(alertEl, "");
        pwBtn.disabled = true;
        try {
          const res = await window.gdgl.apiFetch("/api/v1/manage/user/password", {
            method: "POST",
            body: { id: userId, newPassword: pwInput.value },
          });
          if (res.ok) {
            pwInput.value = "";
            window.gdgl.showAlert(alertEl, `已更新「${userName}」的密碼`, "success");
            return;
          }
          window.gdgl.showAlert(alertEl, res.message || "修改密碼失敗", "error");
        } finally {
          pwBtn.disabled = false;
        }
      });
    }
  });
});
