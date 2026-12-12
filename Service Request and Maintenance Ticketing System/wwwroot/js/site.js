document.addEventListener("DOMContentLoaded", () => {
  // Ticket Details
  const bindBtn = (id, msg) => {
    const btn = document.getElementById(id);
    if (btn && !btn.disabled) {
      btn.addEventListener("click", () => confirm(msg) && alert(msg));
    }
  };
  if (document.querySelector(".ticket-details")) {
    bindBtn("confirmResolutionBtn", "Confirm ticket resolution?");
    bindBtn("reopenTicketBtn", "Reopen this ticket?");
  }

  // Agent Update Ticket
  const form = document.getElementById("updateTicketForm");
  if (!form) return;

  const status = document.getElementById("statusSelect");
  const resInput = document.getElementById("resolutionSummaryInput");
  const badge = document.getElementById("resolutionRequiredBadge");
  const error = document.getElementById("resolutionError");
  const saveBtn = document.getElementById("saveUpdateBtn");

  const toggleRes = () => {
    const req = status && (status.value === "Resolved" || status.value === "Closed");
    if (resInput) resInput.required = req;
    if (badge) badge.classList.toggle("d-none", !req);
    if (!req && resInput) resInput.classList.remove("is-invalid");
    if (!req && error) error.classList.add("d-none");
  };

  status?.addEventListener("change", toggleRes);
  resInput?.addEventListener("input", () => {
    if (resInput.value.trim()) {
      resInput.classList.remove("is-invalid");
      error?.classList.add("d-none");
    }
  });
  toggleRes();

  form.addEventListener("submit", (e) => {
    if (resInput?.required && !resInput.value.trim()) {
      e.preventDefault();
      resInput.classList.add("is-invalid");
      error?.classList.remove("d-none");
      resInput.focus();
      return;
    }
    if (!form.checkValidity()) return e.preventDefault();
    if (saveBtn) {
      saveBtn.disabled = true;
      saveBtn.textContent = "Saving...";
    }
  });
});