(function () {
  function showReveal(el) {
    el.classList.add('reveal-visible');
  }

  function initReveal() {
    var nodes = document.querySelectorAll('.reveal:not(.reveal-visible)');
    if (!nodes.length) return;

    if (!('IntersectionObserver' in window)) {
      nodes.forEach(showReveal);
      return;
    }

    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (e) {
        if (e.isIntersecting) {
          showReveal(e.target);
          io.unobserve(e.target);
        }
      });
    }, { rootMargin: '0px 0px -8% 0px', threshold: 0.08 });

    nodes.forEach(function (n) {
      var rect = n.getBoundingClientRect();
      if (rect.top < window.innerHeight && rect.bottom > 0) {
        showReveal(n);
      } else {
        io.observe(n);
      }
    });
  }

  function animateCounters() {
    var els = document.querySelectorAll('[data-counter]:not([data-counter-done])');
    if (!els.length) return;

    function run(el) {
      el.setAttribute('data-counter-done', '1');
      var target = parseFloat(el.getAttribute('data-counter-target') || '0');
      var suffix = el.getAttribute('data-counter-suffix') || '';
      var duration = 1600;
      var start = performance.now();

      function frame(now) {
        var t = Math.min(1, (now - start) / duration);
        var eased = 1 - Math.pow(1 - t, 3);
        var val = Math.round(target * eased);
        el.textContent = val + suffix;
        if (t < 1) requestAnimationFrame(frame);
      }
      requestAnimationFrame(frame);
    }

    if (!('IntersectionObserver' in window)) {
      els.forEach(run);
      return;
    }
    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (e) {
        if (e.isIntersecting) {
          run(e.target);
          io.unobserve(e.target);
        }
      });
    }, { threshold: 0.35 });
    els.forEach(function (n) { io.observe(n); });
  }

  function scrollToTopBtn() {
    var btn = document.getElementById('scroll-top-btn');
    if (!btn || btn.getAttribute('data-bound') === '1') return;
    btn.setAttribute('data-bound', '1');

    function toggle() {
      if (window.scrollY > 480) btn.classList.remove('opacity-0', 'pointer-events-none');
      else btn.classList.add('opacity-0', 'pointer-events-none');
    }
    window.addEventListener('scroll', toggle, { passive: true });
    toggle();
    btn.addEventListener('click', function () {
      window.scrollTo({ top: 0, behavior: 'smooth' });
    });
  }

  function bindDelegatedHandlers() {
    if (document.body.getAttribute('data-hospital-bound') === '1') return;
    document.body.setAttribute('data-hospital-bound', '1');

    document.addEventListener('click', function (e) {
      var openBtn = e.target.closest('[data-gallery-open]');
      if (openBtn) {
        var backdrop = document.getElementById('gallery-lightbox');
        var img = document.getElementById('gallery-lightbox-img');
        if (!backdrop || !img) return;
        var thumbImg = openBtn.querySelector('img');
        var src = openBtn.getAttribute('data-src') || (thumbImg ? thumbImg.getAttribute('src') : null);
        if (src) img.setAttribute('src', src);
        backdrop.classList.add('open');
        document.body.style.overflow = 'hidden';
        return;
      }

      if (e.target.closest('[data-gallery-close]') || e.target.id === 'gallery-lightbox') {
        var backdrop = document.getElementById('gallery-lightbox');
        if (backdrop && (e.target.id === 'gallery-lightbox' || e.target.closest('[data-gallery-close]'))) {
          backdrop.classList.remove('open');
          document.body.style.overflow = '';
        }
      }

      var doctorBtn = e.target.closest('[data-doctor-profile-open]');
      if (doctorBtn) {
        openDoctorProfile(doctorBtn);
      }

      document.querySelectorAll('details.nav-dropdown[open]').forEach(function (d) {
        if (!d.contains(e.target)) d.removeAttribute('open');
      });
    });

    document.addEventListener('keydown', function (e) {
      if (e.key !== 'Enter' && e.key !== ' ') return;
      var doctorBtn = e.target.closest('[data-doctor-profile-open]');
      if (doctorBtn) {
        e.preventDefault();
        openDoctorProfile(doctorBtn);
      }
    });
  }

  function openDoctorProfile(el) {
    var dlg = document.getElementById('doctor-profile-dialog');
    if (!dlg || typeof dlg.showModal !== 'function') return;

    var img = document.getElementById('doctor-profile-img');
    var nameEl = document.getElementById('doctor-profile-name');
    var titleEl = document.getElementById('doctor-profile-title');
    var specEl = document.getElementById('doctor-profile-specialty');
    var expEl = document.getElementById('doctor-profile-experience');
    var listEl = document.getElementById('doctor-profile-highlights');
    if (!img || !nameEl || !titleEl || !specEl || !expEl || !listEl) return;

    img.setAttribute('src', el.getAttribute('data-img') || '');
    img.setAttribute('alt', el.getAttribute('data-name') || '');
    nameEl.textContent = el.getAttribute('data-name') || '';
    titleEl.textContent = el.getAttribute('data-title') || '';
    specEl.textContent = el.getAttribute('data-specialty') || '';
    var exp = el.getAttribute('data-experience') || '';
    expEl.textContent = exp ? exp + ' of experience' : '';

    listEl.innerHTML = '';
    (el.getAttribute('data-highlights') || '').split('|').forEach(function (line) {
      var t = (line || '').trim();
      if (!t) return;
      var li = document.createElement('li');
      li.textContent = t;
      listEl.appendChild(li);
    });

    dlg.showModal();
    document.body.style.overflow = 'hidden';
  }

  function bindDoctorDialogClose() {
    var dlg = document.getElementById('doctor-profile-dialog');
    if (!dlg || dlg.getAttribute('data-bound') === '1') return;
    dlg.setAttribute('data-bound', '1');

    function closeDlg() {
      dlg.close();
      document.body.style.overflow = '';
    }

    dlg.querySelectorAll('[data-close-doctor-dialog]').forEach(function (b) {
      b.addEventListener('click', closeDlg);
    });
    dlg.addEventListener('close', function () {
      document.body.style.overflow = '';
    });
    dlg.addEventListener('click', function (e) {
      if (e.target === dlg) closeDlg();
    });
  }

  function onPageReady() {
    document.querySelectorAll('details.nav-dropdown[open]').forEach(function (d) {
      d.removeAttribute('open');
    });
    initReveal();
    animateCounters();
    scrollToTopBtn();
    bindDoctorDialogClose();
  }

  /* Called after Blazor navigations and interactive page renders */
  window.hospitalPageReady = function () {
    onPageReady();
    requestAnimationFrame(function () {
      onPageReady();
      setTimeout(onPageReady, 150);
      setTimeout(onPageReady, 450);
    });
  };

  function boot() {
    bindDelegatedHandlers();
    window.hospitalPageReady();
  }

  document.addEventListener('DOMContentLoaded', boot);

  if (typeof Blazor !== 'undefined') {
    Blazor.addEventListener('enhancedload', window.hospitalPageReady);
  } else {
    document.addEventListener('DOMContentLoaded', function () {
      var attempts = 0;
      var timer = setInterval(function () {
        if (typeof Blazor !== 'undefined') {
          Blazor.addEventListener('enhancedload', window.hospitalPageReady);
          clearInterval(timer);
        } else if (++attempts > 40) {
          clearInterval(timer);
        }
      }, 50);
    });
  }
})();
