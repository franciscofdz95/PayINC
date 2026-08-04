var Paysafe = {

    /* parameters

    -- always required:
    merchantid      (integer)

    -- required for credit cards
    cardnumber      (integer or alphanumeric string (if encrypted))
    cvv2            (integer)
    expmonth        (zero padded string) (ie, 03 for March, 11 for November)
    expyear         (zero padded string) (ie, 02 for 2002, 12 for 2012)

    -- required for ach
    accountnumber   (integer)
    routingnumber   (integer)

    */

    createToken: function (myargs, callback) {

        var myCardNumber = (myargs.cardnumber) ? String(myargs.cardnumber) : "";

        
        /* if length is greater than 16, then we assume it's encrypted, because its above the length of a normal card. */
        var myEncryptedCardNumber = "";
        if (myCardNumber.length > 16) 
        {
            myEncryptedCardNumber = myCardNumber;
        }

        var myCVV2 = (myargs.cvv2) ? String(myargs.cvv2) : "";
        var myAccountNumber = (myargs.accountnumber) ? String(myargs.accountnumber) : "";
        var myRoutingNumber = (myargs.routingnumber) ? String(myargs.routingnumber) : "";
        var myCustomerID = (myargs.customerid) ? String(myargs.customerid) : "";

        var myExpirationDateMMYY = "";
        if (myargs.expmonth && myargs.expyear) {
            myExpirationDateMMYY = String(myargs.expmonth) + String(myargs.expyear);
        }

        $.ajax({
            type: "POST",
            dataType: "jsonp",
            cache: false,
            url: "https://webservice.paymentxp.com/wh/GetToken.aspx?format=json",
            data: {
                MerchantID: myargs.merchantid,
                CardNumber: myCardNumber,
                ExpirationDateMMYY: myExpirationDateMMYY,
                CVV2: myCVV2,
                AccountNumber: myAccountNumber,
                RoutingNumber: myRoutingNumber,
                CustomerID: myCustomerID,
                EncryptedCardNumber: myEncryptedCardNumber
            }
        }).done(function (msg) {
            if (callback && typeof (callback) === "function") {
                callback(msg.Token, msg.StatusID);
            }
        }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
            alert('An Ajax error occured\ntextStatus = ' + textStatus + '\nerrorThrown = ' + errorThrown + '\nstatus = ' + XMLHttpRequest.status);
        });
    }

};