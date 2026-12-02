(function() {
    'use strict';
    const $ = id => document.getElementById(id), key = 'posmulti.carrito.v1';
    let carrito = [];
    try {
        carrito = JSON.parse(localStorage.getItem(key) || '[]');
        if (!Array.isArray(carrito))
            carrito = [];
    } catch {
        carrito = [];
    }
    const money = n => 'S/ ' + Number(n || 0).toFixed(2);
    const escapeHtml = s => String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    function guardar() {
        localStorage.setItem(key, JSON.stringify(carrito));
        pintar()
    }
    function pintar() {
        let total = 0;
        const l = $('carrito');
        l.innerHTML = '';
        carrito.forEach((p, i) => {
            total += p.precio * p.cantidad;
            const r = document.createElement('div');
            r.className = 'cart-item';
            r.innerHTML = '<span><strong>' + escapeHtml(p.nombre) + '</strong><br><small>' + money(p.precio) + ' / ud.</small></span><input class="input qty" type="number" min="1" value="' + p.cantidad + '"/><button type="button">×</button>';
            r.querySelector('input').addEventListener('change', e => {
                p.cantidad = Math.max(1, parseInt(e.target.value, 10) || 1);
                guardar()
            });
            r.querySelector('button').onclick = () => {
                carrito.splice(i, 1);
                guardar()
            };
            l.appendChild(r)
        });
        if (carrito.length === 0)
            l.innerHTML = '<div class="empty">Tu carrito está vacío</div>';
        $('itemsCount').textContent = carrito.reduce((a, p) => a + p.cantidad, 0) + ' artículos';
        $('total').textContent = money(total)
    }
    let timer = 0;
    $('qProducto').addEventListener('input', () => {
        clearTimeout(timer);
        timer = setTimeout(buscar, 230)
    });
    async function buscar() {
        const q = $('qProducto').value.trim();
        const out = $('resultados');
        if (!q) {
            out.innerHTML = '<div class="empty">Escribe para buscar productos.</div>';
            return
        }
        try {
            const r = await fetch(window.posConfig.buscar + '?q=' + encodeURIComponent(q));
            if (!r.ok)
                throw Error('Error de consulta');
            const a = await r.json();
            out.innerHTML = '';
            a.forEach(p => {
                const el = document.createElement('button');
                el.type = 'button';
                el.className = 'product-card';
                el.innerHTML = '<small>' + escapeHtml(p.codigo) + '</small><strong>' + escapeHtml(p.nombre) + '</strong><span class="price">' + money(p.precio) + '</span>';
                el.onclick = () => {
                    let x = carrito.find(z => z.id === p.id);
                    if (x)
                        x.cantidad++; else
                        carrito.push({ id: p.id, nombre: p.nombre, precio: p.precio, cantidad: 1 });
                    guardar()
                };
                out.appendChild(el)
            });
            if (!a.length)
                out.innerHTML = '<div class="empty">Sin resultados.</div>'
        } catch (e) {
            out.textContent = 'No fue posible consultar productos.'
        }
    }
    $('vaciar').onclick = () => {
        if (confirm('¿Vaciar carrito?')) {
            carrito = [];
            guardar()
        }
    };
    $('confirmar').onclick = async () => {
        const msg = $('mensajePOS'), btn = $('confirmar');
        msg.textContent = '';
        if (!carrito.length || !$('bodega').value) {
            msg.textContent = 'Selecciona una bodega y agrega productos.';
            return
        }
        const body = { BodegaId: Number($('bodega').value), MedioPago: $('medioPago').value, Items: carrito.map(x => ({ ProductoId: x.id, Cantidad: x.cantidad })) };
        btn.disabled = true;
        try {
            const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
            const data = '__RequestVerificationToken=' + encodeURIComponent(token) + '&' + new URLSearchParams({ 'pedido.BodegaId': body.BodegaId, 'pedido.MedioPago': body.MedioPago }).toString() + '&' + body.Items.map((x, i) => 'pedido.Items[' + i + '].ProductoId=' + x.ProductoId + '&pedido.Items[' + i + '].Cantidad=' + x.Cantidad).join('&');
            const r = await fetch(window.posConfig.registrar, { method: 'POST', headers: { 'Content-Type': 'application/x-www-form-urlencoded;charset=UTF-8' }, body: data, credentials: 'same-origin' });
            const result = await r.json();
            if (!r.ok || !result.ok)
                throw Error(result.error || 'No fue posible registrar venta');
            carrito = [];
            guardar();
            window.location = window.posConfig.detalle + '/' + result.id;
        } catch (e) {
            msg.textContent = e.message + ' (el borrador permanece guardado)'
        } finally {
            btn.disabled = false
        }
    };
    pintar();
})();
