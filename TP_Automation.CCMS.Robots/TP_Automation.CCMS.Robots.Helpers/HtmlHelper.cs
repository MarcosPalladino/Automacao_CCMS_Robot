using System;
using System.Collections.Generic;
using HtmlAgilityPack;

namespace TP_Automation.CCMS.Robots.Helpers
{
	internal class HtmlHelper
	{
		public HtmlDocument document = new HtmlDocument();

		public HtmlHelper(string html)
		{
			document.LoadHtml(html);
		}

		public IEnumerable<HtmlNode> GetElementsByTagName(string tagName)
		{
			if (document == null)
			{
				throw new Exception("Não é possível interagir com documento nulo");
			}
			return document.DocumentNode.Descendants(tagName);
		}

		public IEnumerable<HtmlNode> GetElementsByTagName(HtmlNode parent, string tagName)
		{
			if (document == null)
			{
				throw new Exception("Não é possível interagir com documento nulo");
			}
			return parent.Descendants(tagName);
		}

		public HtmlNode GetElementByProperty(IEnumerable<HtmlNode> nodes, string propertyName, string propertyValue)
		{
			HtmlNode htmlNode = null;
			foreach (HtmlNode node in nodes)
			{
				HtmlAttributeCollection attributes = node.Attributes;
				if (attributes.Count <= 0)
				{
					continue;
				}
				foreach (HtmlAttribute item in (IEnumerable<HtmlAttribute>)attributes)
				{
					if (item.Name != null && item.Name.Equals(propertyName) && item.Value.Equals(propertyValue))
					{
						htmlNode = node;
						break;
					}
				}
				if (htmlNode != null)
				{
					break;
				}
			}
			return htmlNode;
		}

		public HtmlNode GetElementContainsProperty(IEnumerable<HtmlNode> nodes, string propertyName, string propertyValue)
		{
			HtmlNode htmlNode = null;
			foreach (HtmlNode node in nodes)
			{
				HtmlAttributeCollection attributes = node.Attributes;
				if (attributes.Count <= 0)
				{
					continue;
				}
				foreach (HtmlAttribute item in (IEnumerable<HtmlAttribute>)attributes)
				{
					if (item.Name != null && item.Name.Equals(propertyName) && item.Value.Contains(propertyValue))
					{
						htmlNode = node;
						break;
					}
				}
				if (htmlNode != null)
				{
					break;
				}
			}
			return htmlNode;
		}

		public List<HtmlNode> GetElementsContainsProperty(IEnumerable<HtmlNode> nodes, string propertyName, string propertyValue)
		{
			HtmlNode htmlNode = null;
			List<HtmlNode> list = new List<HtmlNode>();
			foreach (HtmlNode node in nodes)
			{
				HtmlAttributeCollection attributes = node.Attributes;
				if (attributes.Count <= 0)
				{
					continue;
				}
				foreach (HtmlAttribute item in (IEnumerable<HtmlAttribute>)attributes)
				{
					if (item.Name != null && item.Name.Equals(propertyName) && item.Value.Contains(propertyValue))
					{
						htmlNode = node;
						list.Add(htmlNode);
					}
				}
			}
			return list;
		}

		public List<HtmlNode> GetElementsByProperty(IEnumerable<HtmlNode> nodes, string propertyName, string propertyValue)
		{
			HtmlNode htmlNode = null;
			List<HtmlNode> list = new List<HtmlNode>();
			foreach (HtmlNode node in nodes)
			{
				HtmlAttributeCollection attributes = node.Attributes;
				if (attributes.Count <= 0)
				{
					continue;
				}
				foreach (HtmlAttribute item in (IEnumerable<HtmlAttribute>)attributes)
				{
					if (item.Name != null && item.Name.Equals(propertyName))
					{
						string text = "";
					}
					if (item.Name != null && item.Name.Equals(propertyName) && item.Value.Equals(propertyValue))
					{
						htmlNode = node;
						list.Add(htmlNode);
					}
				}
			}
			return list;
		}

		public List<HtmlNode> GetElementsByTrimProperty(IEnumerable<HtmlNode> nodes, string propertyName, string propertyValue)
		{
			HtmlNode htmlNode = null;
			List<HtmlNode> list = new List<HtmlNode>();
			foreach (HtmlNode node in nodes)
			{
				HtmlAttributeCollection attributes = node.Attributes;
				if (attributes.Count <= 0)
				{
					continue;
				}
				foreach (HtmlAttribute item in (IEnumerable<HtmlAttribute>)attributes)
				{
					if (item.Name != null && item.Name.Trim().Equals(propertyName.Trim()) && item.Value.Trim().Equals(propertyValue.Trim()))
					{
						htmlNode = node;
						list.Add(htmlNode);
					}
				}
			}
			return list;
		}

		public HtmlNode GetElementByInnerText(IEnumerable<HtmlNode> nodes, string innerText)
		{
			HtmlNode result = null;
			foreach (HtmlNode node in nodes)
			{
				if (node.InnerText.Equals(innerText))
				{
					result = node;
				}
			}
			return result;
		}

		public HtmlNode GetElementContainsInnerText(IEnumerable<HtmlNode> nodes, string innerText)
		{
			HtmlNode result = null;
			foreach (HtmlNode node in nodes)
			{
				if (node.InnerText.Contains(innerText))
				{
					result = node;
				}
			}
			return result;
		}
	}
}
