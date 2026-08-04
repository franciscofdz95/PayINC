using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;

namespace PaymentXP.WebControls.DropDowns
{
    public class StateDropDown : DropDownList
    {       
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);            

            this.Items.Add(new ListItem("Select a state...", "-1"));
            this.Items.Add(new ListItem("Alabama", "AL"));
            this.Items.Add(new ListItem("Alaska", "AK"));
            this.Items.Add(new ListItem("Arizona", "AZ"));
            this.Items.Add(new ListItem("Arkansas", "AR"));
            this.Items.Add(new ListItem("California", "CA"));
            this.Items.Add(new ListItem("Colorado", "CO"));
            this.Items.Add(new ListItem("Connecticut", "CT"));
            this.Items.Add(new ListItem("Delaware", "DE"));
            this.Items.Add(new ListItem("District of Columbia", "DC"));
            this.Items.Add(new ListItem("Florida", "FL"));
            this.Items.Add(new ListItem("Georgia", "GA"));
            this.Items.Add(new ListItem("Hawaii", "HI"));
            this.Items.Add(new ListItem("Iowa", "IA"));
            this.Items.Add(new ListItem("Idaho", "ID"));
            this.Items.Add(new ListItem("Illinois", "IL"));
            this.Items.Add(new ListItem("Indiana", "IN"));
            this.Items.Add(new ListItem("Kansas", "KS"));
            this.Items.Add(new ListItem("Kentucky", "KY"));
            this.Items.Add(new ListItem("Louisiana", "LA"));
            this.Items.Add(new ListItem("Maine", "ME"));
            this.Items.Add(new ListItem("Maryland", "MD"));
            this.Items.Add(new ListItem("Masschusetts", "MA"));
            this.Items.Add(new ListItem("Michigan", "MI"));
            this.Items.Add(new ListItem("Minnesota", "MN"));
            this.Items.Add(new ListItem("Missouri", "MO"));
            this.Items.Add(new ListItem("Mississippi", "MS"));
            this.Items.Add(new ListItem("Montana", "MT"));
            this.Items.Add(new ListItem("Nebraska", "NE"));
            this.Items.Add(new ListItem("Nevada", "NV"));
            this.Items.Add(new ListItem("New Hampshire", "NH"));
            this.Items.Add(new ListItem("New Jersey", "NJ"));
            this.Items.Add(new ListItem("New Mexico", "NM"));
            this.Items.Add(new ListItem("New York", "NY"));
            this.Items.Add(new ListItem("North Carolina", "NC"));
            this.Items.Add(new ListItem("North Dakota", "ND"));
            this.Items.Add(new ListItem("Ohio", "OH"));
            this.Items.Add(new ListItem("Oklahoma", "OK"));
            this.Items.Add(new ListItem("Oregon", "OR"));
            this.Items.Add(new ListItem("Pennsylvania", "PA"));
            this.Items.Add(new ListItem("Rhode Island", "RI"));
            this.Items.Add(new ListItem("South Carolina", "SC"));
            this.Items.Add(new ListItem("South Dakota", "SD"));
            this.Items.Add(new ListItem("Tennessee", "TN"));
            this.Items.Add(new ListItem("Texas", "TX"));
            this.Items.Add(new ListItem("Utah", "UT"));
            this.Items.Add(new ListItem("Vermont", "VT"));
            this.Items.Add(new ListItem("Virginia", "VA"));
            this.Items.Add(new ListItem("Washington", "WA"));
            this.Items.Add(new ListItem("West Virginia", "WV"));
            this.Items.Add(new ListItem("Wisconsin", "WI"));
            this.Items.Add(new ListItem("Wyoming", "WY"));
        }

    }
}
