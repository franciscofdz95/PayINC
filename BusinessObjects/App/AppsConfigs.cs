using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
	public class AppsConfigs
	{
		private string agentuid = string.Empty;
		public string AgentUID
		{
			get { return agentuid; }
			set { agentuid = value; }
		}

		private string agenttypeuid = string.Empty;
		public string AgentTypeUID
		{
			get { return agenttypeuid; }
			set { agenttypeuid = value; }
		}

		private string configuid = string.Empty;
		public string ConfigUID
		{
			get { return configuid; }
			set { configuid = value; }
		}

		private string name;
		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		private string description;
		public string Description
		{
			get { return description; }
			set { description = value; }
		}

		private bool visible;
		public bool Visible
		{
			get { return visible; }
			set { visible = value; }
		}

		private bool enabled;
		public bool Enabled
		{
			get { return enabled; }
			set { enabled = value; }
		}

		private bool required;
		public bool Required
		{
			get { return required; }
			set { required = value; }
		}
	}
}
