using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Reflection;

using Infragistics.Web.UI.EditorControls;
using Infragistics.WebUI.WebSchedule;
using Infragistics.WebUI.WebDataInput;

public class FormBinding
{
    /// <summary>
    /// Binds an object's properties to <see cref="Control"/>s with the same ID as the propery name. 
    /// </summary>
    /// <param name="obj">The object whose properties are being bound to forms Controls</param>
    /// <param name="container">The control in which the form Controls reside (usually a Page or ContainerControl)</param>



    public static Control FindFormControl(Control Ctrls, string ControlName)
    {
        foreach (Control Ctrl in Ctrls.Controls)
        {
            if (Ctrl.ID == ControlName)
                return Ctrl;

            if (Ctrl.HasControls())
            {
                Control Ctrl2 = FindFormControl(Ctrl, ControlName);
                if (Ctrl2 != null)
                    return Ctrl2;
            }
        }

        return null;
    }

    public static void BindObjectToControls(object obj, Control container)
    {
        if (obj == null) return;

        // Get the properties of the business object
        //
        Type objType = obj.GetType();
        PropertyInfo[] objPropertiesArray = objType.GetProperties();

        foreach (PropertyInfo prop in objPropertiesArray)
        {
            Control control = FormHandler.FindFormControl(container, prop.Name);
            //Control control = container.FindControl(prop.Name);

            // handle ListControls (DropDownList, CheckBoxList, RadioButtonList)
            //

            if (control != null)
            {
                if (control is ListControl)
                {
                    ListControl listControl = (ListControl)control;
                    listControl.SelectedIndex = -1;
                    string propertyValue = prop.GetValue(obj, null).ToString();
                    ListItem listItem = listControl.Items.FindByValue(propertyValue);
                    if (listItem != null) listItem.Selected = true;

                }
                else if (control is TextBox)
                {
                    TextBox txt = (TextBox)control;
                    txt.Text = prop.GetValue(obj, null).ToString();
                }
                else if (control is HiddenField)
                {
                    HiddenField txt = (HiddenField)control;
                    txt.Value = prop.GetValue(obj, null).ToString();
                }
                else if (control is CheckBox)
                {
                    CheckBox chk = (CheckBox)control;
                    chk.Checked = Convert.ToBoolean(prop.GetValue(obj, null));
                }
                else if (control is WebDateTimeEditor)
                {
                    WebDateTimeEditor txt = (WebDateTimeEditor)control;
                    if (prop.GetValue(obj, null) == null)
                        txt.Value = null;
                    else
                        if (Convert.ToDateTime(prop.GetValue(obj, null)) == DateTime.MinValue)
                            txt.Value = null;
                        else
                            txt.Value = Convert.ToDateTime(prop.GetValue(obj, null));
                }
                else if (control is WebDateChooser)
                {
                    WebDateChooser txt = (WebDateChooser)control;

                    if (string.IsNullOrEmpty(Convert.ToString(prop.GetValue(obj, null))))
                        txt.Value = null;
                    else
                    {
                        if (Convert.ToDateTime(prop.GetValue(obj, null)) == DateTime.MinValue)
                            txt.Value = null;
                        else
                            txt.Value = Convert.ToDateTime(prop.GetValue(obj, null));

                        txt.Value = null;
                    }
                }
                else if (control is WebNumericEditor)
                {
                    WebNumericEditor txt = (WebNumericEditor)control;

                    switch (txt.DataMode)
                    {
                        case NumericDataMode.Int:
                            txt.Value = Convert.ToInt32(prop.GetValue(obj, null));
                            break;
                        default:
                            txt.Value = Convert.ToDecimal(prop.GetValue(obj, null));
                            break;
                    }


                }
                else if (control is WebCurrencyEditor)
                {
                    WebCurrencyEditor txt = (WebCurrencyEditor)control;
                    txt.Value = Convert.ToDecimal(prop.GetValue(obj, null));
                }
                else if (control is WebPercentEditor)
                {
                    WebPercentEditor txt = (WebPercentEditor)control;
                    txt.Value = Convert.ToDecimal(prop.GetValue(obj, null));
                }
                else
                {
                    // get the properties of the control
                    //
                    Type controlType = control.GetType();
                    PropertyInfo[] controlPropertiesArray = controlType.GetProperties();

                    // test for common properties
                    //
                    bool success = false;
                    success = FindAndSetControlProperty(obj, prop, control, controlPropertiesArray, "Checked", typeof(bool));

                    if (!success)
                        success = FindAndSetControlProperty(obj, prop, control, controlPropertiesArray, "SelectedDate", typeof(DateTime));

                    if (!success)
                        success = FindAndSetControlProperty(obj, prop, control, controlPropertiesArray, "Value", typeof(String));

                    if (!success)
                        success = FindAndSetControlProperty(obj, prop, control, controlPropertiesArray, "Text", typeof(String));

                    if (!success)
                        success = FindAndSetControlProperty(obj, prop, control, controlPropertiesArray, "Value", typeof(object));
                }
            }
        }
    }




    //public static void BindObjectToControls(object obj, Control container)
    //{
    //    if (obj == null) return;

    //    // Get the properties of the business object
    //    //
    //    Type objType = obj.GetType();
    //    PropertyInfo[] objPropertiesArray = objType.GetProperties();

    //    foreach (PropertyInfo objProperty in objPropertiesArray)
    //    {

    //        Control control = container.FindControl(objProperty.Name);

    //        // handle ListControls (DropDownList, CheckBoxList, RadioButtonList)
    //        //
    //        if (control != null)
    //        {
    //            if (control is ListControl)
    //            {
    //                ListControl listControl = (ListControl)control;
    //                listControl.SelectedIndex = -1;
    //                string propertyValue = objProperty.GetValue(obj, null).ToString();
    //                ListItem listItem = listControl.Items.FindByValue(propertyValue);
    //                if (listItem != null) listItem.Selected = true;

    //            }
    //            else
    //            {
    //                // get the properties of the control
    //                //
    //                Type controlType = control.GetType();
    //                PropertyInfo[] controlPropertiesArray = controlType.GetProperties();

    //                // test for common properties
    //                //
    //                bool success = false;
    //                success = FindAndSetControlProperty(obj, objProperty, control, controlPropertiesArray, "Checked", typeof(bool));

    //                if (!success)
    //                    success = FindAndSetControlProperty(obj, objProperty, control, controlPropertiesArray, "SelectedDate", typeof(DateTime));

    //                if (!success)
    //                    success = FindAndSetControlProperty(obj, objProperty, control, controlPropertiesArray, "Value", typeof(String));

    //                if (!success)
    //                    success = FindAndSetControlProperty(obj, objProperty, control, controlPropertiesArray, "Text", typeof(String));

    //                if (!success)
    //                    success = FindAndSetControlProperty(obj, objProperty, control, controlPropertiesArray, "Value", typeof(object));
    //            }
    //        }
    //    }
    //}

    /// <summary>
    /// Looks for a property name and type on a control and attempts to set it to the value in an object's property 
    /// of the same name.
    /// </summary>
    /// <param name="obj">The object whose properties are being retrieved</param>
    /// <param name="objProperty">The property of the object being retrieved</param>
    /// <param name="control">The control whose ID matches the object's property name.</param>
    /// <param name="controlPropertiesArray">An array of the control's properties</param>
    /// <param name="propertyName">The name of the Control property being set</param>
    /// <param name="type">The correct type for the Control property</param>
    /// <returns>Boolean for whether the property was found and set</returns>
    private static bool FindAndSetControlProperty(object obj, PropertyInfo objProperty, Control control, PropertyInfo[] controlPropertiesArray, string propertyName, Type type)
    {
        // iterate through control properties
        //
        foreach (PropertyInfo controlProperty in controlPropertiesArray)
        {
            // check for matching name and type
            //
            if (controlProperty.Name == propertyName && controlProperty.PropertyType == type && controlProperty.CanWrite)
            {
                // set the control's property to the business object property value
                //
                controlProperty.SetValue(control, Convert.ChangeType(objProperty.GetValue(obj, null), type), null);
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Binds your the values in <see cref="Control"/>s to a business object.
    /// </summary>
    /// <param name="obj">The object whose properties are being bound to Control values</param>
    /// <param name="container">The control in which the form Controls reside (usually a Page or ContainerControl)</param>
    public static void BindControlsToObject(object obj, Control container)
    {
        if (obj == null) return;

        // Get the properties of the business object
        //			
        Type objType = obj.GetType();
        PropertyInfo[] objPropertiesArray = objType.GetProperties();

        foreach (PropertyInfo prop in objPropertiesArray)
        {
            Control control = FormHandler.FindFormControl(container, prop.Name);
            //Control control = container.FindControl(prop.Name);
            if (control != null)
            {
                if (control is ListControl)
                {
                    ListControl listControl = (ListControl)control;
                    if (listControl.SelectedItem != null)
                        prop.SetValue(obj, Convert.ChangeType(listControl.SelectedItem.Value, prop.PropertyType), null);

                }
                else if (control is HiddenField)
                {
                    HiddenField txt = (HiddenField)control;
                    try
                    {
                        prop.SetValue(obj, txt.Value, null);
                    }
                    catch (Exception exc)
                    {
                        throw exc;
                    }
                }
                else if (control is WebDateTimeEditor)
                {
                    WebDateTimeEditor txt = (WebDateTimeEditor)control;
                    try
                    {
                        prop.SetValue(obj, Convert.ToDateTime(txt.Value).ToString(), null);
                    }
                    catch (Exception exc)
                    {
                        throw exc;
                    }
                }
                else if (control is WebNumericEditor)
                {
                    WebNumericEditor txt = (WebNumericEditor)control;
                    try
                    {
                        switch (txt.DataMode)
                        {
                            case NumericDataMode.Int:
                                prop.SetValue(obj, txt.Value.ToString() == "NaN" ? Convert.ToInt32(0) : Convert.ToInt32(txt.Value), null);
                                break;
                            default:
                                prop.SetValue(obj, txt.Value.ToString() == "NaN" ? Convert.ToDecimal(0) : Convert.ToDecimal(txt.Value), null);
                                break;
                        }
                    }
                    catch (Exception exc)
                    {
                        throw exc;
                    }
                }
                else if (control is WebCurrencyEditor)
                {
                    WebCurrencyEditor txt = (WebCurrencyEditor)control;

                    try
                    {
                        prop.SetValue(obj, txt.Value.ToString() == "NaN" ? Convert.ToDecimal(0) : Convert.ToDecimal(txt.Value), null);
                    }
                    catch (Exception exc)
                    {
                        throw exc;
                    }
                }
                else if (control is WebPercentEditor)
                {
                    WebPercentEditor txt = (WebPercentEditor)control;
                    try
                    {
                        prop.SetValue(obj, txt.Value.ToString() == "NaN" ? Convert.ToDecimal(0) : Convert.ToDecimal(txt.Value), null);
                    }
                    catch (Exception exc)
                    {
                        throw exc;
                    }

                }
                else
                {
                    // get the properties of the control
                    //
                    Type controlType = control.GetType();
                    PropertyInfo[] controlPropertiesArray = controlType.GetProperties();

                    // test for common properties
                    //
                    bool success = false;
                    success = FindAndGetControlProperty(obj, prop, control, controlPropertiesArray, "Checked", typeof(bool));

                    if (!success)
                        success = FindAndGetControlProperty(obj, prop, control, controlPropertiesArray, "SelectedDate", typeof(DateTime));

                    if (!success)
                        success = FindAndGetControlProperty(obj, prop, control, controlPropertiesArray, "Value", typeof(String));

                    if (!success)
                        success = FindAndGetControlProperty(obj, prop, control, controlPropertiesArray, "Text", typeof(String));
                }
            }
        }
    }

    /// <summary>
    /// Looks for a property name and type on a control and attempts to set it to the value in an object's property 
    /// of the same name.
    /// </summary>
    /// <param name="obj">The object whose properties are being set</param>
    /// <param name="objProperty">The property of the object being set</param>
    /// <param name="control">The control whose ID matches the object's property name.</param>
    /// <param name="controlPropertiesArray">An array of the control's properties</param>
    /// <param name="propertyName">The name of the Control property being retrieved</param>
    /// <param name="type">The correct type for the Control property</param>
    /// <returns>Boolean for whether the property was found and retrieved</returns>
    private static bool FindAndGetControlProperty(object obj, PropertyInfo objProperty, Control control, PropertyInfo[] controlPropertiesArray, string propertyName, Type type)
    {
        // iterate through control properties
        //
        foreach (PropertyInfo controlProperty in controlPropertiesArray)
        {
            // check for matching name and type
            //
            if (controlProperty.Name == "Text" && controlProperty.PropertyType == typeof(String))
            {
                // set the control's property to the business object property value
                //
                try
                {
                    objProperty.SetValue(obj,
                                  Convert.ChangeType(
                                  controlProperty.GetValue(control, null),
                                  objProperty.PropertyType), null);
                    //objProperty.SetValue(control, Convert.ChangeType(controlProperty.GetValue(obj, null), objProperty.PropertyType), null);
                    return true;
                }
                catch
                {
                    // the data from the form control could not be converted to objProperty.PropertyType
                    //
                    return false;
                }
            }
            else if (controlProperty.Name == "Checked" && controlProperty.PropertyType == typeof(bool))
            {
                try
                {
                    objProperty.SetValue(obj,
                                  Convert.ChangeType(
                                  controlProperty.GetValue(control, null),
                                  objProperty.PropertyType), null);
                    //objProperty.SetValue(control, Convert.ChangeType(controlProperty.GetValue(obj, null), objProperty.PropertyType), null);
                    return true;
                }
                catch
                {
                    // the data from the form control could not be converted to objProperty.PropertyType
                    //
                    return false;
                }

            }
        }
        return false;
    }


}
