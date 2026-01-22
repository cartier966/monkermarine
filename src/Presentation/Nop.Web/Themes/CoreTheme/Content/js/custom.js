/*!
 * nopAccelerate Core Theme v49.0.0 (http://themes.nopaccelerate.com/themes/nopaccelerate-core-theme/)
 * Copyright 2026 Xcellence-IT.
 * Licensed under LICENSETYPE (http://www.nopaccelerate.com/terms/)
 */

/*Custom js for stick header menu*/
//http://www.jqueryscript.net/menu/Sticky-Navigation-Bar-with-jQuery-Bootstrap.html

$(function () {
    $(window).on('scroll', function () {
        //var navHeight = $("nav.top-menu").height();
        var navHeight = $("div.header").height();
        var navWidth = $("div.header").width();
        ($(window).scrollTop() > navHeight) ? $('.menu-container.menu-dropdown').addClass('goToTop').width(navWidth) : $('.menu-container.menu-dropdown').removeClass('goToTop');
    });

    $("#exit").on('click', function (e) {
        $('.responsive').hide();
        $('.master-wrapper-page').css('margin-top', '0');
        $('.header-links').css('margin-top', '20px');
    });

    /* Custom Style for Collapse Sidebar Box */
    $(".block .title").on('click', function () {
        var e = window, a = 'inner';
        if (!('innerWidth' in window)) {
            a = 'client';
            e = document.documentElement || document.body;
        }

        var result = { width: e[a + 'Width'], height: e[a + 'Height'] };

        if (result.width < 992) {
            $(this).siblings('.listbox').slideToggle('slow');
            $(this).toggleClass("arrow-up-down");
        }
    });
});

$(window).on('resize', function () {
    $(".menu-container.menu-dropdown").width("100%");
});