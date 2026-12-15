document.addEventListener('change', function (e) {
    if (e.target.matches('[data-show-password]')) {
        document.querySelectorAll('input[data-password]').forEach(function (input) {
            input.type = e.target.checked ? 'text' : 'password';
        });
    }
});
// Profile: switch from read-only view to the edit form
document.addEventListener('click', function (e) {
    if (e.target.matches('[data-profile-edit]')) {
        document.getElementById('profile-view').classList.add('d-none');
        document.getElementById('profile-edit').classList.remove('d-none');
    }
});

// Profile: show the "other year level" box only when "Other" is chosen
function syncOtherYear() {
    var select = document.getElementById('YearLevel');
    var box = document.getElementById('otherYearBox');
    if (!select || !box) return;
    box.classList.toggle('d-none', select.value !== 'Other');
}
document.addEventListener('change', function (e) {
    if (e.target.id === 'YearLevel') syncOtherYear();
});
document.addEventListener('DOMContentLoaded', syncOtherYear);