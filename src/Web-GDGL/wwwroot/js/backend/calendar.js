"use strict";

document.addEventListener("DOMContentLoaded", () => {
  const detailDialog = document.getElementById("event-detail-dialog");
  const detailHeading = document.getElementById("detail-dialog-heading");
  const detailAlert = document.getElementById("detail-dialog-alert");
  const detailDateEl = document.getElementById("detail-event-date");
  const detailTitleEl = document.getElementById("detail-event-title");
  const detailDescEl = document.getElementById("detail-event-description");
  const detailEditBtn = document.getElementById("detail-edit-btn");
  const detailDeleteBtn = document.getElementById("detail-delete-btn");

  const editForm = document.getElementById("edit-event-form");
  const editDateInput = document.getElementById("edit-event-date");
  const editTitleInput = document.getElementById("edit-event-title");
  const editDescInput = document.getElementById("edit-event-description");
  const editSubmitBtn = document.getElementById("edit-event-submit");
  const editCancelBtn = document.getElementById("edit-cancel-btn");

  const createDialog = document.getElementById("create-event-dialog");
  const createAlert = document.getElementById("create-dialog-alert");
  const createForm = document.getElementById("create-event-form");
  const createDateInput = document.getElementById("create-event-date");
  const createTitleInput = document.getElementById("create-event-title");
  const createDescInput = document.getElementById("create-event-description");
  const createSubmitBtn = document.getElementById("create-event-submit");
  const openCreateBtn = document.getElementById("open-create-dialog-btn");

  let activeEvent = null;

  function navigateToDateMonth(dateStr) {
    const parts = (dateStr || "").split("-");
    if (parts.length === 3 && Number(parts[0]) && Number(parts[1])) {
      window.location.href = `/backend/calendar?year=${Number(parts[0])}&month=${Number(parts[1])}`;
    } else {
      window.location.reload();
    }
  }

  function setDetailEditMode(editing) {
    if (!detailDialog) return;
    detailDialog.classList.toggle("editing", editing);
    if (detailHeading) {
      detailHeading.textContent = editing ? "修改行程" : "行程詳情";
    }
    window.gdgl.showAlert(detailAlert, "");
  }

  function openDetailDialog(ev) {
    activeEvent = ev;
    setDetailEditMode(false);

    detailDateEl.textContent = ev.date;
    detailTitleEl.textContent = ev.title;

    if (ev.description) {
      detailDescEl.textContent = ev.description;
      detailDescEl.classList.remove("empty");
    } else {
      detailDescEl.textContent = "無行程說明";
      detailDescEl.classList.add("empty");
    }

    editDateInput.value = ev.date;
    editTitleInput.value = ev.title;
    editDescInput.value = ev.description;

    detailDialog.showModal();
  }

  function openCreateDialog(dateStr) {
    window.gdgl.showAlert(createAlert, "");
    createDateInput.value = dateStr || createDateInput.value;
    createTitleInput.value = "";
    createDescInput.value = "";
    createDialog.showModal();
    createTitleInput.focus();
  }

  // 關閉按鈕與點選背景關閉彈窗
  document.querySelectorAll("[data-close-dialog]").forEach((btn) => {
    btn.addEventListener("click", () => {
      const target = document.getElementById(btn.dataset.closeDialog);
      if (target && target.open) {
        target.close();
      }
    });
  });

  [detailDialog, createDialog].forEach((dialog) => {
    if (!dialog) return;
    dialog.addEventListener("click", (e) => {
      if (e.target === dialog) {
        dialog.close();
      }
    });
  });

  // 點擊行程開啟詳情彈窗
  document.querySelectorAll(".event-summary").forEach((btn) => {
    btn.addEventListener("click", () => {
      openDetailDialog({
        id: Number(btn.dataset.eventId),
        date: btn.dataset.eventDate || "",
        title: btn.dataset.eventTitle || "",
        description: btn.dataset.eventDescription || "",
      });
    });
  });

  // 詳情彈窗：切換至修改模式
  if (detailEditBtn) {
    detailEditBtn.addEventListener("click", () => {
      if (!activeEvent) return;
      editDateInput.value = activeEvent.date;
      editTitleInput.value = activeEvent.title;
      editDescInput.value = activeEvent.description;
      setDetailEditMode(true);
      editTitleInput.focus();
    });
  }

  if (editCancelBtn) {
    editCancelBtn.addEventListener("click", () => {
      setDetailEditMode(false);
    });
  }

  // 詳情彈窗：送出修改
  if (editForm) {
    editForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      if (!activeEvent) return;
      window.gdgl.showAlert(detailAlert, "");

      const eventDate = editDateInput.value;
      const title = editTitleInput.value.trim();
      const description = editDescInput.value;

      editSubmitBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/calendar", {
          method: "PATCH",
          body: { id: activeEvent.id, eventDate, title, description },
        });
        if (res.ok) {
          navigateToDateMonth(eventDate);
          return;
        }
        window.gdgl.showAlert(detailAlert, res.message || "修改行程失敗", "error");
      } finally {
        editSubmitBtn.disabled = false;
      }
    });
  }

  // 詳情彈窗：刪除行程
  if (detailDeleteBtn) {
    detailDeleteBtn.addEventListener("click", async () => {
      if (!activeEvent) return;
      if (!window.confirm(`確定要刪除行程「${activeEvent.title}」嗎？`)) {
        return;
      }

      window.gdgl.showAlert(detailAlert, "");
      detailDeleteBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch(
          `/api/v1/calendar?id=${encodeURIComponent(activeEvent.id)}`,
          { method: "DELETE" }
        );
        if (res.ok) {
          window.location.reload();
          return;
        }
        window.gdgl.showAlert(detailAlert, res.message || "刪除行程失敗", "error");
      } finally {
        detailDeleteBtn.disabled = false;
      }
    });
  }

  // 開啟新增行程彈窗（標頭按鈕或日期格 ＋ 按鈕）
  if (openCreateBtn) {
    openCreateBtn.addEventListener("click", () => {
      openCreateDialog(openCreateBtn.dataset.defaultDate || "");
    });
  }

  document.querySelectorAll(".day-add-btn").forEach((btn) => {
    btn.addEventListener("click", () => {
      openCreateDialog(btn.dataset.date || "");
    });
  });

  // 送出新增行程
  if (createForm) {
    createForm.addEventListener("submit", async (e) => {
      e.preventDefault();
      window.gdgl.showAlert(createAlert, "");

      const eventDate = createDateInput.value;
      const title = createTitleInput.value.trim();
      const description = createDescInput.value;

      createSubmitBtn.disabled = true;
      try {
        const res = await window.gdgl.apiFetch("/api/v1/calendar", {
          method: "POST",
          body: { eventDate, title, description },
        });
        if (res.ok) {
          navigateToDateMonth(eventDate);
          return;
        }
        window.gdgl.showAlert(createAlert, res.message || "新增行程失敗", "error");
      } finally {
        createSubmitBtn.disabled = false;
      }
    });
  }
});
