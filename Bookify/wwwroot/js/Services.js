document.addEventListener("DOMContentLoaded", () => {
  const title = document.querySelector(".page-main-title");
  const breadcrumb = document.querySelector(".breadcrumb-links");

  // إضافة فئة لتحريك العناصر بعد تحميل الصفحة
  if (title) title.classList.add("loaded-state");
  if (breadcrumb) breadcrumb.classList.add("loaded-state");

  console.log("Page Header Banner loaded.");
});

/* ملاحظة: لكي يعمل هذا الكود، ستحتاج إلى إضافة CSS لتحريك العناصر (Animation CSS) */

document.addEventListener("DOMContentLoaded", () => {
  const serviceCards = document.querySelectorAll(".service-card");

  serviceCards.forEach((card) => {
    // عند النقر على أي بطاقة
    card.addEventListener("click", () => {
      // 1. إزالة حالة الاختيار (.selected-card) من جميع البطاقات أولاً
      serviceCards.forEach((c) => {
        c.classList.remove("selected-card");
      });

      // 2. إضافة حالة الاختيار (.selected-card) للبطاقة التي تم النقر عليها
      card.classList.add("selected-card");

      // يمكنك هنا تخزين الخدمة المختارة لإرسالها مع أي نموذج أو طلب لاحق
      const selectedService =
        card.getAttribute("data-service") ||
        card.querySelector(".services-card-title-service")?.textContent;
      console.log(`تم اختيار الخدمة: ${selectedService}`);
    });

    // 3. (اختياري) تفعيل أول بطاقة افتراضياً عند تحميل الصفحة
    // إذا أردت أن تبدأ الصفحة ببطاقة خضراء مختارة
    // serviceCards[0].classList.add('selected-card');
  });
});
