(() => {
    const form = document.getElementById("formCrearPedido");
    if (!form) return;

    const inputs = Array.from(form.querySelectorAll(".qty-input"));
    const resumenLista = document.getElementById("resumenLista");
    const resumenCantidad = document.getElementById("resumenCantidad");
    const resumenTotal = document.getElementById("resumenTotal");

    const formatQ = (value) => `Q${value.toFixed(2)}`;

    const actualizarResumen = () => {
        const seleccionados = [];
        let total = 0;
        let cantidadTotal = 0;

        inputs.forEach((input) => {
            let qty = parseInt(input.value, 10);
            if (Number.isNaN(qty) || qty < 0) qty = 0;
            if (qty > 50) qty = 50;
            input.value = String(qty);

            const card = input.closest("[data-product-card]");
            if (card) {
                card.classList.toggle("is-selected", qty > 0);
            }

            if (qty > 0) {
                const price = parseFloat(input.dataset.price || "0");
                const name = input.dataset.name || "Producto";
                const subtotal = qty * price;
                total += subtotal;
                cantidadTotal += qty;
                seleccionados.push({ name, qty, subtotal });
            }
        });

        resumenCantidad.textContent = String(cantidadTotal);
        resumenTotal.textContent = formatQ(total);

        if (seleccionados.length === 0) {
            resumenLista.innerHTML = `<p class="text-muted mb-0">Aún no has seleccionado productos.</p>`;
            return;
        }

        resumenLista.innerHTML = seleccionados
            .map(
                (item) =>
                    `<div class="d-flex justify-content-between gap-2 mb-2">
                        <span><strong>${item.qty}×</strong> ${escapeHtml(item.name)}</span>
                        <span class="fw-semibold text-nowrap">${formatQ(item.subtotal)}</span>
                    </div>`
            )
            .join("");
    };

    const escapeHtml = (str) =>
        str.replace(/[&<>"']/g, (ch) => {
            const map = { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" };
            return map[ch] || ch;
        });

    form.querySelectorAll("[data-qty-step]").forEach((btn) => {
        btn.addEventListener("click", () => {
            const step = parseInt(btn.dataset.qtyStep || "0", 10);
            const input = btn.parentElement.querySelector(".qty-input");
            if (!input) return;
            const current = parseInt(input.value, 10) || 0;
            const next = Math.min(50, Math.max(0, current + step));
            input.value = String(next);
            actualizarResumen();
        });
    });

    inputs.forEach((input) => {
        input.addEventListener("input", actualizarResumen);
        input.addEventListener("change", actualizarResumen);
    });

    actualizarResumen();
})();
