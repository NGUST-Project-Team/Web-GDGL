"use strict";

document.addEventListener("DOMContentLoaded", () => {
  // 上傳頭像
  const avatarForm = document.getElementById("avatar-form");
  const avatarAlert = document.getElementById("avatar-alert");
  const avatarUploadBtn = document.getElementById("avatar-upload-btn");
  const avatarDeleteBtn = document.getElementById("avatar-delete-btn");
  const avatarFileInput = document.getElementById("avatar-file");

  if (avatarForm) {
    avatarForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      window.gdgl.showAlert(avatarAlert, "");

      const file = avatarFileInput.files && avatarFileInput.files[0];
      if (!file) {
        window.gdgl.showAlert(avatarAlert, "請選擇要上傳的圖片檔案", "error");
        return;
      }

      const formData = new FormData();
      formData.append("file", file);

      avatarUploadBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/user/avatar", {
          method: "POST",
          body: formData,
        });
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(avatarAlert, res.message || "上傳頭像失敗", "error");
      } finally {
        avatarUploadBtn.disabled = false;
      }
    });
  }

  // 恢復預設頭像
  if (avatarDeleteBtn) {
    avatarDeleteBtn.addEventListener("click", async () => {
      if (!window.confirm("確定要刪除目前頭像並恢復為預設頭像嗎？")) {
        return;
      }
      window.gdgl.showAlert(avatarAlert, "");
      avatarDeleteBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/user/avatar", {
          method: "DELETE",
        });
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(avatarAlert, res.message || "恢復預設頭像失敗", "error");
      } finally {
        avatarDeleteBtn.disabled = false;
      }
    });
  }

  // 更改使用者名稱
  const nameForm = document.getElementById("name-form");
  const nameAlert = document.getElementById("name-alert");
  const nameSubmitBtn = document.getElementById("name-submit-btn");

  if (nameForm) {
    nameForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      window.gdgl.showAlert(nameAlert, "");

      const userName = document.getElementById("setting-username").value.trim();
      nameSubmitBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/user/name", {
          method: "POST",
          body: { userName },
        });
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(nameAlert, res.message || "更改名稱失敗", "error");
      } finally {
        nameSubmitBtn.disabled = false;
      }
    });
  }

  // 更改密碼
  const passwordForm = document.getElementById("password-form");
  const passwordAlert = document.getElementById("password-alert");
  const passwordSubmitBtn = document.getElementById("password-submit-btn");

  if (passwordForm) {
    passwordForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      window.gdgl.showAlert(passwordAlert, "");

      const currentPassword = document.getElementById("current-password").value;
      const newPassword = document.getElementById("new-password").value;
      const confirmPassword = document.getElementById("confirm-password").value;

      if (newPassword !== confirmPassword) {
        window.gdgl.showAlert(passwordAlert, "兩次輸入的新密碼不一致", "error");
        return;
      }

      passwordSubmitBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/user/password", {
          method: "POST",
          body: { currentPassword, newPassword, confirmPassword },
        });
        if (res.ok) {
          window.location.href = "/login";
          return;
        }
        window.gdgl.showAlert(passwordAlert, res.message || "更改密碼失敗", "error");
      } finally {
        passwordSubmitBtn.disabled = false;
      }
    });
  }
});
