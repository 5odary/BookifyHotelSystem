document.addEventListener("DOMContentLoaded", () => {
  const banner = document.querySelector(".page-header-banner-section");

  // إضافة فئة تظهر المحتوى ببطء
  setTimeout(() => {
    banner.style.opacity = "1";
  }, 100);

  // إضافة التنسيق اللازم في CSS لتفعيل الحركة التدريجية
  banner.style.transition = "opacity 1s ease-in-out";
  banner.style.opacity = "0";

  console.log("Page Header Banner loaded with fade-in effect.");
});

document.addEventListener("DOMContentLoaded", () => {
  const blogCards = document.querySelectorAll(".blog-card");

  blogCards.forEach((card) => {
    // إضافة مستمع للنقر على كامل البطاقة
    card.addEventListener("click", (event) => {
      // منع النقر على زر القراءة إذا ضغط عليه مباشرة
      if (event.target.closest(".read-more-btn")) {
        return;
      }

      // في حالة النقر على أي مكان آخر في البطاقة
      const link = card.querySelector(".read-more-btn");
      if (link) {
        console.log(`Navigating to: ${link.href}`);
        // يمكنك تفعيل التوجيه للمقال عن طريق:
        // window.location.href = link.href;
      }
    });

    console.log("Blog cards are ready for interaction.");
  });
});
