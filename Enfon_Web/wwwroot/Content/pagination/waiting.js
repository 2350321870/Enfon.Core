/// <reference path="jquery-1.8.3" />
/// <reference path="jquery-ui-1.9.2" />
$.widget("custom.unfocusedDialog.js", $.ui.dialog, {
    options: {
        setFocus: false
    },

    open: function () {
        if (this._isOpen) {
            return;
        }

        var hasFocus,
			options = this.options,
			uiDialog = this.uiDialog;

        this._size();
        this._position(options.position);
        uiDialog.show(options.show);
        this.overlay = options.modal ? new $.ui.dialog.overlay(this) : null;
        this.moveToTop(true);

        // set focus to the first tabbable element in the content area or the first button
        // if there are no tabbable elements, set focus on the dialog itself
        if (options.setFocus) {
            hasFocus = this.element.find(":tabbable");
            if (!hasFocus.length) {
                hasFocus = this.uiDialogButtonPane.find(":tabbable");
                if (!hasFocus.length) {
                    hasFocus = uiDialog;
                }
            }
            hasFocus.eq(0).focus();
        }
        this._isOpen = true;
        this._trigger("open");

        return this;
    }
});

$(document).ready(function () {
    $(document.body).append('<div id="waitingScreen"><img src="/Content/Img/loading.gif" />请稍候...</div>')

    // create the loading window and set autoOpen to false
    $("#waitingScreen").unfocusedDialog({
        autoOpen: false,
//        dialogClass: "waitingScreenWindow",
        closeOnEscape: false,
        draggable: false,
        width: 200,
        minHeight: 100,
        modal: true,
        buttons: {},
        resizable: false,
        open: function () {
            // scrollbar fix for IE
            $('body').css('overflow', 'hidden');
        },
        close: function () {
            // reset overflow
            $('body').css('overflow', 'auto');
        }
    }).siblings('.ui-dialog-titlebar').remove();
});

function ShowWaiting(option) {
    if (!$("#waitingScreen").unfocusedDialog('isOpen')) {
        $("#waitingScreen").unfocusedDialog('open');
    };
};

function HideWaiting() {
    $("#waitingScreen").unfocusedDialog('close');
};
