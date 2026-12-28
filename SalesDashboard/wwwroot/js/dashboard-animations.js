/**
 * SalesDashboard UI & GSAP Animation Engine
 * Provides buttery-smooth entrance animations, counter counting up,
 * interactive card tilts, flying add-to-cart orbs, toast alerts, and confetti celebrations.
 */

(function () {
    const DashboardAnimations = {
        // Initialize all animations on a page or container
        initPage: function (container) {
            const root = container ? (typeof container === 'string' ? document.querySelector(container) : container) : document;
            if (!root) return;

            // 1. Hero element entrance
            const heroElements = root.querySelectorAll('.gsap-hero');
            if (heroElements.length > 0 && window.gsap) {
                gsap.fromTo(heroElements, 
                    { opacity: 0, y: 25 },
                    { opacity: 1, y: 0, duration: 0.7, stagger: 0.12, ease: "power3.out" }
                );
            }

            // 2. Staggered Cards entrance
            const cards = root.querySelectorAll('.gsap-card:not(.gsap-animated)');
            if (cards.length > 0 && window.gsap) {
                cards.forEach(c => c.classList.add('gsap-animated'));
                gsap.fromTo(cards,
                    { opacity: 0, y: 20, scale: 0.98 },
                    { opacity: 1, y: 0, scale: 1, duration: 0.55, stagger: 0.08, ease: "back.out(1.2)" }
                );
            }

            // 3. Staggered Table Rows or List Items
            const listItems = root.querySelectorAll('.gsap-stagger-item:not(.gsap-animated)');
            if (listItems.length > 0 && window.gsap) {
                listItems.forEach(i => i.classList.add('gsap-animated'));
                gsap.fromTo(listItems,
                    { opacity: 0, x: -12 },
                    { opacity: 1, x: 0, duration: 0.4, stagger: 0.04, ease: "power2.out" }
                );
            }

            // 4. Animate counters
            this.animateCounters(root);
        },

        // Animate count-up numbers in KPI cards
        animateCounters: function (container) {
            if (!window.gsap) return;
            const root = container ? (typeof container === 'string' ? document.querySelector(container) : container) : document;
            if (!root) return;
            const counters = root.querySelectorAll('[data-counter-target]');

            counters.forEach(el => {
                const targetAttr = el.getAttribute('data-counter-target');
                if (targetAttr === null || targetAttr === '') return;
                const targetVal = parseFloat(targetAttr) || 0;

                const lastVal = el._lastAnimatedVal;
                // If already animated to this exact target, don't restart animation
                if (lastVal !== undefined && lastVal === targetVal) {
                    return;
                }

                el._lastAnimatedVal = targetVal;
                const prefix = el.getAttribute('data-counter-prefix') || '';
                const suffix = el.getAttribute('data-counter-suffix') || '';
                const decimals = parseInt(el.getAttribute('data-counter-decimals') || '0', 10);

                const startVal = lastVal !== undefined ? lastVal : 0;
                const obj = { val: startVal };

                gsap.to(obj, {
                    val: targetVal,
                    duration: 1.2,
                    ease: "power2.out",
                    onUpdate: function () {
                        let formatted;
                        if (decimals > 0) {
                            formatted = obj.val.toLocaleString('en-US', {
                                minimumFractionDigits: decimals,
                                maximumFractionDigits: decimals
                            });
                        } else {
                            formatted = Math.round(obj.val).toLocaleString('en-US');
                        }
                        el.textContent = `${prefix}${formatted}${suffix}`;
                    }
                });
            });
        },

        // Trigger bouncy pulse on any element (e.g. cart badge)
        pulseElement: function (selectorOrEl) {
            if (!window.gsap) return;
            const el = typeof selectorOrEl === 'string' ? document.querySelector(selectorOrEl) : selectorOrEl;
            if (!el) return;

            gsap.timeline()
                .to(el, { scale: 1.35, duration: 0.15, ease: "back.out(2)" })
                .to(el, { scale: 1, duration: 0.25, ease: "power2.out" });
        },

        // Flying particle / orb effect when item is added to cart
        flyToCart: function (buttonEl) {
            if (!window.gsap || !buttonEl) return;
            const cartBtn = document.querySelector('#nav-cart-btn') || document.querySelector('a[href="cart"]');
            if (!cartBtn) return;

            const btnRect = buttonEl.getBoundingClientRect();
            const cartRect = cartBtn.getBoundingClientRect();

            // Create flying dot
            const orb = document.createElement('div');
            orb.className = 'cart-fly-orb';
            orb.style.position = 'fixed';
            orb.style.zIndex = '9999';
            orb.style.left = `${btnRect.left + btnRect.width / 2}px`;
            orb.style.top = `${btnRect.top + btnRect.height / 2}px`;
            orb.style.width = '16px';
            orb.style.height = '16px';
            orb.style.borderRadius = '50%';
            orb.style.backgroundColor = '#965d34';
            orb.style.boxShadow = '0 0 14px #c97a3e, 0 0 24px rgba(201, 122, 62, 0.6)';
            orb.style.pointerEvents = 'none';
            document.body.appendChild(orb);

            gsap.to(orb, {
                x: cartRect.left + cartRect.width / 2 - (btnRect.left + btnRect.width / 2),
                y: cartRect.top + cartRect.height / 2 - (btnRect.top + btnRect.height / 2),
                scale: 0.4,
                opacity: 0.7,
                duration: 0.65,
                ease: "power2.inOut",
                onComplete: () => {
                    orb.remove();
                    this.pulseElement(cartBtn);
                }
            });
        },

        // Confetti celebration cannon for successful order or checkout
        celebrateSuccess: function () {
            if (typeof confetti === 'function') {
                const count = 200;
                const defaults = {
                    origin: { y: 0.7 }
                };

                function fire(particleRatio, opts) {
                    confetti(Object.assign({}, defaults, opts, {
                        particleCount: Math.floor(count * particleRatio)
                    }));
                }

                fire(0.25, {
                    spread: 26,
                    startVelocity: 55,
                    colors: ['#78350f', '#965d34', '#c97a3e']
                });
                fire(0.2, {
                    spread: 60,
                    colors: ['#f59e0b', '#d97706', '#b45309']
                });
                fire(0.35, {
                    spread: 100,
                    decay: 0.91,
                    scalar: 0.8,
                    colors: ['#78350f', '#e29d62', '#fef3c7']
                });
                fire(0.1, {
                    spread: 120,
                    startVelocity: 25,
                    decay: 0.92,
                    colors: ['#2d6a4f', '#c97a3e', '#78350f']
                });
                fire(0.1, {
                    spread: 120,
                    startVelocity: 45
                });
            }
        },

        // Toast notifications
        showToast: function (title, message, type = 'success') {
            let container = document.getElementById('gsap-toast-container');
            if (!container) {
                container = document.createElement('div');
                container.id = 'gsap-toast-container';
                container.className = 'toast-container-custom';
                document.body.appendChild(container);
            }

            const toast = document.createElement('div');
            toast.className = `modern-toast toast-${type}`;
            
            const iconMap = {
                success: '<i class="bi bi-check-circle-fill text-success"></i>',
                error: '<i class="bi bi-exclamation-triangle-fill text-danger"></i>',
                info: '<i class="bi bi-info-circle-fill text-info"></i>',
                warning: '<i class="bi bi-exclamation-circle-fill text-warning"></i>'
            };

            toast.innerHTML = `
                <div class="toast-icon">${iconMap[type] || iconMap.info}</div>
                <div class="toast-body-custom">
                    <div class="toast-title">${title}</div>
                    <div class="toast-msg">${message}</div>
                </div>
                <button class="toast-close-btn" aria-label="Close">&times;</button>
                <div class="toast-progress"></div>
            `;

            container.appendChild(toast);

            toast.querySelector('.toast-close-btn').addEventListener('click', () => {
                dismissToast(toast);
            });

            if (window.gsap) {
                gsap.fromTo(toast,
                    { opacity: 0, x: 50, scale: 0.9 },
                    { opacity: 1, x: 0, scale: 1, duration: 0.35, ease: "back.out(1.5)" }
                );

                const progressBar = toast.querySelector('.toast-progress');
                gsap.to(progressBar, {
                    width: '0%',
                    duration: 3.5,
                    ease: "linear",
                    onComplete: () => dismissToast(toast)
                });
            } else {
                setTimeout(() => dismissToast(toast), 3500);
            }

            function dismissToast(el) {
                if (!el || !el.parentNode) return;
                if (window.gsap) {
                    gsap.to(el, {
                        opacity: 0,
                        x: 60,
                        scale: 0.9,
                        duration: 0.25,
                        ease: "power2.in",
                        onComplete: () => el.remove()
                    });
                } else {
                    el.remove();
                }
            }
        }
    };

    // Expose globally
    window.DashboardAnimations = DashboardAnimations;

    // Automatic observer to trigger animations when Blazor renders changes
    let debounceTimer;
    const observer = new MutationObserver((mutations) => {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => {
            DashboardAnimations.initPage();
        }, 80);
    });

    document.addEventListener('DOMContentLoaded', () => {
        DashboardAnimations.initPage();
        observer.observe(document.body, { childList: true, subtree: true, attributes: true, attributeFilter: ['data-counter-target'] });
    });

    // Also listen to Blazor enhanced navigation events
    window.addEventListener('popstate', () => {
        setTimeout(() => DashboardAnimations.initPage(), 150);
    });

    // Close mobile navbar on link click or outside click
    document.addEventListener('click', (e) => {
        const nav = document.getElementById('navbarContent');
        const toggler = document.querySelector('.navbar-toggler');
        if (!nav || !nav.classList.contains('show')) return;

        // If clicking a link or button inside the nav menu, close it
        if (e.target.closest('#navbarContent .nav-link') || e.target.closest('#navbarContent a.btn') || e.target.closest('#navbarContent button')) {
            if (window.bootstrap && bootstrap.Collapse) {
                bootstrap.Collapse.getOrCreateInstance(nav, { toggle: false }).hide();
            } else {
                nav.classList.remove('show');
            }
            if (toggler) {
                toggler.setAttribute('aria-expanded', 'false');
                toggler.classList.add('collapsed');
            }
            return;
        }

        // If clicking outside both navbarContent and the toggler, close it
        if (!e.target.closest('#navbarContent') && !e.target.closest('.navbar-toggler')) {
            if (window.bootstrap && bootstrap.Collapse) {
                bootstrap.Collapse.getOrCreateInstance(nav, { toggle: false }).hide();
            } else {
                nav.classList.remove('show');
            }
            if (toggler) {
                toggler.setAttribute('aria-expanded', 'false');
                toggler.classList.add('collapsed');
            }
        }
    });
})();
