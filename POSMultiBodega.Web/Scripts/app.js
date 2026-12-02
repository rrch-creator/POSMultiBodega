// Comportamiento compartido, deliberadamente independiente de los controladores C#.
(function() {
    document.querySelectorAll('form').forEach(function(f) {
        f.addEventListener('submit', function() {
            var b = f.querySelector('button[type=submit]');
            if (b) {
                b.disabled = true;
                setTimeout(function() {
                    b.disabled = false
                }, 3000)
            }
        })
    })
})();
