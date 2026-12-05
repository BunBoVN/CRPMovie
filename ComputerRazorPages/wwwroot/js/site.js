(function () {
    'use strict';
    const getEl = (id) => document.getElementById(id);
    let progressInterval = null;

    // Danh sách câu thơ/slogan của em
    const slogans = [
        'Ngồi lại, thưởng thức từng khung hình.',
        'Âm thanh, ánh sáng và ký ức.',
        'Mở cửa rạp trong tích tắc.',
        'Đang nhóm những khung hình cho bạn...',
        'Chờ một lát để câu chuyện bắt đầu.'
    ];

    function startLoading(callback) {
        const loader = getEl('page-loader');
        const bar = getEl('loader-bar');
        const pct = getEl('loader-percent');
        const sloganEl = getEl('loader-slogan');

        if (!loader) return;

        // Reset và chọn câu thơ ngẫu nhiên
        if (bar) bar.style.width = '0%';
        if (pct) pct.innerText = '0%';
        if (sloganEl) sloganEl.innerText = slogans[Math.floor(Math.random() * slogans.length)];
        
        loader.classList.add('active');

        let p = 0;
        clearInterval(progressInterval);
        progressInterval = setInterval(() => {
            p += Math.floor(Math.random() * 10) + 7; 
            if (p >= 100) {
                p = 100;
                clearInterval(progressInterval);
                if (bar) bar.style.width = '100%';
                if (pct) pct.innerText = '100%';
                setTimeout(callback, 350); 
            } else {
                if (bar) bar.style.width = p + '%';
                if (pct) pct.innerText = p + '%';
            }
        }, 50);
    }

    window.addEventListener('pageshow', () => {
        const loader = getEl('page-loader');
        if (loader) loader.classList.remove('active');
    });

    document.addEventListener('click', (e) => {
        const a = e.target.closest('a');
        if (!a || !a.href || a.target === '_blank' || a.href.includes('#')) return;
        if (a.hostname !== window.location.hostname) return;
        e.preventDefault();
        startLoading(() => { window.location.href = a.href; });
    }, true);

    document.addEventListener('submit', (e) => {
        if (e.target.method.toLowerCase() === 'get' || !e.target.enctype.includes('multipart')) {
            e.preventDefault();
            startLoading(() => { e.target.submit(); });
        }
    }, true);
})();