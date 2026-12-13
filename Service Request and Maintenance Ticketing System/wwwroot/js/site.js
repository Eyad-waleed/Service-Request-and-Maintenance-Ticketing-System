document.addEventListener("DOMContentLoaded", () => {
  // Show/hide password toggles
  document.querySelectorAll("[data-password-toggle]").forEach((btn) => {
    btn.addEventListener("click", () => {
      const wrapper = btn.closest(".password-input-wrapper");
      const input = wrapper?.querySelector("input");
      const icon = btn.querySelector("i");
      if (!input) return;

      const show = input.type === "password";
      input.type = show ? "text" : "password";
      btn.setAttribute("aria-pressed", String(show));
      btn.setAttribute("aria-label", show ? "Hide password" : "Show password");
      btn.title = show ? "Hide password" : "Show password";
      if (icon) {
        icon.classList.toggle("bi-eye", !show);
        icon.classList.toggle("bi-eye-slash", show);
      }
    });
  });

  // Ticket Details
  const bindBtn = (id, msg) => {
    const btn = document.getElementById(id);
    if (btn && !btn.disabled) {
      btn.addEventListener("click", (e) => {
        if (!confirm(msg)) {
          e.preventDefault();
        }
      });
    }
  };
  if (document.querySelector(".ticket-details")) {
    bindBtn("confirmResolutionBtn", "Confirm ticket resolution and close this ticket?");
    bindBtn("reopenTicketBtn", "Reopen this ticket?");
  }

  // Agent Assigned Tickets filtering
  const assignedTable = document.getElementById("assignedTicketsTable");
  if (assignedTable) {
    const searchInput = document.getElementById("assignedSearch");
    const statusFilter = document.getElementById("assignedStatusFilter");
    const priorityFilter = document.getElementById("assignedPriorityFilter");
    const noResults = document.getElementById("assignedNoResults");
    const rows = Array.from(assignedTable.querySelectorAll("tbody .assigned-ticket-row"));

    const applyAssignedFilters = () => {
      const term = (searchInput?.value || "").trim().toLowerCase();
      const status = (statusFilter?.value || "").trim().toLowerCase();
      const priority = (priorityFilter?.value || "").trim().toLowerCase();

      let visibleCount = 0;
      for (const row of rows) {
        const rowStatus = (row.dataset.status || "").trim().toLowerCase();
        const rowPriority = (row.dataset.priority || "").trim().toLowerCase();
        const rowText = row.textContent?.toLowerCase() || "";

        const matchesSearch = !term || rowText.includes(term);
        const matchesStatus = !status || rowStatus === status;
        const matchesPriority = !priority || rowPriority === priority;

        const visible = matchesSearch && matchesStatus && matchesPriority;
        row.hidden = !visible;
        if (visible) visibleCount++;
      }

      if (noResults) {
        noResults.hidden = visibleCount > 0;
      }
    };

    searchInput?.addEventListener("input", applyAssignedFilters);
    statusFilter?.addEventListener("change", applyAssignedFilters);
    priorityFilter?.addEventListener("change", applyAssignedFilters);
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