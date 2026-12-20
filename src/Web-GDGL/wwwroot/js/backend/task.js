"use strict";

document.addEventListener("DOMContentLoaded", () => {
  const page = document.getElementById("task-page");
  const alertEl = document.getElementById("task-alert");
  if (!page) return;

  const taskId = Number(page.dataset.taskId);
  const isComplete = page.dataset.complete === "true";

  // 關閉或重啟任務
  const toggleBtn = document.getElementById("toggle-complete-btn");
  if (toggleBtn) {
    toggleBtn.addEventListener("click", async () => {
      window.gdgl.showAlert(alertEl, "");
      toggleBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/task", {
          method: "PUT",
          body: { id: taskId, complete: !isComplete },
        });
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(alertEl, res.message || "更新任務狀態失敗", "error");
      } finally {
        toggleBtn.disabled = false;
      }
    });
  }

  // 刪除任務
  const deleteBtn = document.getElementById("delete-task-btn");
  if (deleteBtn) {
    deleteBtn.addEventListener("click", async () => {
      if (!window.confirm("確定要刪除此任務嗎？相關的指派與回報將一併刪除。")) {
        return;
      }
      window.gdgl.showAlert(alertEl, "");
      deleteBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch(`/api/v1/task?id=${encodeURIComponent(taskId)}`, {
          method: "DELETE",
        });
        if (res.ok) {
          window.location.href = "/backend/task_list";
          return;
        }
        window.gdgl.showAlert(alertEl, res.message || "刪除任務失敗", "error");
      } finally {
        deleteBtn.disabled = false;
      }
    });
  }

  // 編輯任務內容
  const editForm = document.getElementById("edit-task-form");
  if (editForm) {
    const submitBtn = document.getElementById("edit-task-submit");
    editForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      window.gdgl.showAlert(alertEl, "");
      const title = document.getElementById("edit-task-title").value.trim();
      const description = document.getElementById("edit-task-description").value;

      submitBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/task", {
          method: "PATCH",
          body: { id: taskId, title, description },
        });
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(alertEl, res.message || "修改任務失敗", "error");
      } finally {
        submitBtn.disabled = false;
      }
    });
  }

  // 指派成員
  const assignForm = document.getElementById("assign-form");
  if (assignForm) {
    const select = document.getElementById("assign-user-select");
    const submitBtn = document.getElementById("assign-submit");
    assignForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      window.gdgl.showAlert(alertEl, "");
      const userId = select.value;
      if (!userId) return;

      submitBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/assign", {
          method: "POST",
          body: { taskId, userId },
        });
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(alertEl, res.message || "指派失敗", "error");
      } finally {
        submitBtn.disabled = false;
      }
    });
  }

  // 取消指派
  document.querySelectorAll(".unassign-btn").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const userId = btn.dataset.userId;
      window.gdgl.showAlert(alertEl, "");
      btn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch(
          `/api/v1/assign?taskId=${encodeURIComponent(taskId)}&userId=${encodeURIComponent(userId)}`,
          { method: "DELETE" }
        );
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(alertEl, res.message || "取消指派失敗", "error");
      } finally {
        btn.disabled = false;
      }
    });
  });

  // 新增回報
  const reportForm = document.getElementById("report-form");
  if (reportForm) {
    const submitBtn = document.getElementById("report-submit");
    reportForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      window.gdgl.showAlert(alertEl, "");
      const content = document.getElementById("report-content").value.trim();
      if (!content) return;

      submitBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/reports", {
          method: "POST",
          body: { taskId, content },
        });
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(alertEl, res.message || "新增回報失敗", "error");
      } finally {
        submitBtn.disabled = false;
      }
    });
  }
});
