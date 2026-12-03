// Browser-side check of the "one image URL per line" box (the server checks again with Regex.IsMatch).
(function () {
  document.querySelectorAll('textarea[data-image-lines]').forEach(function (box) {
    var form = box.closest('form');
    var pattern = new RegExp(box.getAttribute('data-pattern'));
    var msg = form.querySelector('[data-image-lines-error]');

    function check() {
      var lines = box.value.split(/\r?\n/);
      for (var i = 0; i < lines.length; i++) {
        var line = lines[i].trim();
        if (line !== '' && !pattern.test(line)) {
          return 'Line ' + (i + 1) + ' is not a valid image URL. Use https://… ending in .png, .jpg, .gif, .webp or .svg.';
        }
      }
      return '';
    }

    form.addEventListener('submit', function (e) {
      var problem = check();
      if (problem) { e.preventDefault(); msg.textContent = problem; box.classList.add('input-validation-error'); box.focus(); }
    });
    box.addEventListener('input', function () {
      var problem = check();
      msg.textContent = problem;
      box.classList.toggle('input-validation-error', !!problem);
    });
  });
})();
