let btn = document.getElementById("animatedLogoutBtn");

btn.addEventListener("click", () => {
    btn.classList.add("clicked");

    setTimeout(() => {
        btn.classList.add("anim1");
    }, 300);

    setTimeout(() => {
        btn.classList.add("anim2");
    }, 900);

    setTimeout(() => {
        btn.classList.add("logged-out");
        btn.querySelector(".btn-text").textContent = "Logged Out";
        document.getElementById("logoutForm").submit();
    }, 2500);
});
