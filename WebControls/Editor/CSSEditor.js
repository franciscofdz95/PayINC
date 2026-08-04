CSSEditor = {
    loadedSelector: "",
    previewHTML: [],
    style: [],
    displayCSS: function () {
        if ($("#currentStyling").length < 1)
            $("head").append("<style id=\"currentStyling\"></style>");

        $("#currentStyling").text("");
        $("#currentStyling").text(this.getCSSString());
    },
    getCSSString: function () {
        var string = "";

        for (var key in this.style)
            if (this.style.hasOwnProperty(key))
                string += key + "\n{\n" + this.style[key] + "\n}\n";

        return string;
    },
    getCString: function () {
        var string = "";
        var color = "";

        for (var key in this.style) {
            if (this.style.hasOwnProperty(key)) {
                string += key + "\n{\n" + this.style[key] + "\n}\n";
            }
        }

        return string;
    },
    openDialog: function (selector) {
        this.loadedSelector = selector;
        $("#editorDialog").dialog("open");

        if (this.loadedSelector.length > 0) {
            $("#cssBox").val(this.style[this.loadedSelector]);
            $("#previewBox").html(this.previewHTML[this.loadedSelector]);
            CSSEditor.saveToHidden();
            CSSEditor.displayCSS();
        }
    },
    saveToHidden: function () {
        $(".hiddenCSS:first").val(CSSEditor.getCSSString());
    },
    saveToColorHidden: function () {
        $(".hdnColor:first").val(CSSEditor.getCString());
    },
    openColor: function (color, selector) {
        this.loadedSelector = selector

        if (this.loadedSelector.length > 0) {
            var element = this.style[this.loadedSelector].split(";");
            var elem = this.style[this.loadedSelector];
            var i = 0; var str = "";

            for (i = 0; i < element.length; i++) {
                str = element[i];
                if (str.indexOf("background") != -1 || str.indexOf("background-color") != -1) {
                    elem = elem.replace(str, "\nbackground-color: " + color);
                    break;
                }
            }

            if (elem == this.style[this.loadedSelector] && (str.indexOf("background") == -1 || str.indexOf("background-color") == -1)) {
                elem = elem + "background-color: " + color;
            }

            //            $(".css-editor-customize").each(function () {
            //                if ($(this).attr("disabled") != true) {
            //                    if ($(this).attr("customize") == this.loadedSelector) {            
            this.style[this.loadedSelector] = elem;
            CSSEditor.saveToHidden();
            //                    }
            //                }
            //            });
        }
    }
};

$(document).ready(function () {

    $("#editorDialog").dialog({ autoOpen: false, width: 500, resizable: false, position: 'right' });

    $(".css-editor-customize").on("click",function () {
        if ($(this).attr("disabled") != true)
            CSSEditor.openDialog($(this).attr("customize"));
    });

    $("#cssBox").keyup(function () {
        if (CSSEditor.loadedSelector.length > 0) {
            CSSEditor.style[CSSEditor.loadedSelector] = $(this).val();
            CSSEditor.displayCSS();
        }
    });

    $('.css-editor-Image').on("click",function () {
        $(this).css("cursor", "pointer");
        if ($(this).attr("disabled") != true) {
            CSSEditor.openColor($(this).attr("value"), $(this).attr("customize"));
            $(".css-editor-Image").each(function () {
                $(this).addClass("css-editor-Image");
            });
            $(this).addClass("css-editor-Image Imageactive");
        }

    });
});

//function SelectImage() {
//    $(".css-editor-customize").each(function () {
//        if ($(this).attr("disabled") != true) {
//            var selector = $(this).attr("customize");

//            if (CSSEditor.style[selector] != 'undefined') {
//                var element = CSSEditor.style[selector].split(";");
//                var str = ""; var color = "";

//                for (i = 0; i < element.length; i++) {
//                    str = element[i];
//                    if (str.indexOf("color") != -1) {
//                        str = str.split(":");
//                        color = str[1];
//                    }
//                }

//                if (color != "") {
//                    $(".css-editor-Image").each(function () {
//                        if ($(this).attr("value") == color)
//                            $(this).addClass("css-editor-Image Imageactive");
//                        else
//                            $(this).addClass("css-editor-Image");
//                    });
//                }
//            }
//        }
//    });
//}