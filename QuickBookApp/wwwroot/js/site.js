// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Function to set cookie
function setCookie(name, value, days) {
    const date = new Date();
    date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
    const expires = "expires=" + date.toUTCString();
    document.cookie = name + "=" + value + ";" + expires + ";path=/";
}

function getCookie(name) {
    const cname = name + "=";
    const decodedCookie = decodeURIComponent(document.cookie);
    const ca = decodedCookie.split(';');
    for (let i = 0; i < ca.length; i++) {
        let c = ca[i];
        while (c.charAt(0) == ' ') { c = c.substring(1); }
        if (c.indexOf(cname) == 0) { return c.substring(cname.length, c.length); }
    }
    return "";
}
document.addEventListener('DOMContentLoaded', () => {

    const toggleSwitch = document.querySelector('#theme-toggle');

    if (!toggleSwitch) return;

    const savedTheme = getCookie("theme") || "light";

    document.documentElement.setAttribute('data-theme', savedTheme);

    toggleSwitch.checked = savedTheme === "dark";

    toggleSwitch.addEventListener('change', function () {
        const newTheme = this.checked ? "dark" : "light";

        document.documentElement.setAttribute('data-theme', newTheme);
        setCookie("theme", newTheme, 30);
    });

});
