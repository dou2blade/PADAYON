document.addEventListener('change', function (e) {
    if (e.target.matches('[data-show-password]')) {
        document.querySelectorAll('input[data-password]').forEach(function (input) {
            input.type = e.target.checked ? 'text' : 'password';
        });
    }
});