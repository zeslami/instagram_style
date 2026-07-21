

document.addEventListener("DOMContentLoaded", function () {
    // فقط کاروسل های داخل پست‌ها هدف قرار داده می‌شوند
    document.querySelectorAll('.post .owl-carousel').forEach(function (carousel) {
        $(carousel).owlCarousel({
            items: 1,        // یک آیتم در هر لحظه
            loop: true,      // رفت و برگشت بی‌پایان
            margin: 10,      // فاصله بین آیتم‌ها
            nav: true,       // دکمه‌های قبلی/بعدی
            dots: true,      // نقطه‌های زیر اسلایدر
            autoplay: false  // پخش خودکار غیرفعال
        });
    });
});
