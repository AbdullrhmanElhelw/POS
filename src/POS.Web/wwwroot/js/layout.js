// Closes the mobile navigation drawer after a menu link is used.
document.addEventListener('click', function (event) {
  if (event.target.closest('[data-nav] a')) {
    var toggle = document.getElementById('nav-toggle');
    if (toggle) { toggle.checked = false; }
  }
});
