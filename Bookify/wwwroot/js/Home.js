document.addEventListener("DOMContentLoaded", () => {
  const header = document.querySelector(".header");

  // إضافة تأثير تغيير الخلفية لشريط التنقل عند التمرير
  window.addEventListener("scroll", () => {
    if (window.scrollY > 50) {
      // جعل الخلفية شفافة قليلاً أثناء التمرير وإضافة ظل
      header.style.backgroundColor = "rgba(26, 26, 26, 0.95)";
      header.style.boxShadow = "0 2px 5px rgba(0, 0, 0, 0.2)";
    } else {
      // العودة إلى اللون الأصلي عند التوقف عن التمرير
      header.style.backgroundColor = "var(--bg-dark)";
      header.style.boxShadow = "none";
    }
  });

  // يمكنك إضافة منطق JavaScript هنا للتعامل مع قوائم "Pages" و "Services" المنسدلة
});
document.addEventListener("DOMContentLoaded", () => {
  // ... (بقية الكود السابق إذا كان موجودًا) ...

  // #################################################
  // 1. منطق تبديل الأسعار (MONTHLY/YEARLY)
  // #################################################
  const monthlyBtn = document.querySelector(".toggle-btn.monthly");
  const yearlyBtn = document.querySelector(".toggle-btn.yearly");
  const priceValueElements = document.querySelectorAll(".price-value");
  const periodElements = document.querySelectorAll(".price-period");

  // الدالة المسؤولة عن تحديث الأسعار والفترات
  function updatePricing(isMonthly) {
    priceValueElements.forEach((priceEl) => {
      const newPrice = isMonthly
        ? priceEl.dataset.monthly
        : priceEl.dataset.yearly;

      // تحديث قيمة السعر
      priceEl.textContent = `$${parseFloat(newPrice).toFixed(2)}`;
    });

    periodElements.forEach((periodEl) => {
      // تحديث الفترة (monthly/yearly)
      periodEl.textContent = isMonthly ? "/ monthly" : "/ yearly";
    });

    // تحديث حالة الأزرار
    if (isMonthly) {
      monthlyBtn.classList.add("active");
      yearlyBtn.classList.remove("active");
    } else {
      monthlyBtn.classList.remove("active");
      yearlyBtn.classList.add("active");
    }
  }

  // إضافة مستمعي الأحداث للأزرار
  if (monthlyBtn && yearlyBtn) {
    monthlyBtn.addEventListener("click", () => updatePricing(true));
    yearlyBtn.addEventListener("click", () => updatePricing(false));

    // التأكد من عرض الأسعار الشهرية عند التحميل
    updatePricing(true);
  }

  // #################################################
  // 2. منطق اختيار الباقة (Buy Package)
  // #################################################
  const buyPackageBtns = document.querySelectorAll(".buy-package-btn");

  buyPackageBtns.forEach((btn) => {
    btn.addEventListener("click", (e) => {
      e.preventDefault(); // منع الانتقال لصفحة أخرى

      const planName = btn.dataset.planName;

      // تحديد فترة الاشتراك الحالية (شهري أو سنوي)
      const currentPeriod =
        monthlyBtn && monthlyBtn.classList.contains("active")
          ? "شهرية"
          : "سنوية";

      // رسالة التنبيه التي تظهر للمستخدم
      alert(`
            ✅ تم اختيار الباقة بنجاح!
            
            اسم الباقة: ${planName} Plan
            فترة الاشتراك: ${currentPeriod}
            
            (يُفترض أن يتم هنا توجيهك لصفحة الدفع)
            `);
    });
  });
});
