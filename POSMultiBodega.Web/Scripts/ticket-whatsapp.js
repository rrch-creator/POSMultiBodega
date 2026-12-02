(function() {
    'use strict';

    const form = document.getElementById('ticket-whatsapp');
    const phone = document.getElementById('ticket-telefono');
    const button = document.getElementById('ticket-whatsapp-enviar');

    phone.addEventListener('input', function() {
        phone.setCustomValidity('');
    });

    form.addEventListener('submit', function(event) {
        const raw = phone.value.trim();
        let digits = raw.replace(/[\s()+-]/g, '');

        if (/^9\d{8}$/.test(digits) && !raw.startsWith('+')) {
            digits = '51' + digits;
        }

        if (!/^\+?[\d\s()-]+$/.test(raw) || !/^[1-9]\d{7,14}$/.test(digits) ||
            (digits.startsWith('51') && !/^519\d{8}$/.test(digits))) {
            event.preventDefault();
            phone.setCustomValidity('Escribe un celular peruano de 9 dígitos o un número internacional con su código de país.');
            phone.reportValidity();
            return;
        }

        form.action = 'https://wa.me/' + digits;

        downloadTicket(form.dataset.ticketUrl);
    });

    button.disabled = false;

    function downloadTicket(url) {
        const download = document.createElement('a');
        download.href = url;
        download.download = '';
        document.body.appendChild(download);
        download.click();
        download.remove();
    }

    const emailForm = document.getElementById('ticket-correo');
    const email = document.getElementById('ticket-email');
    const emailButton = document.getElementById('ticket-correo-enviar');

    emailForm.addEventListener('submit', function(event) {
        event.preventDefault();
        if (!email.reportValidity()) {
            return;
        }

        const recipient = email.value.trim().split('@').map(encodeURIComponent).join('@');
        const subject = encodeURIComponent(emailForm.dataset.subject);
        const body = encodeURIComponent(emailForm.dataset.message);

        downloadTicket(emailForm.dataset.ticketUrl);
        window.location.href = 'mailto:' + recipient + '?subject=' + subject + '&body=' + body;
    });

    emailButton.disabled = false;
})();
