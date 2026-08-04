using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Reflection;

namespace CommonUtility
{
	public class TemplateProvider
	{
		private static readonly TemplateProvider instance = new TemplateProvider();

		public static TemplateProvider Instance
		{
			get { return instance; }
		}

		private TemplateProvider()
		{
		}

		public string GetMerged(string TemplateContent, params object[] Objects)
		{
			Regex Pattern = new Regex(@"%%(?<PropertyName>[a-zA-Z0-9]*)%%");

			if (!string.IsNullOrEmpty(TemplateContent))
			{
				foreach (Match Match in Pattern.Matches(TemplateContent))
				{
					string PropertyName = Match.Groups["PropertyName"].Value;
					string PropertyValue = GetValue(PropertyName, Objects);

					TemplateContent = TemplateContent.Replace(string.Format("%%{0}%%", PropertyName), PropertyValue);
				}
			}

			return TemplateContent;
		}

		private string GetValue(string PropertyName, params object[] Objects)
		{
			foreach (object Object in Objects)
			{
				if (Object != null)
				{
					object Value = null; 

					if (Object is Dictionary<string, object>)
					{
						Dictionary<string, object> Dictionary = (Dictionary<string, object>)Object;

						if (Dictionary.ContainsKey(PropertyName))
							Value = Dictionary[PropertyName];
					}
					else
					{
						PropertyInfo Property = Object.GetType().GetProperty(PropertyName);

						if (Property != null)
							Value = Property.GetValue(Object, null);
					}

					if (Value != null)
					{
						if (Value is DateTime)
							return ((DateTime)Value).ToShortDateString();
						else if (Value is DateTime? && (Value as DateTime?).HasValue)
							return (Value as DateTime?).Value.ToShortDateString();
						else if (Value is Decimal)
							return ((Decimal)Value).ToString("F");
						else if (Value is Decimal? && (Value as Decimal?).HasValue)
							return (Value as Decimal?).Value.ToString("F");
						else
							return Value.ToString();
					}
				}
			}

			return null;
		}
	}
}
