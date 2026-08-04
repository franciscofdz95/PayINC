using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;


/// <summary>
/// Summary description for ListHandler
/// </summary>

public static class ListHandler
{
    public static ListItem GetListItem(ListControl lst, string strValue)
    {
        ListItem item = null;

        for (int i = 0; i < lst.Items.Count; i++)
        {
            item = lst.Items[i];
            if (item.Value == strValue)
            {
                break;
            }
        }

        return item;
    }

    /// <summary>
    /// Sets the List Control to strVal if it exists.
    /// </summary>
    /// <param name="lst"></param>
    /// <param name="strValue"></param>
    public static void ListFindItem(ListControl lst, string strValue)
    {
        lst.SelectedIndex = -1;

        for (int i = 0; i < lst.Items.Count; i++)
        {
            ListItem item = lst.Items[i];
            if (item.Value.ToUpper() == strValue.ToUpper())
            {
                lst.SelectedIndex = i;
                break;
            }
        }
    }

    public static string GetListSelectedItemValues(ListControl lst)
    {
        string list = string.Empty;

        foreach (ListItem item in lst.Items)
        {
            if (item.Selected && item.Value != "-1")
                list += item.Value + ",";
        }

        if (list != string.Empty)
            list = list.Substring(0, list.Length - 1);

        return list;
    }

    public static void SetListSelectedItemValues(ListControl lst, string SelectedList)
    {
        string[] items = SelectedList.Split(new char[] { ',' });

        lst.ClearSelection();
        foreach (string item in items)
        {
            if (!string.IsNullOrEmpty(item)) // ignore trailing or preceding comma's.
            {
                foreach (ListItem i in lst.Items)
                {
                    if (i.Value == item)
                        i.Selected = true;
                }
            }
        }
    }
}
