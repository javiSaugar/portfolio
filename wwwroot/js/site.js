(function () {
    var html = document.documentElement;

    // ---- Tema claro / oscuro ----
    function syncThemeIcons() {
        var dark = html.classList.contains('dark');
        document.querySelectorAll('[data-theme-icon]').forEach(function (el) {
            el.textContent = dark ? 'light_mode' : 'dark_mode';
        });
    }
    syncThemeIcons();
    document.querySelectorAll('[data-theme-toggle]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var isDark = html.classList.toggle('dark');
            try { localStorage.setItem('theme', isDark ? 'dark' : 'light'); } catch (e) { }
            syncThemeIcons();
        });
    });

    // ---- Menú móvil ----
    var menuBtn = document.getElementById('menu-toggle');
    var drawer = document.getElementById('mobile-drawer');
    if (menuBtn && drawer) {
        menuBtn.addEventListener('click', function () {
            var hidden = drawer.classList.toggle('hidden');
            menuBtn.setAttribute('aria-expanded', String(!hidden));
        });
        drawer.querySelectorAll('a').forEach(function (a) {
            a.addEventListener('click', function () {
                drawer.classList.add('hidden');
                menuBtn.setAttribute('aria-expanded', 'false');
            });
        });
    }

    // ---- Filtros de proyectos ----
    var chips = document.querySelectorAll('.filter-chip');
    var cards = document.querySelectorAll('.project-card');
    var onCls = ['bg-light-primary-container', 'dark:bg-dark-primary-container', 'text-light-on-primary-container', 'dark:text-dark-on-primary-container'];
    var offCls = ['bg-light-surface-container-low', 'dark:bg-dark-surface-container-low', 'text-light-on-surface-variant', 'dark:text-dark-on-surface-variant', 'border', 'border-light-outline-variant', 'dark:border-dark-outline-variant'];
    chips.forEach(function (chip) {
        chip.addEventListener('click', function () {
            var filter = chip.getAttribute('data-filter');
            chips.forEach(function (c) {
                c.setAttribute('aria-pressed', 'false');
                onCls.forEach(function (k) { c.classList.remove(k); });
                offCls.forEach(function (k) { c.classList.add(k); });
            });
            chip.setAttribute('aria-pressed', 'true');
            offCls.forEach(function (k) { chip.classList.remove(k); });
            onCls.forEach(function (k) { chip.classList.add(k); });

            cards.forEach(function (card) {
                var cats = (card.getAttribute('data-category') || '').split(' ');
                card.classList.toggle('hidden', !(filter === 'all' || cats.indexOf(filter) !== -1));
            });
        });
    });

    // ---- Idioma ES / EN ----
    var i18n = {
        es: {
            nav_about: 'Sobre mí', nav_projects: 'Proyectos', nav_stack: 'Stack', nav_exp: 'Experiencia', nav_contact: 'Contacto',
            hero_badge: 'Minsait · Madrid · Disponible para retos',
            hero_pitch: 'Desarrollo soluciones empresariales con Microsoft Power Platform y C# .NET en Minsait. Vengo de la Educación Infantil: convierto problemas reales en software claro, empático y mantenible.',
            cta_projects: 'Ver proyectos', cta_cv: 'Descargar CV',
            award_badge: '1er Premio · I Hackathon de Alcorcón 2026',
            award_title: 'Conecta: la app que ganó el I Hackathon de Alcorcón',
            award_desc: 'La unión de Alcorcón en la palma de tu mano: comunidad deportiva, apoyo a mayores y rutas accesibles. Creada con mi equipo del C.F.P. Juan XXIII, con modo oscuro y modo para daltonismo.',
            award_cta: 'Explorar caso de estudio completo',
            about_heading: 'De educador infantil a desarrollador de software',
            projects_heading: 'Proyectos seleccionados',
            stack_heading: 'Herramientas con las que construyo',
            exp_heading: 'Experiencia y formación',
            contact_heading: '¿Hablamos de tu próximo proyecto?',
            cta_send: 'Enviar mensaje'
        },
        en: {
            nav_about: 'About', nav_projects: 'Projects', nav_stack: 'Stack', nav_exp: 'Experience', nav_contact: 'Contact',
            hero_badge: 'Minsait · Madrid · Open to new challenges',
            hero_pitch: 'I build enterprise solutions with Microsoft Power Platform and C# .NET at Minsait. Coming from Early Childhood Education, I turn real human problems into clear, maintainable software.',
            cta_projects: 'View projects', cta_cv: 'Download CV',
            award_badge: '1st Prize · 1st Alcorcón Hackathon 2026',
            award_title: 'Conecta: the app that won the 1st Alcorcón Hackathon',
            award_desc: "Alcorcón's community in the palm of your hand: sports community, support for older people and accessible routes. Built with my team from C.F.P. Juan XXIII, with dark and colour-blindness modes.",
            award_cta: 'Explore full case study',
            about_heading: 'From educator to software developer',
            projects_heading: 'Selected projects',
            stack_heading: 'Tech stack I build with',
            exp_heading: 'Experience & education',
            contact_heading: "Let's talk about your next project",
            cta_send: 'Send message'
        }
    };

    var lang = 'es';
    try { if (localStorage.getItem('lang') === 'en') { lang = 'en'; } } catch (e) { }

    function applyLang() {
        html.setAttribute('lang', lang);
        document.querySelectorAll('[data-lang-label]').forEach(function (el) { el.textContent = lang.toUpperCase(); });
        document.querySelectorAll('[data-i18n]').forEach(function (el) {
            var text = i18n[lang][el.getAttribute('data-i18n')];
            if (text) { el.textContent = text; }
        });
    }
    // El texto original ya está en español; solo reaplicamos si el usuario eligió inglés.
    if (lang === 'en') { applyLang(); }

    document.querySelectorAll('[data-lang-toggle]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            lang = lang === 'es' ? 'en' : 'es';
            try { localStorage.setItem('lang', lang); } catch (e) { }
            applyLang();
        });
    });
})();
