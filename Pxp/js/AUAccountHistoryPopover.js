var AUAccountHistoryPopover = {

    init: function (tbIcon, card_token_id, merchant_id) {

        var gettable = function () {
            var myret = "default";
            $.ajax({
                type: "POST",
                url: "../ajax/GetCardHistory.asmx/GetHistory",
                data: "{CardTokenID:" + card_token_id + ", MerchantID:" + merchant_id + "}",
                contentType: "application/json; charset=utf-8",
                async: false,
                dataType: "json",
                success: function (msg) {

                    var table = $('<table></table>');

                    //alert($(table).html());

                    var obj = $.parseJSON(msg.d);

                    table.append("<tr><th>CardNumber</th><th>Exp Date</th><th>Response Date</th><th>Update Type</th><th>Response Status</th></tr>");
                    
                    if (obj != null && obj.length > 0) {
                        $.each(obj, function (index, item) {
                            table.append("<tr><td>" + item.CardNumber + "</td><td>" + item.CardExp + "</td><td>" + item.ResponseDate + "</td><td>" + item.UpdateType + "</td><td>" + item.ResponseStatus + "</td></tr>");
                        });
                    } else {
                        table.append("<tr><td colspan='5'>No update history for this card.</td></tr>");
                    }

                    //myret = "i am cool";
                    myret = "<table class='AUCardHistory'>" + table.html() + "</table>";

                },
                error: function (request, error) {
                    //console.log(arguments);
                    //alert(" Can't do because: " + error);
                }
            });

            return myret;

        };


        var $btn2 = $(tbIcon);
        $btn2.data('state', 'hover');

        var enterShow = function () {
            if ($btn2.data('state') === 'hover') {
                $btn2.popover('show');
            }
        };
        var exitHide = function () {
            if ($btn2.data('state') === 'hover') {
                $btn2.popover('hide');
            }
        };

      

        $btn2.popover({
            html: true,
            title: "Credit Card History (Update XP)",
            content: gettable,
            placement: 'top',
            trigger: 'manual'
        })
            .on('mouseenter', enterShow)
            .on('mouseleave', exitHide);


    }

};